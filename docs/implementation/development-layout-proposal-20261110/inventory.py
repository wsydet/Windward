"""Read-only Unity file/reference inventory; writes proposal artifacts only, never moves assets."""
import pathlib,os,re,json,csv,hashlib,collections,gzip,subprocess
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/development-layout-proposal-20261110';D='Assets/Game/Development';W=D+'/Windward';plans=[]
def add(src,dst,role,status='proposed-move'):plans.append({'source':src,'target':dst,'role':role,'status':status})
add(W+'/LevelAuthoring/ConnectionClosure20261031','Assets/Game/Levels/Windward','当前32房及保留Approach、三章Graph/Host/路线与正式配置')
add(W+'/LevelAuthoring/IntegerGridV6_20261102',W+'/Reviews/Visual','现行效果查看配置，复用正式Scene，含Approach独立ReviewGraph')
add(W+'/LevelAuthoring/Passability20261107',W+'/Reviews/Passability','现行通行检查、专用配对与FW隔离配置，不是额外正式路线')
add(W+'/CanonicalArt20261104','Assets/GameResource/Windward/Terrain/Canonical','现用规范素材、规则、连接策略与catalog')
add(W+'/AdoptedArt20261105','Assets/GameResource/Windward/Terrain/Adopted','已采用地形资产、房间专用瓦片/Prefab/背景及冻结映射')
for n in ['CoolForestRock','DarkEarth','EarthStone','Foliage','Forest','ForestRock','GreyEarth','PurpleSummit']:
 add(W+'/'+n+'29_20261104','Assets/GameResource/Windward/Terrain/Themes/'+n,'现用主题画笔、Tile、素材与catalog')
add(W+'/ForestDecorations_20261104','Assets/GameResource/Windward/Art/Decorations/Forest','森林装饰素材库与catalog')
add(W+'/TopFragments_20261104','Assets/GameResource/Windward/Terrain/Fragments/Top','顶部片段素材与catalog')
add(W+'/OriginalRoomReferences20261109','Assets/Game/References/Windward/MountainRooms','老项目97图及33项来源索引，整组保留、便于Unity内查看')
add(W+'/TerrainRules20261102','Assets/Game/Authoring/Windward/SourceData/TerrainRules','冻结地形规则JSON，保留原内容，通过读取转译处理旧路径')
add(W+'/NewTileScenes20261105','Assets/Game/Authoring/Windward/SourceData/PlacementRules','现存PrologueA放置JSON与规则说明；不是旧可玩Scene')
for n in ['Config','Scenes','LevelAcceptance','LevelAuthoring']:add(D+'/'+n,D+'/'+n,'通用手感实验/加载验收/制作样板，符合开发用途，先原位保留','keep')
known={x['source'] for x in plans};shells=[]
for parent in [R/W,R/W/'LevelAuthoring']:
 for p in parent.iterdir():
  if p.is_dir() and p.relative_to(R).as_posix() not in known and p.name!='LevelAuthoring':
   fs=[q for q in p.rglob('*') if q.is_file() and q.suffix!='.meta'];shells.append({'path':p.relative_to(R).as_posix(),'nonMetaFiles':len(fs),'status':'empty-shell-review' if not fs else 'unclassified'})
files=[];guids={};stats=[];folder_meta=[]
for plan in plans:
 root=R/plan['source'];xs=[]
 for p in sorted(root.rglob('*')):
  if not p.is_file() or p.suffix=='.meta':continue
  src=p.relative_to(R).as_posix();meta=pathlib.Path(str(p)+'.meta');m=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig'),re.M) if meta.exists() else None;guid=m[1] if m else '';dest=plan['target']+'/'+p.relative_to(root).as_posix();data=p.read_bytes();item={'source':src,'target':dest,'guid':guid,'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest(),'metaSHA256':hashlib.sha256(meta.read_bytes()).hexdigest() if meta.exists() else '', 'role':plan['role'],'status':plan['status']};files.append(item);xs.append(item)
  if guid:guids[guid]=item
 for directory in [root]+[p for p in root.rglob('*') if p.is_dir()]:
  meta=pathlib.Path(str(directory)+'.meta')
  if meta.exists():folder_meta.append({'source':meta.relative_to(R).as_posix(),'target':plan['target']+('/'+directory.relative_to(root).as_posix() if directory!=root else '')+'.meta','sha256':hashlib.sha256(meta.read_bytes()).hexdigest(),'status':plan['status']})
 stats.append(dict(plan,files=len(xs),bytes=sum(x['bytes'] for x in xs)))
edges=[];pathrefs=[];roompaths=[];scanned=0
prefixes=[x['source'] for x in plans if x['status']=='proposed-move'];allowed={'.asset','.unity','.prefab','.mat','.anim','.controller','.cs','.json','.py','.ps1','.cmd','.sh'}
for base in [R/'Assets',R/'Tools']:
 for p in base.rglob('*'):
  if not p.is_file() or p.suffix not in allowed:continue
  try:text=p.read_text(encoding='utf-8-sig')
  except UnicodeError:continue
  scanned+=1;src=p.relative_to(R).as_posix()
  for guid in set(re.findall(r'\bguid:\s*([0-9a-f]{32})',text)):
   if guid in guids:edges.append({'source':src,'target':guids[guid]['source'],'guid':guid,'scope':'static-text-object-reference'})
  hits=[prefix for prefix in prefixes if prefix in text]
  for i,line in enumerate(text.splitlines(),1):
   for prefix in hits:
    if prefix in line:pathrefs.append({'source':src,'line':i,'root':prefix,'occurrences':line.count(prefix),'kind':'code-or-tool' if p.suffix in {'.cs','.py','.ps1','.cmd','.sh'} else 'serialized-or-source-data'})
   m=re.search(r'^\s*_contentScenePath:\s*(.*)$',line)
   if m and src.startswith(W+'/'):roompaths.append({'room':src,'scenePath':m[1]})
def csvwrite(name,rows):
 with (O/name).open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.DictWriter(f,fieldnames=list(rows[0]) if rows else ['empty']);w.writeheader();w.writerows(rows)
for name,rows in [('root-plan.csv',stats),('asset-move-proposal.csv',files),('folder-meta-proposal.csv',folder_meta),('guid-reference-edges.csv',edges),('path-reference-actions.csv',pathrefs),('room-scene-paths.csv',roompaths),('empty-or-unclassified.csv',shells)]:csvwrite(name,rows)
summary={'proposalOnly':True,'assetChanges':0,'scanScope':['Assets','Tools'],'textFilesScanned':scanned,'plannedMoveFiles':sum(x['status']=='proposed-move' for x in files),'keptFiles':sum(x['status']=='keep' for x in files),'roomSceneStringFields':len(roompaths),'staticGuidEdges':len(edges),'pathReferenceRows':len(pathrefs),'codeToolPathReferenceFiles':len({x['source'] for x in pathrefs if x['kind']=='code-or-tool'}),'webSourcesAndRuntimeReflectionVerified':False,'unityMcpUsed':False,'roots':stats,'shells':shells}
(O/'inventory.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8');(O/'git-status.txt.gz').write_bytes(gzip.compress(subprocess.run(['git','status','--short','--untracked-files=all'],capture_output=True,check=True).stdout));print(json.dumps({k:v for k,v in summary.items() if k not in ['roots','shells']},ensure_ascii=False,indent=2))
