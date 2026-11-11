"""Execute approved C1 and 20 Markdown archives, preserving frozen evidence addresses."""
import csv,gzip,hashlib,json,os,re,subprocess
from collections import defaultdict
from datetime import datetime
from pathlib import Path
from urllib.parse import unquote,urlsplit

R=Path.cwd();O=R/'docs/implementation/local-closeout-execution-20261111'
A=R/'docs/implementation/local-closeout-audit-20261111';O.mkdir(parents=True,exist_ok=True)
H=lambda b:hashlib.sha256(b).hexdigest()
def dump(n,d):(O/n).write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def readcsv(p):
    with p.open(encoding='utf-8-sig',newline='') as f:return list(csv.DictReader(f))
def safe(name):
    p=Path(os.path.abspath(R/name));p.relative_to(R)
    assert not any(x in name.split('/') for x in ('.git','PackageCache'))
    assert not p.is_symlink() and not os.path.isjunction(p)
    return p
rows=readcsv(A/'document-archive-candidates.csv');assert len(rows)==20
mapping={x['source']:x['proposedArchivePath'] for x in rows}
c1=[x for x in readcsv(A/'proposed-cleanup-batches.csv') if x['batch']=='C1']
assert len([x for x in c1 if x['type']=='file'])==2
B=R/'.utmp/ember-doc-maintenance/before'/('closeout-execution-20261111-'+datetime.now().strftime('%H%M%S'))
B.mkdir(parents=True,exist_ok=False)
before={};backup_rows=[]
def backup(name):
    if name in before:return before[name]
    p=safe(name);data=p.read_bytes();b=B/name;b.parent.mkdir(parents=True,exist_ok=True);b.write_bytes(data)
    assert b.read_bytes()==data
    before[name]=data;backup_rows.append({'path':name,'backup':b.relative_to(R).as_posix(),'sha256':H(data),'bytes':len(data)})
    return data
for row in rows:
    assert row['source'].startswith('docs/implementation/') and row['proposedArchivePath'].startswith('docs/archive/')
    assert H(safe(row['source']).read_bytes())==row['sha256'],row['source']
    assert not safe(row['proposedArchivePath']).exists(),row['proposedArchivePath']
    backup(row['source'])
for x in c1:
    p=safe(x['path']);assert p.exists(),x['path']
    assert not x['path'].startswith(('Assets/','Library/','Packages/','LocalPackages/','.utmp/'))
    if x['type']=='file':assert H(backup(x['path']))==x['sha256']
    else:assert p.is_dir()

# Snapshot all original project Markdown, including protected evidence and exact old index.
allmd=list((R/'docs').rglob('*.md'))+[R/'AGENTS.md',R/'CLAUDE.md']
md_snapshot=[]
for p in allmd:
    if O in p.parents or 'docs/Tools/' in p.relative_to(R).as_posix():continue
    b=p.read_bytes();md_snapshot.append({'path':p.relative_to(R).as_posix(),'sha256':H(b),'bytes':len(b)})
dump('before-markdown.json',md_snapshot)
with gzip.open(O/'git-status-before.txt.gz','wb') as f:f.write(subprocess.run(['git','status','--porcelain=v1','-uall'],capture_output=True,check=True).stdout)

# Mask fenced code with same-length spaces so URL offsets refer to original text.
def mask(text):
    lines=[];fence=None
    for line in text.splitlines(keepends=True):
        m=re.match(r'^\s{0,3}(`{3,}|~{3,})',line)
        if m and fence is None:fence=(m[1][0],len(m[1]));lines.append(re.sub(r'[^\r\n]',' ',line))
        elif m and fence and m[1][0]==fence[0] and len(m[1])>=fence[1] and not line[m.end():].strip():fence=None;lines.append(re.sub(r'[^\r\n]',' ',line))
        else:lines.append(re.sub(r'[^\r\n]',' ',line) if fence else line)
    return ''.join(lines)
def spans(text):
    s=mask(text)
    for pattern in [r'!?\[[^\]\n]*\]\(\s*(<[^>\n]+>|[^\s)]+)(?:\s+["\'][^\n]*?["\'])?\s*\)',r'^\s{0,3}\[[^\]\n]+\]:\s*(<[^>\n]+>|\S+)']:
        for m in re.finditer(pattern,s,re.M):yield m.start(1),m.end(1),m[1]
def resolve(name,target):
    local=unquote(re.split(r'[#?]',target,maxsplit=1)[0]).replace('\\','/')
    if not local:return None
    return os.path.relpath(os.path.abspath(R/local.lstrip('/') if local.startswith('/') else (R/name).parent/local),R).replace('\\','/')
def rewrite(name,newname,data):
    text=data.decode('utf-8');patches=[]
    for start,end,raw in spans(text):
        target=raw.strip('<>')
        if target.startswith(('#','//')) or urlsplit(target).scheme:continue
        dest=resolve(name,target)
        if not dest:continue
        final=mapping.get(dest,dest)
        if final==dest and newname==name:continue
        suffix=target[len(re.split(r'[#?]',target,maxsplit=1)[0]):]
        local='/'+final if target.startswith('/') else os.path.relpath(R/final,(R/newname).parent).replace('\\','/')
        newtarget=local.replace(' ','%20')+suffix
        newraw='<'+newtarget+'>' if raw.startswith('<') else newtarget
        if newraw!=raw:patches.append({'start':start,'end':end,'old':raw,'new':newraw,'oldResolved':dest,'newResolved':final})
    for p in sorted(patches,key=lambda x:x['start'],reverse=True):text=text[:p['start']]+p['new']+text[p['end']:]
    return text.encode('utf-8'),patches
def frozen(name):return '/evidence/' in name or name=='docs/implementation/historical-progress-index-20261111.md'

frozen_incoming=defaultdict(list)
planned={};link_log=[]
for entry in md_snapshot:
    name=entry['path'];data=(R/name).read_bytes()
    if frozen(name):
        for _,_,raw in spans(data.decode('utf-8')):
            t=raw.strip('<>')
            if t.startswith(('#','//')) or urlsplit(t).scheme:continue
            dest=resolve(name,t)
            if dest in mapping:
                assert '#' not in t,'Frozen fragment requires explicit anchor compatibility: '+name
                frozen_incoming[dest].append({'source':name,'target':t})
        continue
    dest=mapping.get(name,name);new,patches=rewrite(name,dest,data)
    if patches:link_log.append({'source':name,'destination':dest,'patches':patches})
    if name in mapping or new!=data:
        backup(name);planned[name]={'destination':dest,'data':new,'patches':patches}

tool='Tools/Update-ConnectionClosureProgress.py';data=backup(tool);t=data.decode('utf-8')
old="[('docs/implementation/stage2-0243-acceptance-20261028.md','stage2-connection-closure-20261031.md'),('docs/design/implementation/README.md','../../implementation/stage2-connection-closure-20261031.md')]"
new="[('docs/implementation/stage2-0243-acceptance-20261028.md','../archive/stages/stage2-connection-closure-20261031.md'),('docs/design/implementation/README.md','../../archive/stages/stage2-connection-closure-20261031.md')]"
assert t.count(old)==1
tool_after=t.replace(old,new).encode('utf-8')
compile(tool_after,tool,'exec') # Parse only: never run the retired writer.
planned[tool]={'destination':tool,'data':tool_after,'patches':[]}

stubs={}
for x in rows:
    name=x['source'];has_data=Path(name).name=='README.md' and any(p.is_file() and p.name!='README.md' for p in (R/name).parent.iterdir())
    if name in frozen_incoming or has_data:
        target=os.path.relpath(R/mapping[name],(R/name).parent).replace('\\','/')
        latest=os.path.relpath(R/x['replacement'],(R/name).parent).replace('\\','/')
        receipt=os.path.relpath(O/'README.md',(R/name).parent).replace('\\','/')
        reason='冻结证据/历史索引仍引用此地址' if name in frozen_incoming else '本目录仍保留原审计数据和证据附件'
        stubs[name]=(f'# 历史文档已归档\n\n2026-11-11按确认清单归档。完整正文见[历史原文]({target})；当前执行入口见[后续记录]({latest})。\n\n此处仅保留兼容导航：{reason}。原失败、成功、保护规则和独有待办均随正文保留，不能按旧清单重复执行。\n\n[归档执行与回退]({receipt})\n').encode('utf-8')

dump('backup-manifest.json',backup_rows)
dump('preflight.json',{'backupRoot':B.relative_to(R).as_posix(),'archiveCount':len(rows),'redirectCount':len(stubs),'removedOldPaths':len(rows)-len(stubs),
                       'frozenIncoming':dict(frozen_incoming),'c1':c1,'allTargetsWithinWorkspace':True,'optionalC2Executed':False})
dump('link-rewrites.json',link_log)
dump('state.json',{'status':'backups verified; executing','backupRoot':B.relative_to(R).as_posix(),'unityOperations':False})

# Commit archives first. Every source is rechecked against its verified byte backup.
mutations=[];archive_journal=[]
for x in rows:
    name=x['source'];p=safe(name);assert p.read_bytes()==before[name]
    dest=safe(mapping[name]);dest.parent.mkdir(parents=True,exist_ok=True)
    archived=planned[name]['data'];dest.write_bytes(archived);assert dest.read_bytes()==archived
    archive_journal.append({'source':name,'destination':mapping[name],'beforeSHA256':H(before[name]),'archiveSHA256':H(archived),'originalBytes':len(before[name]),'archivedBytes':len(archived),'urlPatchCount':len(planned[name]['patches']),'compatibilityStub':name in stubs})
    if name in stubs:p.write_bytes(stubs[name]);action='replace with compatibility navigation'
    else:p.unlink();action='source removed after archive readback'
    mutations.append({'path':name,'action':action,'beforeSHA256':H(before[name]),'afterSHA256':H(stubs[name]) if name in stubs else None})
    dump('archive-journal.json',archive_journal)
for name,v in planned.items():
    if name in mapping:continue
    p=safe(name);assert p.read_bytes()==before[name];p.write_bytes(v['data'])
    mutations.append({'path':name,'action':'update links only' if name!=tool else 'repair two historical emitted links; script not run','beforeSHA256':H(before[name]),'afterSHA256':H(v['data'])})
dump('document-actions.json',mutations)

delete_log=[]
for x in [r for r in c1 if r['type']=='file']:
    p=safe(x['path']);assert p.read_bytes()==before[x['path']] and H(p.read_bytes())==x['sha256']
    p.unlink();delete_log.append({'path':x['path'],'type':'file','sha256':x['sha256'],'bytes':int(x['bytes']),'status':'deleted after verified backup'})
    dump('deletion-journal.json',delete_log)
for x in sorted([r for r in c1 if r['type']!='file'],key=lambda r:(-r['path'].count('/'),r['path'])):
    p=safe(x['path']);assert p.is_dir() and not any(p.iterdir()),x['path']
    p.rmdir();delete_log.append({'path':x['path'],'type':'empty directory','bytes':0,'status':'removed non-recursively after empty check'})
    dump('deletion-journal.json',delete_log)
dump('state.json',{'status':'C1 and archives executed; final verification pending','backupRoot':B.relative_to(R).as_posix(),
                   'archivedMarkdown':len(rows),'compatibilityStubs':len(stubs),'removedOldMarkdownPaths':len(rows)-len(stubs),
                   'deletedCacheFiles':2,'deletedCacheBytes':sum(int(x['bytes']) for x in c1 if x['type']=='file'),
                   'removedEmptyDirectories':sum(x['type']!='file' for x in c1),'optionalC2Executed':False,
                   'toolSourceEdited':tool,'toolExecuted':False,'unityOperations':False})
print(json.dumps({'archived':len(rows),'compatibilityStubs':len(stubs),'oldPathsRemoved':len(rows)-len(stubs),'otherDocumentEdits':len(planned)-len(rows),'deletedCacheFiles':2,'emptyDirectoriesRemoved':sum(x['type']!='file' for x in c1),'backup':str(B)},ensure_ascii=True))
