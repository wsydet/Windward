"""Read-only filesystem inventory; writes metadata reports only into this directory."""
import os,pathlib,json,gzip,csv,collections,datetime,time
ROOT=pathlib.Path.cwd().resolve();OUT=ROOT/'docs/implementation/project-file-view-20261110';BASE='\\\\?\\'+str(ROOT)
stats={};files=[];links=[];errors=[];started=datetime.datetime.now().astimezone().isoformat()
def walk(folder,relative):
 total={'path':relative or '.','files':0,'metaFiles':0,'bytes':0,'directFiles':0,'directDirectories':0,'linkedDirectoriesSkipped':0}
 try:
  with os.scandir(folder) as entries:
   for e in entries:
    rel=(relative+'/' if relative else '')+e.name
    if rel.startswith(('docs/implementation/project-file-view-20261110','.utmp/project-file-view-20261110')):continue
    try:
     if e.is_symlink() or (hasattr(os.path,'isjunction') and os.path.isjunction(e.path)):
      links.append({'path':rel,'target':os.readlink(e.path),'followed':False});total['linkedDirectoriesSkipped']+=1;continue
     if e.is_dir(follow_symlinks=False):
      total['directDirectories']+=1;sub=walk(e.path,rel)
      for k in ['files','metaFiles','bytes','linkedDirectoriesSkipped']:total[k]+=sub[k]
     elif e.is_file(follow_symlinks=False):
      st=e.stat(follow_symlinks=False);is_meta=e.name.endswith('.meta');total['files']+=1;total['metaFiles']+=int(is_meta);total['bytes']+=st.st_size;total['directFiles']+=1
      files.append({'path':rel,'bytes':st.st_size,'meta':is_meta,'extension':pathlib.PurePosixPath(e.name).suffix.lower(),'modifiedNs':st.st_mtime_ns})
    except (OSError,ValueError) as ex:errors.append({'path':rel,'error':str(ex)})
 except OSError as ex:errors.append({'path':relative,'error':str(ex)})
 stats[relative or '.']=total;return total
result=walk(BASE,'')
def csvout(name,rows,fields):
 with (OUT/name).open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.DictWriter(f,fieldnames=fields);w.writeheader();w.writerows(rows)
csvout('directory-statistics.csv',[stats[k] for k in sorted(stats)],['path','files','metaFiles','bytes','directFiles','directDirectories','linkedDirectoriesSkipped'])
(OUT/'files.json.gz').write_bytes(gzip.compress(json.dumps(files,ensure_ascii=False,separators=(',',':')).encode(),mtime=0))
(OUT/'directory-statistics.json.gz').write_bytes(gzip.compress(json.dumps(stats,ensure_ascii=False,separators=(',',':')).encode(),mtime=0))
top=[v for k,v in stats.items() if '/' not in k and k!='.'];top.sort(key=lambda x:-x['bytes']);largest=sorted(files,key=lambda x:-x['bytes'])[:100]
cache_roots={'Library','Temp','Logs','.git','.utmp','LocalPackages','Packages','Builds'}
special=[x for x in files if x['extension'] in {'.bak','.old','.orig','.tmp'} and x['path'].split('/')[0] not in cache_roots and not x['path'].startswith('docs/implementation/evidence/') and not any(k in x['path'].split('/') for k in ['node_modules','.next'])]
csvout('backup-like-files-to-review.csv',special,['path','bytes','meta','extension','modifiedNs'])
summary={'snapshot':started,'root':str(ROOT),'method':'读取文件名/大小；大小为逻辑字节，非磁盘实际占用；不沿符号链接/目录联接；未读取文件内容','selfReportAndAuditOutputsExcluded':True,'total':result,'topDirectories':top,'rootFiles':[x for x in files if '/' not in x['path']],'linksSkipped':links,'errors':errors,'largestFiles':largest,'fileCountsByRoot':dict(collections.Counter(x['path'].split('/')[0] for x in files))}
(OUT/'scan-summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'total':result,'top':[{k:x[k] for k in ['path','files','metaFiles','bytes']} for x in top],'linksSkipped':len(links),'errors':len(errors),'backupLikeFiles':len(special)},ensure_ascii=False,indent=2))
