"""Filesystem closeout inventory. Writes only this report directory; never removes files."""
import csv
import gzip
import hashlib
import io
import json
import os
import re
import subprocess
from collections import Counter, defaultdict
from datetime import datetime
from pathlib import Path

root=Path.cwd();out=root/'docs/implementation/local-closeout-audit-20261111';out.mkdir(parents=True,exist_ok=True)
rootx='\\\\?\\'+os.path.abspath(root)
output_rel=out.relative_to(root).as_posix()
sha=lambda data:hashlib.sha256(data).hexdigest()
def dump(name,data):
    (out/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def csvfile(name,rows,fields):
    with (out/name).open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.DictWriter(f,fieldnames=fields);w.writeheader();w.writerows(rows)

status=subprocess.run(['git','status','--porcelain=v1','-uall'],capture_output=True,check=True).stdout
with gzip.open(out/'git-status-before.txt.gz','wb') as f:f.write(status)
tracked=set(subprocess.run(['git','ls-files','-z'],capture_output=True,check=True).stdout.decode('utf-8').split('\0'))
files=[];directories=[];errors=[];boundaries=[]
def walk(path):
    try:
        with os.scandir(path) as entries:
            for entry in entries:
                name=os.path.relpath(entry.path,rootx).replace('\\','/')
                if name==output_rel or name.startswith(output_rel+'/'):continue
                if entry.name=='.git':
                    boundaries.append({'path':name,'reason':'Git repository internals protected; not traversed'});continue
                try:
                    if entry.is_symlink() or (entry.is_dir(follow_symlinks=False) and os.path.isjunction(entry.path)):
                        boundaries.append({'path':name,'reason':'Symlink/junction not followed'});continue
                    if entry.is_dir(follow_symlinks=False):
                        directories.append(name);walk(entry.path)
                    elif entry.is_file(follow_symlinks=False):
                        s=entry.stat(follow_symlinks=False)
                        files.append({'path':name,'bytes':s.st_size,'mtimeNs':s.st_mtime_ns})
                except OSError as e:errors.append({'path':name,'error':str(e)})
    except OSError as e:errors.append({'path':os.path.relpath(path,rootx),'error':str(e)})
walk(rootx)
byname={r['path']:r for r in files}
with gzip.open(out/'file-inventory.csv.gz','wt',encoding='utf-8',newline='') as f:
    w=csv.DictWriter(f,fieldnames=['path','bytes','mtimeNs']);w.writeheader();w.writerows(files)
groups=defaultdict(lambda:[0,0])
for row in files:
    parts=row['path'].split('/')
    keys={parts[0] if len(parts)>1 else '[root files]'}
    if len(parts)>2:keys.add('/'.join(parts[:2]))
    if len(parts)>3 and parts[0] in ('.utmp','Library','docs','Tools'):keys.add('/'.join(parts[:3]))
    for k in keys:groups[k][0]+=1;groups[k][1]+=row['bytes']
totals=[{'path':p,'files':v[0],'bytes':v[1]} for p,v in sorted(groups.items())]
csvfile('directory-sizes.csv',totals,['path','files','bytes'])
dump('scan-boundaries.json',{'errors':errors,'notTraversed':boundaries,'sizes':'logical file lengths; no allocation/free-space/dedup claims','outputDirectoryExcluded':output_rel})

# Candidate bytecode is eligible only when the corresponding source currently exists.
candidates=[];cache_roots=[]
for directory in directories:
    parts=directory.split('/');last=parts[-1]
    if last in ('__pycache__','node_modules','dist','.pytest_cache','.vite','.next','.cache','obj'):
        cache_roots.append({'path':directory,'files':sum(n.startswith(directory+'/') for n in byname),
                            'scope':'protected/no automated cleanup' if parts[0] in ('Assets','LocalPackages','Packages','.agents','.utmp','Library') else 'review generated output and source/backup dependencies'})
for row in files:
    n=row['path'];parts=n.split('/');p=Path(n);kind=None;source='';reason='';condition=''
    if '__pycache__' in parts and p.suffix=='.pyc':
        parent=p.parent.parent
        source=(parent/(p.name.split('.cpython-',1)[0]+'.py')).as_posix()
        if source in byname and parts[0] not in ('Assets','LocalPackages','Packages','.agents','.utmp','Library'):
            kind='reproducible-python-bytecode';reason='对应Python源码存在，CPython导入缓存可重建；不是源代码、证据报告或Unity资产';condition='确认该缓存无当前写入；保留源文件；仅删该确切pyc'
    elif len(parts)==1 and p.suffix=='.csproj':
        kind='generated-ide-project-optional';reason='Unity生成且gitignore明确忽略的IDE项目；仍有日常IDE用途，收益很小';condition='可选，不建议为收尾默认删除；仅在关闭IDE并确认由Unity重新生成后考虑'
    elif n.startswith('Logs/') and p.suffix.lower()=='.log':
        kind='session-log-review-only';reason='会话/诊断日志，可能正在写入或仍有失败诊断用途';condition='本轮未核对Unity实时状态；不列入当前可执行删除批次'
    elif p.name in ('.DS_Store','Thumbs.db','desktop.ini') and parts[0] not in ('Assets','LocalPackages','Packages','.agents','.utmp','Library'):
        kind='os-metadata-review';reason='系统显示/缩略图辅助数据；需排除使用中的配置';condition='逐项检查，未自动批准删除'
    if kind:
        data=(Path(rootx)/n).read_bytes()
        candidates.append({'path':n,'category':kind,'bytes':len(data),'sha256':sha(data),'trackedInMainGit':n in tracked,
                           'source':source,'reason':reason,'executionCondition':condition,'status':'review only; not deleted'})
csvfile('file-candidates.csv',candidates,['path','category','bytes','sha256','trackedInMainGit','source','reason','executionCondition','status'])
dump('generated-directory-candidates.json',cache_roots)

# Exact content matches do not establish redundancy. Keep source/provenance distinctions.
textrows=[r for r in files if (r['path'].startswith('docs/') and not r['path'].startswith('docs/Tools/') and r['path'].endswith('.md')) or (r['path'].startswith('Tools/') and Path(r['path']).suffix in ('.py','.ps1','.cmd','.md','.txt'))]
duplicates=defaultdict(list);text_hashes=[]
for row in textrows:
    data=(Path(rootx)/row['path']).read_bytes();h=sha(data)
    duplicates[(len(data),h)].append(row['path']);text_hashes.append({'path':row['path'],'sha256':h,'bytes':len(data)})
dups=[{'bytesEach':k[0],'sha256':k[1],'paths':v,'decision':'retain; exact bytes alone do not establish same provenance or safe deletion'} for k,v in duplicates.items() if len(v)>1]
dump('exact-text-duplicates.json',dups)
dump('protected-text-before.json',text_hashes)

# Merge the two reviewed archive lists without losing per-batch decisions.
archive={}
for batch in ['document-cleanup-20261111','document-stage-cleanup-20261111']:
    with (root/'docs/implementation'/batch/'archive-candidates.csv').open(encoding='utf-8-sig',newline='') as f:
        for row in csv.DictReader(f):
            source=row['source'];p=root/source
            archive[source]={'source':source,'proposedArchivePath':row.get('proposedArchivePath',row.get('proposedTarget','')),
                             'proposalBatch':batch,'exists':p.is_file(),'bytes':p.stat().st_size if p.is_file() else 0,
                             'sha256':sha(p.read_bytes()) if p.is_file() else '',
                             'replacement':row.get('currentReplacement',row.get('currentNavigation','')),
                             'status':'pending confirmation; do not move/delete yet'}
csvfile('document-archive-candidates.csv',list(archive.values()),['source','proposedArchivePath','proposalBatch','exists','bytes','sha256','replacement','status'])

large=sorted((r for r in files if not r['path'].startswith(('Library/','.utmp/','.agents/'))),key=lambda r:r['bytes'],reverse=True)[:80]
csvfile('large-files-review.csv',large,['path','bytes','mtimeNs'])
suspects=[r for r in files if Path(r['path']).suffix.lower() in ('.bak','.old','.orig','.rej','.tmp') and not r['path'].startswith(('Library/','.utmp/','.agents/','LocalPackages/'))]
csvfile('suffix-suspects-review.csv',suspects,['path','bytes','mtimeNs'])

important=['Builds','docs/Tools/RoomTerrainLab/node_modules','docs/Tools/RoomTerrainLabMiaoda/node_modules','docs/Tools/RoomTerrainLab/dist','docs/Tools/RoomTerrainLabMiaoda/dist']
status_paths=[]
for n in important:
    p=root/n
    status_paths.append({'path':n,'exists':p.exists(),'files':sum(k.startswith(n+'/') for k in byname),'bytes':sum(r['bytes'] for r in files if r['path'].startswith(n+'/'))})
dump('previous-cleanup-paths.json',status_paths)
counts=Counter(r['category'] for r in candidates)
summary={'capturedLocal':datetime.now().astimezone().isoformat(),'filesScanned':len(files),'logicalBytes':sum(r['bytes'] for r in files),
         'directoriesScanned':len(directories),'errors':len(errors),'boundaries':len(boundaries),'candidateCounts':dict(counts),
         'pythonBytecodeBytes':sum(r['bytes'] for r in candidates if r['category']=='reproducible-python-bytecode'),
         'generatedIdeBytes':sum(r['bytes'] for r in candidates if r['category']=='generated-ide-project-optional'),
         'archiveDocumentCandidates':len(archive),'archiveDocumentBytes':sum(r['bytes'] for r in archive.values()),
         'exactTextDuplicateGroups':len(dups),'textFilesFingerprinted':len(text_hashes),'suffixSuspects':len(suspects),
         'actualDeletes':0,'actualMoves':0,'unityOperations':False,'sizesAreOverlappingHierarchies':True}
dump('summary.json',summary)
print(json.dumps(summary,ensure_ascii=True))
