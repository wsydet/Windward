"""Read-only completion, verification and human report. Run from project root after build_manifest.py."""
import runpy,pathlib,json,gzip,csv,collections,re,hashlib
O=pathlib.Path(__file__).resolve().parent;ROOT=pathlib.Path.cwd().resolve()
def load(n):
 p=O/n
 if n.endswith('.gz'):return json.loads(gzip.decompress(p.read_bytes()))
 v=json.loads(p.read_text(encoding='utf-8-sig'))
 return load(v['gzip']) if isinstance(v,dict) and 'gzip' in v else v
def save(n,v):
 b=json.dumps(v,ensure_ascii=False,indent=2).encode()
 (O/n).write_bytes(gzip.compress(b,mtime=0) if n.endswith('.gz') else b)
def csvout(n,rows,keys=None):
 rows=list(rows);keys=keys or list(rows[0])
 with (O/n).open('w',encoding='utf-8-sig',newline='') as f:
  w=csv.DictWriter(f,fieldnames=keys,extrasaction='ignore');w.writeheader()
  for x in rows:w.writerow({k:json.dumps(x.get(k),ensure_ascii=False) if isinstance(x.get(k),(list,dict)) else x.get(k,'') for k in keys})
def md(n,s):(O/n).write_text(s,encoding='utf-8')
def ph(p):return pathlib.Path('\\\\?\\'+str((ROOT/p).resolve()))
def fp(p):
 q=ph(p)
 if not q.is_file():return {'exists':False}
 b=q.read_bytes();return {'exists':True,'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()}
a=load('dependencies.json');b=load('business-assets.json');c=load('classification-input.json');r=load('current-roots.json');by={x['path']:x for x in a};bs={x['path']:x for x in b};keep=set(c['keep']);scope=set(c['scope']);cand=scope-keep;alias=c['aliases'];before=load('asset-fingerprints-before.json.gz');s=load('summary.json')
shared=load('retained-scope-assets.json.gz');movements=[]
for x in shared:
 p=x['path']
 if p in set(c['explicitRooms']+c['explicitScenes']+c['paletteRoots']+c['sourceRoots']) or x['type'] in ['WindwardLevel','WindwardRoomTrial','PlayerConfig','SceneAsset']:continue
 if p.startswith(tuple('Assets/Game/Development/Windward/'+v for v in ['CanonicalArt','AdoptedArt','LevelAuthoring/ConnectionClosure','LevelAuthoring/IntegerGrid','LevelAuthoring/Passability'])):continue
 dest='Assets/GameResource/Windward/Shared/'+x['type']+'/'+x['guid'][:8]+'/'+pathlib.PurePosixPath(p).name
 movements.append({'source':p,'metaSource':p+'.meta','target':dest,'metaTarget':dest+'.meta','guid':x['guid'],'targetExists':ph(dest).exists(),'retainedCallers':x['directRetainedCallers'],'sourceSha256':before[p]['asset'].get('sha256'),'metaSha256':before[p]['meta'].get('sha256'),'action':'仅提案；AssetDatabase.MoveAsset保留GUID/meta；先按共享路径引用表调整当前调用方/转译，不改冻结设计JSON','executed':False})
save('shared-extraction-plan.json.gz',movements);csvout('shared-extraction-plan.csv',movements);s['sharedExtractionProposals']=len(movements)
manifest=load('delete-assets.json.gz')
for x in manifest:
 if x['type']=='MonoScript':x['batch']='U5-obsolete-observers';x['status']='待确认；已核对无其他自有C#类型调用，但需同时停用启动参数/旧观察入口，按包规范编译验证';x['reason']='B02/B03历史观察器，只读记录旧候选/字体与退出诊断，不属于当前关卡玩法；删除源码不能用资产无入链代替编译验证'
save('delete-assets.json.gz',manifest);csvout('delete-assets.csv',manifest,['path','metaPath','guid','type','suite','batch','bytes','sha256','metaBytes','metaSha256','incomingRetained','incomingDeleteSet','toolReferences','sourceRecordReferences','reason','status','executed'])
tools=list(csv.DictReader((O/'tool-reference-actions.csv').open(encoding='utf-8-sig')));byfile=collections.defaultdict(list)
for x in tools:byfile[x['file']].append(x)
texts={p.as_posix():p.read_text(encoding='utf-8-sig') for p in pathlib.Path('Assets/Game').rglob('*.cs')}
special={
 'WindwardAuthoringAssets.cs':'保留EnsureFolder/CreateLevel/ResolveResourcePath等当前共用API；现有Legacy隐式源已移除。旧Root枚举只作发现，并过滤33房/有效素材；不能删除整个类。新增共享迁移应走前缀转译或常量更新，冻结JSON不改。',
 'WindwardLevelAuthoringAdapter.cs':'保留当前工作台与Discover；保留现存目录过滤，按当前Graph/Room GUID展示权威入口。移除旧地图快捷入口/恢复选项，不能把通用目录字面量当成所有旧资产的保留理由。',
 'WindwardCanonicalArt.cs':'现用新版图集入口，必须保留Catalog/Resolve/RegisterLibrary及图库；旧目录中仍登记的Tiles/Materials按保留清单留下。未登记旧Sprite候选删除不等于删除这个工具。',
 'WindwardForest29.cs':'保留Hash/Seed/Resolve与新版跳转；Generate在CanonicalArt.Available时走新版登记。删除旧独立Sprite前停用非Canonical回退生成及直接显示旧Sprite的窗口分支，避免从冻结旧catalog重新导入缺失图片。',
 'WindwardTerrainSuites.cs':'保留现用库ID、当前规则瓦片路径和Canonical分支；旧独立Sprite生成/回退分支改为明确退役提示。当前库JSON与Tiles/Materials不能随旧预览整目录删。',
 'WindwardForestDecorations.cs':'拆分当前采用装饰查询与旧Sprite预览/生成分支；当前Canonical窗口跳转保留，删除项涉及的旧直接路径停止提供为现用入口。',
 'WindwardLayeredDecorations.cs':'保留当前图层与新版Canonical入口；旧背景/覆盖素材的直接路径按共享迁移转译，旧重建入口停用。不要整体删掉图层功能。',
 'WindwardReviewDelta.cs':'旧输入比较/来源定位是历史诊断用途；移到只读归档模式，原Legacy已删时提示从本批备份恢复，不能自动生成另一套活动关卡。'}
fileactions=[];indirect=[]
for p,rows in sorted(byfile.items()):
 t=texts.get(p)
 if t is None:
  try:t=pathlib.Path(p).read_text(encoding='utf-8-sig')
  except:t=''
 classes=re.findall(r'\b(?:class|struct)\s+([A-Za-z_]\w*)',t)
 menus=re.findall(r'\[MenuItem\("([^"]+)"',t)
 symbols=sorted(set(classes));users={}
 for symbol in symbols:
  matches=[];pat=re.compile(r'\b'+re.escape(symbol)+r'\b')
  for q,v in texts.items():
   if q==p:continue
   for i,l in enumerate(v.splitlines(),1):
    if pat.search(l):matches.append({'file':q,'line':i,'context':l.strip()[:240]})
  if matches:users[symbol]=matches
 action=special.get(pathlib.Path(p).name,'旧关卡专项生成/试玩/验收工具：先冻结其旧菜单/Build/Prepare/Launch/Run入口（证据代码保留可归档）；若类内有当前共享加载/常量，单独保留并转向共享资产。原样复现需从本批备份恢复输入。不得直接把旧输入替换成新图后继续沿用旧验收结论。')
 if all(x['match']=='broad-root' for x in rows) and pathlib.Path(p).name not in special:action='通用目录枚举线索；保留功能，按33房及当前库清单过滤。此记录不能单独证明硬依赖，不据此停用整个工具。'
 fileactions.append({'file':p,'lines':sorted({int(x['line']) for x in rows}),'literals':sorted({x['literal'] for x in rows}),'classes':symbols,'menus':menus,'action':action,'directTypeCallerCount':sum(len(v) for v in users.values()),'executed':False})
 for sym,us in users.items():
  for u in us:indirect.append({'targetFile':p,'symbol':sym,**u,'classification':'静态类型调用线索；实际是否执行旧地图分支须逐方法检查，不等于所有调用都应删除'})
save('tool-file-actions.json',fileactions);csvout('tool-file-actions.csv',fileactions);save('tool-type-callers.json.gz',indirect)
md('old-tools.md','# 旧工具逐文件处理方案\n\n[逐行路径线索](tool-reference-actions.csv)含210项、109个文件：114项精确文件、72项目录前缀、24项宽泛根目录。宽泛枚举不是硬依赖。每项命中的完整删除资产路径见tool-reference-targets.json.gz；[逐文件动作及菜单](tool-file-actions.csv)列类名、菜单、行号。tool-type-callers.json.gz另列静态类型引用，执行前逐方法复查，不能直接删这109个文件。字符串拼接/反射等无法穷举，仍是执行前检查项。\n\n当前共享API与现用画笔保留；旧生成、原图恢复、历史专项试玩入口停用或改只读归档。历史脚本保留来源，不保证删输入后还能无备份重放。停止旧入口不能改变当前正式路线、布局、机关或能力。\n\n'+'\n'.join('## '+x['file']+'\n\n'+x['action']+'\n\n- 路径所在行：'+', '.join(map(str,x['lines']))+'\n- 菜单：'+('；'.join(x['menus']) or '无MenuItem；由类/脚本调用，见类型调用表')+'\n' for x in fileactions))
# Exact direct path/GUID matches requiring update if shared assets move.
moveidx={x['source']:x for x in movements};guididx={x['guid']:x for x in movements};pathrefs=[]
for p,t in texts.items():
 for n,l in enumerate(t.splitlines(),1):
  for old,x in moveidx.items():
   if old in l or x['guid'] in l:
    pathrefs.append({'file':p,'line':n,'old':old,'new':x['target'],'guid':x['guid'],'action':'确认迁移后更新当前路径常量或经ResolveResourcePath转译；GUID对象引用不改','context':l.strip()[:300]})
csvout('shared-direct-source-references.csv',pathrefs,['file','line','old','new','guid','action','context'])
outside=[]
for x in a:
 if x['type']=='UnityEditor.SceneAsset' and x['path'] not in scope:
  p=x['path'];role='第三方TMP示例，不在Windward旧关卡范围' if p.startswith('Assets/TextMesh Pro/') else '正式基础流程场景' if p.startswith('Assets/Game/Scenes/') else '通用框架/工作台验收或手感实验室；本轮不授权删' if p.startswith('Assets/Game/Development/') else '用途待单独确认；无Windward Room/Graph绑定，非本轮地图版本'
  outside.append({'path':p,'guid':x['guid'],'role':role,'action':'保留/本轮范围外'})
csvout('non-windward-scenes.csv',outside)
# Verify the post-plan graph virtually; no serialized asset is changed.
def deps(p):
 out=set(by.get(p,{}).get('dependencies',[]))-{p}
 for k,v in bs.get(p,{}).get('fields',{}).items():
  if k in ['_scenePath','_contentScenePath'] and v in by:out.add(v)
 return {alias.get(q,q) for q in out}
bad=[{'source':p,'target':q} for p in keep&set(by) for q in deps(p) if q in cand]
guidmap=collections.defaultdict(list)
for p,x in by.items():guidmap[x['guid']].append(p)
after={p:{'asset':fp(p),'meta':fp(p+'.meta')} for p in sorted(by)};changes=[p for p in before if before[p]!=after[p]]
verification={'assetFingerprintsCompared':len(before),'changedAssetsOrMetas':changes,'missingAssets':[p for p,v in after.items() if not v['asset']['exists']],'missingMetas':[p for p,v in after.items() if not v['meta']['exists']],'duplicateAssetGUIDs':{g:v for g,v in guidmap.items() if len(v)>1},'whitelistIntersectionDelete':sorted((set(c['explicitRooms'])|set(c['explicitScenes']))&cand),'virtualRetainedToDeleteEdges':bad,'virtualExtraRooms':c['extraRooms'],'virtualExtraContentScenes':c['extraScenes'],'plannedSharedTargetConflicts':[x['target'] for x in movements if x['targetExists']],'plannedSharedDuplicateTargets':[p for p,n in collections.Counter(x['target'] for x in movements).items() if n>1],'legacyCandidates':[x['path'] for x in manifest if x['suite']=='Legacy-three-chapters'],'method':'AssetDatabase直接依赖+Level/Room真实场景字符串+当前工作台登记根；只在内存映射等价引用，不写资产。不是删除后或运行验证。','noAssetMutation':not changes}
save('verification-results.json',verification);save('asset-fingerprints-after.json.gz',after);save('summary.json',s)
md('shared-dependencies.md',f'''# 共享依赖与迁出提案

只保留33份内容地图，不等于只剩33个文件。当前范围内保留{ s['retainedScopeAssets'] }个导入资产，包含Room/Scene、角色/机关资源、规则瓦片、画笔素材库、正式/隔离配置、来源图与记录。[逐文件清单](retained-scope-assets.csv)列GUID、用途和直接保留引用方。

当前采用目录CanonicalArt20261104、AdoptedArt20261105、ConnectionClosure20261031里的有效资产继续留原位；不能因目录日期旧而搬走。之前已经迁移的1,318份美术/共享瓦片位于GameResource/Windward，本轮不重复迁移。

[共享迁出逐项提案](shared-extraction-plan.csv)共{len(movements)}项。每项列source/meta、target/meta、原GUID/SHA和保留引用方；目标采用短GUID目录避免冲突及长路径。已核对目标不存在、目标互不重复。全部未移动。该表是未来AssetDatabase.MoveAsset方案，不能作为手工移动或目录删除命令。现用登记/源JSON不改；先改当前读取常量或路径转译，再核对加载同GUID。直接源码路径/GUID命中另见[表](shared-direct-source-references.csv)，拼接前缀仍需按old-tools逐方法复核。

|依赖|保留原因|处理方案|
|---|---|---|
|ForestAbilityMigration20261031/Profiles/F、W、FW|当前33房能力/正式起始F引用|提议迁至Shared/WindwardAbilityProfile，GUID不变；只换位置，不改能力值|
|ForestAbilityMigration20261031/Forest_AbilityMigration_Graph.asset|Approach Content.unity的WindwardRoomProtectionPiece.sharedGraph实际引用|作为保护组件共享数据单独保留/迁出；不作为旧路线入口。不清空、不换主图，避免改变保护/碰撞编辑行为|
|S4/Life/Scheme及其必要子资源|当前PlayerConfig仍使用角色装配|保留依赖闭包；提议迁出共享部分，不删Scheme所在父目录|
|NewTileScenes20261105/PrologueA/Tiles|采用关卡仍用的59份原生Tile|保留59份Tile及依赖；旧预览Scene可列删；Tile迁出时保留GUID/碰撞数据|
|CollapseSources、Carriers、SecretWalls等存活Prefab/素材|当前Scene与机关真实引用|共享资源保留，绝不因名字带Candidate/Original删掉；迁出不改Prefab内容|
|当前TerrainRules与各29种规则素材库|工作台可动态选取，未摆入地图也有效|按保留表保护完整登记库；图库源码和当前分支保留|
|FW分支Continuation Graph|引用同一批当前Room，用于现有隔离检查|保留为测试拓扑，不复制另一套地图，不当正式路线|

现有保留Graph为3张正式Graph＋FW隔离Graph＋Approach保护数据Graph。拟新增Approach单房ReviewGraph仍须确认。旧目录不能全部消失的原因已逐项列出；等共享迁出后才可能清理空壳。只删除清单文件，不递归删父目录。
''')
md('reference-actions.md','''# 删除前的精确引用改动（尚未执行）

[CSV](reference-actions.csv)和[JSON](reference-actions.json)逐项给出源资产、字段、旧/新GUID及fileID。

1. SummitFwCandidate/Trial.asset及ReverseReviews20261109/R1至R9/Trial.asset，共10份Trial.graph，改指当前Summit_Graph。10个候选RoomDefinition已逐份核对完整加载序列化字段相同；候选Graph在Room引用规范化后完整字段相同。因此可保留现有隔离配置/证据，删除1张重复Graph和10份重复Room，而无需改能力、连接或Scene。正式Route不变。这10个实际保留入链处理完才能删重复Graph。
2. Approach的IntegerGridV6 ReviewTrials/Forest/FallingMantisApproach/Trial.asset.graph当前指不含Approach的Forest主图，CreateEntry只读预检报`Sequence contains no matching element`。先拟建同目录ReviewGraph.asset，单节点引用原Room、无连接、原稳定身份及原场景保持；再仅绑定该Trial.graph，以原Profile和authoringReview做独立检查。不接正式路线，不借主图新增边。独立图的坐标/入口参数实施前从现有Room与源记录取证，不凭空创建新的玩法数据。

第2项不能视为本轮已修复：文件尚未创建、GUID未生成。其现有场景保护组件引用另一个共享Graph，该引用**保留**；不要借修复查看入口顺便清空sharedGraph。若独立查看需要更多改动，停止该部分并另列方案，不改布局和碰撞。

当前10个保留资产到候选集合的入链均有上述精确动作。虚拟重绑后闭包无删除项；实际资产还没重绑，所以当前不能直接执行删除。Graph重复等价证明在classification-input.json的equivalence/aliases，原始字段证据在business-assets.json。所有.meta/GUID保留，不手写YAML。
''')
md('holds-and-rollback.md','''# 保留、归档、待确认与回退

**保留**：33房Room/实际Scene、3个正式Host与4个流程Scene、当前Graph/路线/配置、实时依赖与工作台登记库、Approach全部布局及稳定身份、Mountain33房对比索引/97图及来源、设计JSON、网页源码/冻结采用数据、成功/失败证据。完整资产白名单见retained-scope-assets.csv；项目外Mountain和PackageCache不修改。

**归档而不抹除**：旧Unity地图/Level/Trial/Config在从Assets删除前，按原相对路径连同.meta保存本批不可变备份及SHA；旧失败原件、历史生成/验收脚本、源图来历、旧采用记录保留来源含义。docs与.utmp历史证据不是本次删除项。旧路径的纯来源文字可以留，实际文件链接需转本批备份或权威入口；source-record-references.csv列3,651项路径线索，不应整体改写历史。归档备份在Assets外，避免导入成第二套可玩版本；同盘备份不等于释放同量磁盘。

**候选删除**：只限delete-assets.csv的逐项Unity资产/meta，以及temporary-output-candidates.csv的具体构建/缓存文件。212个空目录仅在列出的文件删完、现场再次确认真正为空后移除其目录meta。不能递归清空目录。临时项沿用此前提案并重新取指纹，不含源脚本、原截图、原输入、真实存档或本轮前后备份。dist先确认没有服务使用。

**待确认/执行门槛**：本清单整体尚未获删除确认；10个Trial重绑、Approach独立入口修复、222项共享迁出均未执行。旧工具109文件含直接/前缀/泛用线索，按逐文件表处理，类型调用表只是静态线索，不等于完成运行覆盖。2个B02/B03历史观察器脚本另列U5，已查自有C#无外部类型调用，但RuntimeInitialize/启动参数与历史复现仍需停用/保留来源，并主动编译。47张非Windward场景另列non-windward-scenes.csv，其中第三方示例、通用验收/手感实验室、SampleScene不混入旧地图；通用示例是否另清需要独立范围，不能承诺项目总共只剩33张Scene。

执行顺序：

1. 确认本次具体表和版本指纹。重新核对Unity Edit/Play/Trial/编译/清理/未保存Scene、运行服务及最新Git状态；任何文件SHA已变就退出该项重审，不覆盖后来改动。
2. 将所有将改/删/迁文件及.meta、相关源码/ProjectSettings/本次清单、历史证据原件按当前未提交状态备份至`.utmp/level-cleanup-approved-<时间>/before/`。逐项校验SHA和可还原性，不能用Git HEAD替代工作区。
3. 先处理共享资源位置及当前路径转译、旧工具入口、精确Trial引用及Approach查看修复；本轮不授权改正式Route绑定、布局/碰撞/机关/能力/事件/连接。经MCP核对引用后，再删除精确旧关卡和旧配置，最后删其专属美术/预览。工具未解除的项目保持阻塞。
4. Unity文件通过AssetDatabase处理，.meta成对且GUID不变。涉及C#按包内unity-validation规范主动请求编译，等真实编译/域重载完成再读Console；资产刷新成功不代表编译完成。核对当前33房、3章CreateEntry、39个Build场景、画笔、缺失引用、显示/碰撞必要抽检；不重玩暂缓两房、不冒签Jump或32房通关。人工入口前完成编译门槛。
5. 留执行后指纹、操作日志、缺失检查与测试范围。不得提交、推送、发布、升级、改框架/外部Mountain或清空存档。

回退：停止本批会话，按Move表逆向AssetDatabase.MoveAsset，恢复删文件及原meta至原路径；先比对后续修改，冲突逐项处理。只还原本批明确源码/配置，不整仓回滚、不恢复旧真实存档。刷新后复核原GUID、子资源fileID、场景与工作台入口；若有源码恢复则按正式规范主动编译。历史复现同时取回配套依赖，不能只恢复一张Scene。
''')
md('README.md',f'''# 32房＋保留Approach：完整删除提案 · 2026-11-10

**本轮只保存清单与接续记录，没有删除、移动、重命名或修改Unity资产，也没有改代码、正式路线或启动Play。全部操作等待确认。** 当前工作区是依据，早期“Legacy仍正式”“FW只候选”的记录已由[资源迁移和32房采用](../art-relocation-and-route-20261110/README.md)替代；本提案取代迁移前的旧路径删除清单，不能把两份清单叠加执行。

当前内容只保留序章4＋森林18＋山顶10＝正式32房，以及不在活动图的FallingMantisApproach，共33份唯一RoomDefinition/实际内容Scene。保留Mountain33房参考索引、97图和来源记录；不是再保留一套Legacy可玩地图。旧地图删除前保全原件/证据回退包，包放Assets外。

|版本/内容|当前身份|处理|
|---|---|---|
|ConnectionClosure序章/森林/山顶的实际Room与Scene|当前正式32房；VeryClose真实Scene仍为ReturnSeamR2|保留、唯一编辑源；正式绑定不动|
|FallingMantisApproach|额外保留第33份资产，不接正式路线|保留Scene/Room/证据；独立查看入口有断配，先修复方案后才能交付可用入口|
|SummitFwCandidate的10份Room及Graph|与现用房间完整字段等价的重复引用层|先重绑10份保留Trial.graph，再删重复11资产|
|当前FW分支/严格检查/Review配置|使用同一批33房的检查入口，未复制地图|保留必要入口及其Config/Profile；不能当作正式通关结论|
|旧Legacy三章、历代候选/诊断布局、旧预览Scene|退出当前内容白名单|逐文件列删；先解除工具并保全证据|
|旧目录里的能力/角色/保护Graph/机关/Tile|仍被当前房间/画笔使用的共享依赖|保留；单列迁出方案，不能随父目录删|
|Mountain参考图/来源、设计/采用JSON、网页工作台源码/冻结数据、测试证据|来源与采用/失败成功依据|保留；不是可再生成缓存|
|构建dist、Python/TS缓存|可再生成产物|具体文件另表，确认后且无服务占用再清|

核查了{len(by):,}个导入资产、{len(bs):,}份地图业务配置。地图/相关美术审计范围{len(scope):,}个资产；保留{len(keep&set(by)&scope):,}个支持资产，候选删除**{len(cand):,}个资产＋同数.meta**，约{s['deleteBytesIncludingMeta']/1048576:.2f} MiB。其中旧Scene263、旧Room158、旧Graph27、Level2015、Trial1997、PlayerConfig2064；其余为专属美术/旧预览等，含2个需编译验证的历史观察器脚本。目录名和日期未作为有效版本判据。

另列299个确切缓存/构建输出文件，约{s['temporaryOutputBytes']/1048576:.2f} MiB；与Unity资产数量分开，未把`.utmp`原件/备份混进清理。全部只提案，不表示这些文件已可立即删除。

## 从哪里进入

编辑：当前三张Graph的节点→真实ContentScene；[33房路径/GUID/稳定身份表](retained-33-rooms.csv)和[可读表](retained-33-rooms.md)为唯一房间白名单。不要从旧Scene文件名猜当前版本。

正式运行：FrameworkScene→主菜单“重新开始”确认/当前存档“继续”→MenuCatalog.First→PrologueChapter→ForestChapter→SummitChapter。3章Graph路径、Host、Level、Trial、Config、39个启用Build场景都在[current-roots.json](current-roots.json)。正式初始F/真实事件授W沿用上一轮已实现状态，不再变更。

隔离检查：使用retained-scope-assets.csv中保留的当前Trial/Review/严格测试配置，仍引用白名单33份内容。Approach现有Review的CreateEntry预检失败，见[精确引用方案](reference-actions.md)，本轮未修复，不能把其Level链接当作已验证能运行。

## 具体确认材料

|文档/清单|内容|
|---|---|
|[逐套范围](delete-suites.md)|每套资产/Scene/Room/Graph数量、仍需保留的邻居，不是整目录删除命令|
|[完整删除CSV](delete-assets.csv)|每个路径、meta、GUID、SHA、大小、类型、批次、保留入链、工具/来源引用编号、阻塞和理由|
|[完整执行前数据](delete-assets.json.gz)|与CSV同集合；保留全部原始入链、配对meta及指纹，9,274项逐一可核对|
|[共享依赖与迁出](shared-dependencies.md)|保留用途、仍有依赖的旧目录、222项共享资源逐文件source→target提案|
|[精确引用变更](reference-actions.md)|10份Trial.graph重绑＋Approach独立查看图修复；未实施|
|[旧工具逐文件动作](old-tools.md)|109个文件、210条路径线索、菜单、当前共用API与旧入口拆分、静态类型调用方|
|[缓存/构建输出](temporary-output-candidates.csv)|299个确切路径及新SHA；dist需先核服务|
|[保留/归档/待确认及回退](holds-and-rollback.md)|范围外场景、来源证据保护、执行先后顺序、审批与回退细节|
|[验证结果](verification-results.json)|17,472资产及meta前后指纹、GUID、白名单、虚拟引用闭包；不冒充实际删除验证|

保留支持入口比33个文件多：每房Scene还需要Room/Tile/Prefab，Level/Trial/PlayerConfig可有正式与当前隔离配置；它们不等于额外旧内容地图。项目另有47张通用/第三方/基础流程Scene，见[范围说明](non-windward-scenes.csv)，没有混进当前33房或默认为旧Windward关卡。

## 本轮验证与尚未执行

通过Unity MCP只读导出GUID/直接依赖/加载后的序列化字段，补充动态场景字符串、菜单/Route/Graph节点/工作台登记根；按完整字段证明重复资产等价，再在内存计算未来引用闭包。实际保留资产到候选集合仍有10个引用，需要先重绑；虚拟重绑后无删除项、无额外Room或内容Scene。没有改GUID、拆meta或通过Build Settings单独判断资源无用。

17,472份资产及meta前后SHA一致，缺失0、资产GUID重复0，33房白名单与候选交集0。222项拟迁出目标无现有冲突、无重复；并未移动。纯报告不需要编译，本轮未请求编译/试玩。正式删除后仍需按包规范执行导入、编译、缺失引用、显示/必要碰撞检查，不能用本轮只读核查代替。

玩法状态沿用：FlyingMantis/TravelWithMantis不可通过并暂缓，JumpMushroom留用户自测；不代签32房全通，不重放已执行位移。Travel/Crossroad和Between专用配对等布局/连接保护不变。旧历史33/33输入与65/66方向不是全部地图已验收。

接续从本页→reference-actions→shared-dependencies→old-tools→delete-assets按指纹重新核对。用户确认前所有迁移、引用改动、旧工具改动、删除及批量归档均未执行。
''')
print(json.dumps({'summary':s,'verification':verification,'toolTypeCallerRows':len(indirect),'sharedDirectPathRows':len(pathrefs)},ensure_ascii=False,indent=2))
