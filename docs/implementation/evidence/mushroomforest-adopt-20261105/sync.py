from pathlib import Path
import json,hashlib,copy,datetime
W=Path('.utmp/mushroomforest-adopt-20261105');E=Path('docs/implementation/evidence/mushroomforest-adopt-20261105');D=Path('docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data');A=Path('Assets/Game/Development/Windward/AdoptedArt20261105')
r=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest();h=lambda s:hashlib.sha256(s.encode()).hexdigest();write=lambda p,x:Path(p).write_text(json.dumps(x,ensure_ascii=False,indent=2),encoding='utf-8')
p=r(W/'plan.json');after=r(E/'after-native.json');native=r(E/'native-source.json');placement=r(W/'placement-saved.json');cat=r(W/'before-mechanisms.json');base=r(W/'before-unity-baseline.json');scene=p['scene'];ss=sha(scene);left=p['frame'][0];top=p['frame'][1]+p['frame'][3]
old={x['globalObjectId']:x for x in cat['items']};create={x['stableId']:x for x in p['commands']['creates']};moves={x['globalObjectId']:x for x in p['moves']};images={q.get('sourceSprite'):q.get('image') for x in cat['items'] for q in x.get('parts',[])};canonical=r(D/'canonical-art.json');canonicalImages={s['name']:'canonical/'+s['name']+'.png' for s in canonical['sprites']}
for n in native:
 prior=old.get(n['globalObjectId']);behavior=json.loads(n['behaviorJson'])['MonoBehaviour'];new=prior is None
 if new:
  command=create[behavior['_sourceId']];b=copy.deepcopy(old[command['templateGlobalObjectId']]);item=next(i for i in p['items'] if i['id']==command['editorId']);b.update(editorId='mechanism:'+n['globalObjectId'],stableId=behavior['_sourceId'],sourceId=behavior['_sourceId'],x=item['x'],y=item['y'],w=item['w'],h=item['h'])
 else:b=copy.deepcopy(prior)
 b.update({k:n[k] for k in ['roomId','objectId','componentId','globalObjectId','globalComponentId','sourceName']});b.update(sourceScene=scene,sourceSceneSha256=ss,sourceWorldPosition=n['position'],sourceBehaviorJson=n['behaviorJson'],sourceBehaviorSha256=h(n['behaviorJson']),sourceComponents=[dict(globalId=c['id'],type=c['type'],sha256=h(c['json'])) for c in n['components'] if c['type']!='UnityEngine.Transform'],linkedReferences=[x for x in n['references'] if not x['property'].startswith('m_')],ownedTilemapIds=n['ownedTilemapIds'])
 if not new and n['globalObjectId'] in moves:
  m=moves[n['globalObjectId']];b['x']+=m['deltaWorld'][0];b['y']-=m['deltaWorld'][1]
  if m['kind']=='checkpoint':b['recoveryPosition']=m['targetRecoveryPosition']
 if n['kind']=='secret-wall':b.update(x=1,y=0,w=6,h=29,emptyVisual=False,previewOrder=100000,camouflageMode=True,camouflageGroup='forest1-29')
 x,y=b['x'],b['y'];parts=[]
 for part in n['parts']:
  image=canonicalImages.get(part['sprite']) or images.get(part['spriteId']);assert image,(part['sprite'],part['spriteId']);cv=lambda q:[q[0]-left,top-q[1]];tl,tr,bl=map(cv,part['corners']);parts.append(dict(image=image,matrix=[round(tr[0]-tl[0],6),round(tr[1]-tl[1],6),round(bl[0]-tl[0],6),round(bl[1]-tl[1],6),round(tl[0]-x,6),round(tl[1]-y,6)],sourceSprite=part['spriteId'],sortingLayer=part['layer'],sortingOrder=part['order']))
 b['parts']=parts;b['shapes']=[dict(id=q['id'],trigger=q['trigger'],enabled=q['enabled'],points=[[round(t[0]-left-x,6),round(top-t[1]-y,6)] for t in q['points']],label='触发范围' if q['trigger'] else '实体范围') for q in n['colliders']]
 if new:cat['items'].append(b)
 else:cat['items'][cat['items'].index(prior)]=b
assert len(native)==9 and len(cat['items'])==142
cat['revision']='native-mechanisms-20261105-mushroomforest-adopted-r6';write(D/'mechanisms.json',cat)
row=copy.deepcopy(p['row']);row['patch']=copy.deepcopy(p['patch']);row['patch']['added']=[i for i in row['patch']['added'] if 'mechanismCreation' not in i];row['patch'].pop('secretWallEdits',None)
for m in p['moves']:row['patch']['changes'].pop('mechanism:'+m['globalObjectId'],None)
row['patch']['unitySnapshot']=True;row['unitySceneSha256Current']=ss;row['acceptedFile']='Windward-地形草稿-2026-11-05 (9).json';row['acceptedMechanismEvidence']=str(E/'handoff.md').replace('\\','/');row['unityMechanismMoves']=[];row['unityMechanismCreates']=[];row['unitySecretWallEdits']=[];row['unityPorts']=p['portEdits'];row['resolvedPorts']=copy.deepcopy(row['unityPorts']);row['pendingIssues']=[dict(kind='graph-connection-review',status='not-rewired',note='本关已采用Left/4、Top/0、Top/3，旧Left/2和Top/2关闭；其他关及Graph不改，路线待验。')]
byId={q['id']:q for q in placement['expected']};maps={m['path']:m for m in after['maps']};layers=[]
for layer in p['layers']:
 m=next((m for m in after['maps'] if m['fileId']==layer['id']),None);added=next((q for q in placement['addedLayers'] if q['editorId']==layer['id']),None)
 if not m and added:m=maps[added['path']]
 if m:layers.append(dict(layer,sortingLayer=m['layer'],unitySortingOrder=m['order'],unityPath=m['path'],unityTilemapId=m['fileId']))
for q in placement['addedLayers']:
 if q['editorId'].endswith('BackgroundLower') or q['editorId'].startswith('overlap:'):
  m=maps[q['path']];layers.append(dict(id=q['editorId'],name='下部枝叶背景映射',role='decoration',order=-300,visible=True,sortingLayer=m['layer'],unitySortingOrder=m['order'],unityPath=m['path'],unityTilemapId=m['fileId']))
row['unityLayers']=layers
for q in placement['expected']:
 m=maps[q['mapPath']];c=next(c for c in m['cells'] if c['cell']==q['cell']);q['tile']=c['tile'];q['matrix']=c['matrix']
for i in row['patch']['added']:
 q=byId.get(i['id'])
 if not q:continue
 m=maps[q['mapPath']];c=next(c for c in m['cells'] if c['cell']==q['cell']);i.update(unityTile=c['tile'],unityCell=c['cell'],unityTilemapId=m['fileId'],unityTransformMatrix=c['matrix'])
 if i.get('terrainGroup'):i.update(unityRuleAsset=c['tile'],unityConnectionGroup='windward.ground')
 if 'platformCreation' in i:
  actor=next(a for a in placement['newPlatforms'] if a['id']==i['id']);i.pop('platformCreation');i['cell']=c['cell'];i['platformBinding']=dict(tilemapId=i['layer'],cell=c['cell'],actorId=None,globalObjectId=actor['globalObjectId'],sourceName=actor['path'],preserveMechanism=True);i['oneWay']=True
base['rooms'][p['roomId']]=row;base['savedAt']=datetime.datetime.now(datetime.timezone.utc).isoformat();base['snapshotId']='unity-'+h(json.dumps([(k,v.get('unitySceneSha256Current')) for k,v in base['rooms'].items()]))[:20];base['publicationNote']='MushroomForest第九版与确认v2已写入Unity；左侧主体融合隐藏墙、两只新增蘑菇、两格带支撑单向平台、背景/出口边角已采用，网页待原认证授权发布。';write(D/'unity-baseline.json',base);write(A/'UnityProgress.json',base)
mapping=dict(roomId=p['roomId'],scene=scene,placements=placement['expected'],nativeMaps={m['fileId']:dict(path=m['path'],cells=[dict(cell=c['cell'],tile=c['tile'],matrix=c['matrix']) for c in m['cells']]) for m in after['maps']},ports=row['unityPorts'],pendingIssues=row['pendingIssues'],nativeMechanisms=[b for b in cat['items'] if b['roomId']==p['roomId']],unitySceneSha256Current=ss,acceptedMechanismEvidence=row['acceptedMechanismEvidence']);write(A/'MushroomForestResourceMapping.json',mapping);write(E/'accepted-state.json',row)
print(dict(snapshot=base['snapshotId'],mechanisms=len(cat['items']),adoptedRooms=len(base['rooms']),sceneSHA=ss))
