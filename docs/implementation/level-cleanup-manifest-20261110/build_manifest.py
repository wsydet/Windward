"""Read-only asset audit; writes reports only beside this script. Run from project root."""
import pathlib,json,gzip,hashlib,collections,csv,io,re,os,subprocess
O=pathlib.Path(__file__).resolve().parent
ROOT=pathlib.Path.cwd().resolve()
def read(p):
 p=pathlib.Path(p);v=json.loads(p.read_text(encoding='utf-8-sig'))
 return json.loads(gzip.decompress((p.parent/v['gzip']).read_bytes())) if isinstance(v,dict) and 'gzip' in v else v
def physical(p): return pathlib.Path('\\\\?\\'+str((ROOT/p).resolve()))
def fingerprint(p):
 f=physical(p)
 if not f.is_file():return {'exists':False}
 b=f.read_bytes();return {'exists':True,'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()}
def js(name,data): (O/name).write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
def gz(name,data):
 b=json.dumps(data,ensure_ascii=False,separators=(',',':')).encode();(O/name).write_bytes(gzip.compress(b,mtime=0))
def table(name,rows,keys=None):
 rows=list(rows); keys=keys or (list(rows[0]) if rows else ['path'])
 with (O/name).open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.DictWriter(f,fieldnames=keys,extrasaction='ignore');w.writeheader()
  for x in rows:w.writerow({k:json.dumps(x.get(k),ensure_ascii=False) if isinstance(x.get(k),(dict,list)) else x.get(k,'') for k in keys})
def md(name,s): (O/name).write_text(s,encoding='utf-8')
a=read(O/'dependencies.json');b=read(O/'business-assets.json');c=read(O/'classification-input.json');r=read(O/'current-roots.json')
by={x['path']:x for x in a};bs={x['path']:x for x in b};scope=set(c['scope']);keep=set(c['keep']);aliases=c['aliases'];candidate=scope-keep;actualkeep=set(by)&keep
def typ(p):return bs.get(p,{}).get('type',by[p]['type'].split('.')[-1])
def group(p):
 q=p.removeprefix('Assets/Game/Development/Windward/')
 if p.startswith('Assets/Game/Levels/Windward/'):return 'Legacy-three-chapters'
 if q.startswith('LevelAuthoring/'):return 'LevelAuthoring/'+q.split('/')[1]
 return q.split('/')[0]
def rawdeps(p):
 d=set(by[p]['dependencies'])-{p}
 for k,v in bs.get(p,{}).get('fields',{}).items():
  if k in ['_scenePath','_contentScenePath'] and v in by:d.add(v)
 return d
incoming=collections.defaultdict(list)
for p in by:
 for q in rawdeps(p):incoming[q].append(p)
fingerprints={p:{'asset':fingerprint(p),'meta':fingerprint(p+'.meta')} for p in sorted(by)}
gz('asset-fingerprints-before.json.gz',fingerprints)
status=subprocess.run(['git','status','--porcelain=v1','--untracked-files=all'],capture_output=True).stdout
(O/'git-status-before-report-edits.txt.gz').write_bytes(gzip.compress(status,mtime=0))
# Exact retained object-reference redirects, not provenance GUID rewrites.
actions=[]
for p in sorted(actualkeep):
 refs=bs.get(p,{}).get('refs',[])
 for ref in refs:
  old=ref['path']
  if old in aliases:
   new=aliases[old];actions.append({'id':f'R{len(actions)+1:03}','source':p,'field':ref['field'],'old':old,'oldGUID':by[old]['guid'],'oldFileID':ref['fileID'],'new':new,'newGUID':by[new]['guid'],'newFileID':11400000,'reason':'完整序列化字段等价（Room）或规范化Room引用后完整Graph字段等价；仅重绑引用','executed':False})
for p in sorted(actualkeep):
 for q in rawdeps(p)&candidate:
  if not any(x['source']==p and x['old']==q for x in actions):
   actions.append({'id':f'R{len(actions)+1:03}','source':p,'field':'需Unity SerializedObject逐对象定位','old':q,'oldGUID':by[q]['guid'],'new':aliases.get(q,''),'newGUID':by.get(aliases.get(q,''),{}).get('guid',''),'reason':'保留资产到删除项的实际入链，删除前必须处理并复查','executed':False})
newgraph=str(pathlib.PurePosixPath(r['approach']['trial']).parent/'ReviewGraph.asset')
actions.append({'id':f'R{len(actions)+1:03}','source':r['approach']['trial'],'field':'graph','old':r['approach']['graph'],'oldGUID':by[r['approach']['graph']]['guid'],'new':newgraph,'newGUID':'尚未创建，不预造GUID','reason':'保留房不在主图；拟建单房独立检查Graph，仅含原Room，不接入正式路线，不改Room/Scene/端口/碰撞','executed':False})
js('reference-actions.json',actions);table('reference-actions.csv',actions)
# Old tools and workbench source literals: distinguish exact files, directory hints and broad roots.
scan=[];prune={'node_modules','dist','.git','.next','bin','obj','__pycache__','Library','PackageCache'}
for start in ['Assets/Game','Tools','docs/Tools']:
 if not pathlib.Path(start).exists():continue
 for root,dirs,files in os.walk(start):
  dirs[:]=[d for d in dirs if d not in prune]
  for n in files:
   p=pathlib.Path(root)/n
   if p.suffix.lower() in {'.cs','.py','.ps1','.js','.ts','.tsx','.jsx','.html','.json','.md'}:scan.append(p)
literal=re.compile(r'Assets/(?:Game|GameResource)/[^\s"\'<>`{};,\)\]\r\n]+')
toolrows=[];toolmatches={};recordrows=[];recordmatches={}
def hits(lit):
 lit=lit.rstrip('\\/.:')
 if lit in candidate:return 'exact',[lit]
 if lit in by:return None,[]
 m=[p for p in candidate if p.startswith(lit+'/')]
 return ('broad-root' if lit in ['Assets/Game/Development','Assets/Game/Development/Windward','Assets/Game/Development/Windward/LevelAuthoring','Assets/Game/Levels'] else 'directory-prefix'),m
for p in scan:
 try:lines=p.read_text(encoding='utf-8-sig').splitlines()
 except (UnicodeError,OSError):continue
 istool=p.suffix.lower() not in {'.md','.json'}
 for i,l in enumerate(lines,1):
  for lit in sorted(set(literal.findall(l))):
   mode,m=hits(lit)
   if not m:continue
   row={'file':p.as_posix(),'line':i,'literal':lit,'match':mode,'affectedAssets':len(m)}
   if istool:
    row['action']='保留通用枚举；增加33房/当前库白名单，不将目录全部作为有效版本' if mode=='broad-root' else '逐文件拆分：当前共享依赖路径重定向；旧地图生成/恢复/试玩入口停用；保留只读来源逻辑。执行前核对调用链并正式编译'
    row['context']=l.strip()[:350];row['id']=f'T{len(toolrows)+1:04}';toolrows.append(row);toolmatches[row['id']]=m
   else:
    row['action']='保留来源记录；删除前将实际文件链接改指清理备份或权威索引，不重写历史结论';row['id']=f'S{len(recordrows)+1:04}';recordrows.append(row);recordmatches[row['id']]=m
table('tool-reference-actions.csv',toolrows);gz('tool-reference-targets.json.gz',toolmatches)
# Historical documentation source references, excluding generated inventories (not tool execution dependencies).
for p in pathlib.Path('docs').rglob('*.md'):
 if any(z in prune for z in p.parts) or p.is_relative_to(O.relative_to(ROOT)):continue
 if any(z in p.parts for z in ['art-cleanup-20261110','map-inventory-20261110']):continue
 try:lines=p.read_text(encoding='utf-8-sig').splitlines()
 except (UnicodeError,OSError):continue
 for i,l in enumerate(lines,1):
  for lit in sorted(set(literal.findall(l))):
   mode,m=hits(lit)
   if m:
    row={'id':f'S{len(recordrows)+1:04}','file':p.as_posix(),'line':i,'literal':lit,'match':mode,'affectedAssets':len(m),'action':'保留历史来源与结论；实际文件链接须转清理备份/本次索引，旧路径文字可留作来源'};recordrows.append(row);recordmatches[row['id']]=m
table('source-record-references.csv',recordrows);gz('source-record-targets.json.gz',recordmatches)
toolidx=collections.defaultdict(list);recidx=collections.defaultdict(list)
for row in toolrows:
 for p in toolmatches[row['id']]:toolidx[p].append(row['id'])
for row in recordrows:
 for p in recordmatches[row['id']]:recidx[p].append(row['id'])
manifest=[]
for p in sorted(candidate):
 f=fingerprints[p];inside=sorted(x for x in incoming[p] if x in candidate);outside=sorted(x for x in incoming[p] if x not in candidate)
 batch='U1-old-scenes' if typ(p)=='SceneAsset' else 'U2-old-room-graphs' if typ(p) in ['WindwardRoomDefinition','WindwardRoomGraph'] else 'U3-old-entry-configs' if typ(p) in ['WindwardLevel','WindwardRoomTrial','PlayerConfig'] else 'U4-exclusive-art-and-previews'
 reason='不属于当前32房+Approach；不在正式、保留检查入口、当前素材工作台及来源记录的依赖闭包'
 if p in aliases:reason='重复候选资产已核对完整字段等价；先将保留引用重绑到当前权威资产'
 manifest.append({'path':p,'metaPath':p+'.meta','guid':by[p]['guid'],'type':typ(p),'suite':group(p),'batch':batch,**f['asset'],'metaBytes':f['meta'].get('bytes',0),'metaSha256':f['meta'].get('sha256',''),'metaExists':f['meta']['exists'],'incomingRetained':outside,'incomingDeleteSet':inside,'toolReferences':toolidx[p],'sourceRecordReferences':recidx[p],'reason':reason,'status':'待确认；有保留引用需先按reference-actions处理' if outside else '待确认；先处理旧工具/证据链接并成组删除','executed':False})
gz('delete-assets.json.gz',manifest)
table('delete-assets.csv',manifest,['path','metaPath','guid','type','suite','batch','bytes','sha256','metaBytes','metaSha256','incomingRetained','incomingDeleteSet','toolReferences','sourceRecordReferences','reason','status','executed'])
# Shared assets in mixed historical folders must survive deletion of neighbours.
shared=[];movements=[]
for p in sorted(actualkeep&scope):
 x={'path':p,'guid':by[p]['guid'],'type':typ(p),'suite':group(p),'directRetainedCallers':sorted(q for q in incoming[p] if q in actualkeep),'reason':'当前入口的传递依赖/保留根'}
 if p in c['explicitRooms']:x['reason']='唯一33房Room白名单'
 elif p in c['explicitScenes']:x['reason']='唯一33房内容Scene白名单'
 elif p in c['sourceRoots']:x['reason']='原始来源、设计输入或记录，非额外可玩版本'
 elif p in c['paletteRoots']:x['reason']='现用素材画笔/工作台登记库；动态选择依赖，不按未摆入地图删除'
 elif typ(p) in ['WindwardLevel','WindwardRoomTrial','PlayerConfig']:x['reason']='保留正式/当前隔离检查/编辑模板入口支持资产；不是另一个内容地图版本'
 elif 'Forest_AbilityMigration_Graph.asset' in p:x['reason']='Approach Content.unity保护组件sharedGraph实际引用；是共享保护数据，不能随旧目录删'
 shared.append(x)
 # Propose extraction only from map suites mixed with deletion candidates; leave live palette registries in place.
 if p not in c['explicitRooms'] and p not in c['explicitScenes'] and p not in c['paletteRoots'] and p not in c['sourceRoots'] and typ(p) not in ['WindwardLevel','WindwardRoomTrial','PlayerConfig','SceneAsset'] and not p.startswith(tuple('Assets/Game/Development/Windward/'+v for v in ['CanonicalArt','AdoptedArt','LevelAuthoring/ConnectionClosure','LevelAuthoring/IntegerGrid','LevelAuthoring/Passability'])):
  dest='Assets/GameResource/Windward/Shared/'+typ(p)+'/'+by[p]['guid'][:8]+'/'+pathlib.PurePosixPath(p).name
  movements.append({'source':p,'metaSource':p+'.meta','target':dest,'metaTarget':dest+'.meta','guid':by[p]['guid'],'targetExists':physical(dest).exists(),'retainedCallers':x['directRetainedCallers'],'sourceSha256':fingerprints[p]['asset'].get('sha256'),'metaSha256':fingerprints[p]['meta'].get('sha256'),'action':'仅提案；确认后AssetDatabase.MoveAsset，GUID/meta不变；字符串路径/登记引用另列复核','executed':False})
gz('retained-scope-assets.json.gz',shared);table('retained-scope-assets.csv',shared)
table('shared-extraction-plan.csv',movements);gz('shared-extraction-plan.json.gz',movements)
# All physical files in scope: unimported files are holds, never silently deleted.
physicalholds=[];dirs=[]
for base in ['Assets/Game/Development/Windward','Assets/Game/Levels/Windward']:
 if not pathlib.Path(base).exists():continue
 for root,dnames,names in os.walk(base):
  for n in names:
   p=(pathlib.Path(root)/n).as_posix()
   if n.endswith('.meta'):continue
   if p not in by:physicalholds.append({'path':p,'reason':'磁盘存在但不在本轮Unity导入文件清单；不能推定可删',**fingerprint(p)})
  allfiles=[]
  for rr,dd,nn in os.walk(root):allfiles += [(pathlib.Path(rr)/n).as_posix() for n in nn if not n.endswith('.meta')]
  if allfiles and all(p in candidate for p in allfiles):
   q=pathlib.Path(root).as_posix();dirs.append({'path':q,'metaPath':q+'.meta','metaSha256':fingerprint(q+'.meta').get('sha256',''),'containedAssets':len(allfiles),'action':'候选文件逐项删除后，仅当现场确认为空才移除目录meta；不是递归删除授权'})
js('unimported-file-holds.json',physicalholds);table('empty-folder-candidates.csv',dirs)
# Prior non-Unity cache proposal, freshly fingerprinted; no original evidence/backups selected.
prior=json.loads(gzip.decompress(pathlib.Path('docs/implementation/art-cleanup-20261110/delete-manifest.json.gz').read_bytes()))
temp=[]
for x in prior:
 if x['group'].startswith(('D4','D5')) and physical(x['path']).is_file():
  temp.append({'path':x['path'],'group':x['group'],**fingerprint(x['path']),'action':'待确认；源码/输入保留。dist先检查服务占用；缓存仅限此精确文件','executed':False})
table('temporary-output-candidates.csv',temp)
rooms=[]
for ch in r['chapters']:
 for x in ch['rooms']:rooms.append({'name':x['name'],'membership':group(ch['graph'])+'/'+pathlib.PurePosixPath(ch['graph']).parent.name,'room':x['room'],'roomGUID':by[x['room']]['guid'],'roomId':x['id'],'scene':x['scene'],'sceneGUID':by[x['scene']]['guid'],'graph':ch['graph'],'profile':x['profile'],'status':'正式32房；玩法验收状态沿用记录，不重签'})
x=r['approach'];rooms.append({'name':'FallingMantisApproach','membership':'单独保留、不在正式活动图','room':x['room'],'roomGUID':by[x['room']]['guid'],'roomId':x['id'],'scene':x['scene'],'sceneGUID':by[x['scene']]['guid'],'graph':'无活动Graph；独立ReviewGraph待确认修复','profile':bs[x['room']]['fields'].get('_abilityProfile',''),'status':'保留布局/身份/证据；现有review.CreateEntry失败，禁止冒充可用'})
table('retained-33-rooms.csv',rooms)
md('retained-33-rooms.md','# 唯一33房内容白名单\n\n32房进入正式流程，Approach单独保留。完整GUID/稳定身份/能力配置见[CSV](retained-33-rooms.csv)。这里只规范身份，不移动资产。\n\n|房间|当前RoomDefinition|实际Scene|归属|\n|---|---|---|---|\n'+'\n'.join('|'+ '|'.join(str(x[k]) for k in ['name','room','scene','membership'])+'|' for x in rooms)+'\n')
groups=collections.defaultdict(list)
for x in manifest:groups[x['suite']].append(x)
stats=[]
for name,xs in sorted(groups.items()):
 stats.append({'suite':name,'assets':len(xs),'scenes':sum(x['type']=='SceneAsset' for x in xs),'rooms':sum(x['type']=='WindwardRoomDefinition' for x in xs),'graphs':sum(x['type']=='WindwardRoomGraph' for x in xs),'bytesIncludingMeta':sum(x['bytes']+x['metaBytes'] for x in xs),'retainedNeighbours':sum(group(p)==name for p in actualkeep&scope)})
table('delete-suite-summary.csv',stats)
md('delete-suites.md','# 逐套删除范围\n\n**每套只删除[逐文件CSV](delete-assets.csv)列出的文件及配对meta。保留邻居数非零时，父目录绝不可整删。** 全部未执行；分组仅供审阅，不是授权。\n\n|套系|候选资产|旧Scene|旧Room|旧Graph|保留邻居|含meta MiB|\n|---|---:|---:|---:|---:|---:|---:|\n'+'\n'.join(f"|{x['suite']}|{x['assets']}|{x['scenes']}|{x['rooms']}|{x['graphs']}|{x['retainedNeighbours']}|{x['bytesIncludingMeta']/1048576:.2f}|" for x in stats)+'\n')
summary={'assetFiles':len(by),'businessAssets':len(bs),'scopeAssets':len(scope),'explicitRooms':len(c['explicitRooms']),'explicitScenes':len(c['explicitScenes']),'retainedScopeAssets':len(actualkeep&scope),'deleteAssets':len(candidate),'deleteMetaFiles':sum(x['metaExists'] for x in manifest),'deleteBytesIncludingMeta':sum(x['bytes']+x['metaBytes'] for x in manifest),'candidateTypes':dict(collections.Counter(x['type'] for x in manifest)),'retainedGraphs':[p for p in sorted(actualkeep) if typ(p)=='WindwardRoomGraph'],'referenceActions':len(actions),'equivalentAliases':len(aliases),'toolReferences':len(toolrows),'toolFiles':len({x['file'] for x in toolrows}),'sourceReferences':len(recordrows),'sharedExtractionProposals':len(movements),'unimportedHolds':len(physicalholds),'temporaryOutputFiles':len(temp),'temporaryOutputBytes':sum(x['bytes'] for x in temp),'emptyFolderCandidates':len(dirs),'allProposedNotExecuted':True}
js('summary.json',summary)
print(json.dumps(summary,ensure_ascii=False,indent=2))
