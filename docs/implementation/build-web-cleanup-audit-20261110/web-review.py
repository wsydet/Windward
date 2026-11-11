import pathlib,os,json,hashlib,gzip,collections,re
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/build-web-cleanup-audit-20261110';webs=['docs/Tools/RoomTerrainLab','docs/Tools/RoomTerrainLabMiaoda'];protected=[];logsummary=[];dist=[]
def ph(p):return pathlib.Path('\\\\?\\'+str((R/p).resolve()))
def sha(p):
 h=hashlib.sha256()
 with ph(p).open('rb') as f:
  while x:=f.read(1048576):h.update(x)
 return h.hexdigest()
for web in webs:
 for root,dirs,files in os.walk(R/web):
  dirs[:]=[d for d in dirs if not (pathlib.Path(root)==R/web and d in ['node_modules','dist','logs'])]
  for name in files:
   p=pathlib.Path(root)/name;rel=p.relative_to(R).as_posix();protected.append({'path':rel,'bytes':p.stat().st_size,'reason':'不在批准审计叶目录；源代码/数据/锁/环境/历史/草稿/工作区配置保留','contentRead':False})
 for p in (R/web/'logs').glob('*'):
  if not p.is_file():continue
  counts=collections.Counter();lines=0;timestamps=[]
  with p.open(encoding='utf-8-sig',errors='replace') as f:
   for l in f:
    lines+=1
    for key in ['EBUSY','EADDRINUSE','ENOENT','ECONNREFUSED','ETIMEDOUT','ERR_MODULE_NOT_FOUND','TypeError','Unhandled','Exception','ERROR','WARN']:
     if key.lower() in l.lower():counts[key]+=1
    for m in re.finditer(r'20\d\d-\d\d-\d\d[T ][0-2]\d:[0-5]\d:[0-5]\d',l):
     stamp=m.group(0)
     if not timestamps:timestamps=[stamp,stamp]
     else:timestamps[0]=min(timestamps[0],stamp);timestamps[1]=max(timestamps[1],stamp)
  logsummary.append({'path':p.relative_to(R).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p.relative_to(R)),'lines':lines,'eventKeywordCounts':dict(counts),'timestampRange':timestamps,'bodyExported':False,'decision':'历史日志原件；先归档校验后才可清理工作目录，不能等同普通缓存'})
 # Prove old static studio files have preserved source copies; bundle output stays separate.
 for root,dirs,files in os.walk(R/web/'dist'):
  for name in files:
   p=pathlib.Path(root)/name;rel=p.relative_to(R/web/'dist').as_posix();s=sha(p.relative_to(R));copies=[]
   candidates=[]
   if rel.startswith('client/studio/'):
    tail=rel[len('client/studio/'):];candidates=[R/web/'web'/tail,R/web/'public/studio'/tail]
   elif rel=='.openai/hosting.json':candidates=[R/web/'.openai/hosting.json']
   elif rel.startswith('.openai/drizzle/'):candidates=[R/web/rel.removeprefix('.openai/'),R/web/rel]
   for q in candidates:
    if q.is_file() and sha(q.relative_to(R))==s:copies.append(q.relative_to(R).as_posix())
   dist.append({'path':p.relative_to(R).as_posix(),'bytes':p.stat().st_size,'sha256':s,'sameSHA256SourceCopies':copies,'role':'source-copy-in-generated-output' if copies else 'compiled-or-packaging-output-needs-backup','draftOrDatabaseNameHint':bool(re.search(r'(?:^|/)(?:local-progress|drafts?|.*\.sqlite|.*\.db)(?:/|$)',rel,re.I))})
for n,x in [('protected-web-files.json.gz',protected),('web-log-review.json',logsummary),('dist-source-copy-check.json.gz',dist)]:
 b=json.dumps(x,ensure_ascii=False,indent=None if n.endswith('.gz') else 2).encode();(O/n).write_bytes(gzip.compress(b,mtime=0) if n.endswith('.gz') else b)
print(json.dumps({'protectedFiles':len(protected),'logs':logsummary,'distFiles':len(dist),'distWithPreservedIdenticalSource':sum(bool(x['sameSHA256SourceCopies']) for x in dist),'draftDatabaseNameHints':[x['path'] for x in dist if x['draftOrDatabaseNameHint']]},ensure_ascii=False,indent=2),flush=True)
