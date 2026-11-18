"""Rebase only the four adopted local room snapshots; never publishes a website."""
from pathlib import Path
import ast, copy, datetime, hashlib, itertools, json, math, sys
from PIL import Image

ROOT=Path.cwd()
OUT=ROOT/'docs/implementation/screenshot-issues-20261115'
DATA=ROOT/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
digest=lambda text:hashlib.sha256(text.encode()).hexdigest()
base=read(OUT/'backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json')
sprites={x['id']:x for x in base['unitySprites']}
tiles={x['id']:x for x in base['unityTiles']}
old_tile_count=len(tiles)
images={}
missing={}

def sprite(texture,rect):
    x,y,w,h=rect; left=math.floor(x+.0001); bottom=math.floor(y+.0001)
    integer=[left,bottom,math.ceil(x+w-.0001)-left,math.ceil(y+h-.0001)-bottom]
    texture_sha=sha(texture)
    found=next((v['id'] for v in sprites.values() if v.get('sourceTextureSha256')==texture_sha and v.get('sourceRect')==integer),None)
    if found is None:
        key=texture_sha+':'+str(integer)
        missing[key]={'texture':texture,'rect':integer}
        raise ValueError('No existing sprite export for '+str(missing[key]))
    return found

# Reuse the established native UV math without executing its historical migration driver.
source=ROOT/'.utmp/batch-writeback-20261107/sync-web.py'
tree=ast.parse(source.read_text(encoding='utf-8-sig'))
for node in tree.body:
    if isinstance(node,ast.FunctionDef) and node.name in {'affine','box','item'}:
        exec(compile(ast.Module(body=[node],type_ignores=[]),str(source),'exec'),globals())

sys.path.insert(0,str(ROOT/'docs/design/planning/screenshot-issues-20261115'))
from inspect_serialized import load
changes=[]
for name in ['PrologueA','PrologueC','FirstStep','BrokenRoad']:
    room=next(r for r in base['rooms'].values() if r['name']==name)
    snapshot=read(OUT/(name+'-after.json'))
    if name=='BrokenRoad':
        flower_cells={tuple(x['cell']) for x in read(OUT/'brokenroad-details-adopted.json')}
        body=next(m for m in snapshot['maps'] if m['enabled'] and m['path'].endswith('9201271789905852344/Tiles'))
        physical=next(m for m in snapshot['maps'] if '6271823670962273789/Tiles' in m['path'])
        details=copy.deepcopy(body);details.update(fileId='1829203354',path=body['path'].rsplit('/',1)[0]+'/SurfaceDetails',layer='WW_TerrainDecor',order=3,layerValue=4)
        details['cells']=[c for c in body['cells'] if tuple(c['cell']) in flower_cells]
        body['cells']=[c for c in body['cells'] if tuple(c['cell']) not in flower_cells]
        physical['cells']=[c for c in physical['cells'] if tuple(c['cell']) not in flower_cells]
        snapshot['maps'].append(details)
    maps={m['fileId']:m for m in snapshot['maps']}
    old_by_key={(str(i.get('unityTilemapId')),tuple(i.get('cell',i.get('unityCell',[])))):i for i in room['patch']['added'] if i.get('unityTilemapId')}
    old_by_path={i.get('unitySourcePath'):i for i in room['patch']['added'] if i.get('unitySourcePath')}
    adopted_maps={str(x['unityTilemapId']):x for x in room['unityLayers'] if x.get('unityTilemapId')}
    additions=[];handled=set();frame=room['frame']
    for m in snapshot['maps']:
        if not m['active']:continue
        if m['fileId'] not in adopted_maps and not (name=='BrokenRoad' and m['fileId']=='1829203354'):continue
        for c in m['cells']:
            key=(m['fileId'],tuple(c['cell']));old=old_by_key.get(key)
            is_new_body=name=='PrologueC' and m['path'].endswith('9201271789905852344/Tiles') and c['cell'][0] in range(-20,-16) and c['cell'][1]==-11
            is_detail=name=='BrokenRoad' and m['fileId']=='1829203354'
            if not c['texture']:continue
            identity=m['path']+':'+str(c['cell'])
            role='decoration' if is_detail else (old.get('role','terrain') if old else adopted_maps[m['fileId']]['role'])
            lid=m['fileId'];order=m['layerValue']*100000+m['order']
            value=item(c,frame,identity,lid,role,order,m['enabled'])
            if value is None:continue
            value.update(unityTilemapId=m['fileId'],cell=c['cell'],oneWay=role=='platform')
            if old is not None:
                merged=copy.deepcopy(old);merged.update(value);merged['id']=old['id'];value=merged;handled.add(old['id'])
            elif role=='hazard':
                exemplar=next((v for v in old_by_key.values() if str(v.get('unityTilemapId'))==m['fileId'] and v.get('hazardBinding')),None)
                if exemplar:value['hazardBinding']=copy.deepcopy(exemplar['hazardBinding'])
            additions.append(value)
    # Keep native mechanisms/pickups outside the tile ownership. Update board render geometry only.
    for entry in room['patch']['added']:
        if entry['id'] in handled:continue
        if entry.get('unityTilemapId'):
            if str(entry['unityTilemapId']) in adopted_maps:continue
            key=(str(entry['unityTilemapId']),tuple(entry.get('cell',entry.get('unityCell',[]))))
            if name=='BrokenRoad' and key[0] in {body['fileId'],physical['fileId']} and key[1] in flower_cells:continue
        current=next((s for s in snapshot['sprites'] if s['path']==entry.get('unitySourcePath')),None)
        if current and '__FRouteRepair_' in current['path']:
            value=item(current,frame,current['path'],entry['layer'],entry['role'],entry['order'],current['active'] and current['enabled']);merged=copy.deepcopy(entry);merged.update(value);additions.append(merged)
        else:additions.append(entry)
    if name=='BrokenRoad':
        for current in snapshot['sprites']:
            if '__FRouteRepair_' not in current['path'] or not current['active'] or not current['enabled']:continue
            if current['path'] in old_by_path:continue
            value=item(current,frame,current['path'],'unity-froute-sprites','decoration',current['layerValue']*100000+current['order'])
            value.update(nativeOwnerPath=current['path'].rsplit('/',1)[0],preserveNativeCollision=True)
            additions.append(value)
    room['patch']['added']=additions
    if name=='BrokenRoad':
        room['unityLayers'].append({'id':'1829203354','name':'SurfaceDetails','role':'decoration','order':400003,'visible':True,'sortingLayer':'WW_TerrainDecor','unitySortingOrder':3,'unityPath':details['path'],'unityTilemapId':'1829203354'})
        room['unityLayers'].append({'id':'unity-froute-sprites','name':'F route native board art','role':'decoration','order':500005,'visible':True})
    if name=='FirstStep':
        # Hazard native contours are owned by the serialized Unity traps, not inferred from rectangles.
        room['patch']['notes']=room['patch'].get('notes','')+'; 2026-11-15 thorns exposed +1 world Y, six visible-contour trigger owners; default checkpoint left.'
    scene=ROOT/'Assets/Game/Levels/Windward'/('Prologue' if name.startswith('Prologue') else 'Forest')/(name+'_Content.unity')
    asset=scene.with_name(name+'.asset')
    room['scene']=scene.relative_to(ROOT).as_posix()
    room['unitySceneSha256Current']=sha(scene);room['unityRoomAssetSha256Current']=sha(asset)
    room['artRevision']='screenshot-issues-20261115'
    room['localAdoptionReceipt']='docs/implementation/screenshot-issues-20261115/README.md'
    room['localAdoptionScope']={'localChecksVerified':True,'fullRouteVerified':False,'performanceSpikesResolved':False,'verificationScope':'nine screenshot local geometry/contact checks; see receipt','sourceScene':scene.relative_to(ROOT).as_posix()}
    if name=='PrologueC':
        parsed=load(asset);data=next(v[1] for v in parsed.values() if v[0]=='MonoBehaviour')
        for collection in ['unityPorts','resolvedPorts']:
            for port in room.get(collection,[]):
                if port.get('key')=='Left/0' and 'spawn' in port:port['spawn']=[64.5,-3.09]
    changes.append({'name':name,'items':len(additions),'sceneSha256':sha(scene)})

# Match the saved native checkpoint behavior and the six actual thorn owners.
def catalog_before(filename):
    backup=OUT/'backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'/filename
    return read(backup if backup.exists() else DATA/filename)
mechanisms=catalog_before('mechanisms.json');hazards=catalog_before('hazards.json')
for change in changes:
    name=change['name'];room=next(r for r in base['rooms'].values() if r['name']==name)
    snap=read(OUT/(name+'-after.json'));components=snap['components']
    for entry in mechanisms['items']:
        if entry['roomId']!=room['roomId']:continue
        entry['sourceSceneSha256']=change['sceneSha256']
        if entry.get('kind')!='checkpoint':continue
        component=next((c for c in components if c['id']==entry['componentId']),None)
        if component is None:raise ValueError('Missing native checkpoint')
        behavior=json.loads(component['json'])
        if name=='BrokenRoad' and entry['componentId']=='967164785':behavior['MonoBehaviour']['_recoveryPosition']={'x':18.5,'y':4.409999847412109}
        entry['sourceBehaviorJson']=json.dumps(behavior,ensure_ascii=False,separators=(',',':'))
        entry['sourceBehaviorSha256']=digest(entry['sourceBehaviorJson'])
        for member in entry.get('sourceComponents',[]):
            if str(member.get('globalId','')).endswith('-'+component['id']+'-0'):member['sha256']=entry['sourceBehaviorSha256']
        if name=='PrologueC':
            entry['sourceWorldPosition'][1]+=1;entry['y']-=1
        entry['localAdoptionReceipt']='docs/implementation/screenshot-issues-20261115/README.md'
    if room['roomId'] in hazards['rooms']:hazards['rooms'][room['roomId']]['sourceSceneSha256']=change['sceneSha256']
    if name!='FirstStep':continue
    data=hazards['rooms'][room['roomId']]
    serialized=load(ROOT/room['scene'])
    transform_ids={v[1]['m_GameObject']['fileID']:k for k,v in serialized.items() if v[0]=='Transform'}
    owners={c['path']:serialized[int(c['id'])][1]['m_GameObject']['fileID'] for c in components if int(c['id']) in serialized and serialized[int(c['id'])][1].get('m_GameObject')}
    def world(path,point):
        tid=transform_ids[owners[path]]
        while tid:
            t=serialized[tid][1];rotation=t['m_LocalRotation']
            assert abs(rotation['x'])+abs(rotation['y'])+abs(rotation['z'])<1e-7 and abs(rotation['w']-1)<1e-7
            point=[point[n]*t['m_LocalScale'][axis]+t['m_LocalPosition'][axis] for n,axis in enumerate(['x','y'])]
            tid=t['m_Father']['fileID']
        return point
    old={r['name']:r for r in data['regions']};regions=[]
    guid=(ROOT/room['scene']).with_suffix('.unity.meta').read_text().split('guid: ')[1].splitlines()[0]
    for poly in [c for c in components if c['type']=='UnityEngine.PolygonCollider2D']:
        trap=next((c for c in components if c['path']==poly['path'] and c['type']=='Game.Entity.EntityContactTrap'),None)
        if trap is None:continue
        physics=json.loads(poly['json'])['PolygonCollider2D'];behavior=json.loads(trap['json'])['MonoBehaviour']
        paths=physics['m_Points']['m_Paths'];points=[world(poly['path'],[p['x']+physics['m_Offset']['x'],p['y']+physics['m_Offset']['y']]) for path in paths for p in path]
        xmin=min(p[0] for p in points);ymin=min(p[1] for p in points);bounds=[xmin,ymin,max(p[0] for p in points)-xmin,max(p[1] for p in points)-ymin]
        region=copy.deepcopy(old.get(poly['path'],{}))
        region.update(objectId=str(owners[poly['path']]),name=poly['path'],stableId=behavior['_stableId'],damage=behavior['_payload'],interval=behavior['_interval'],colliders=[{'type':poly['type'],'isTrigger':True,'offset':physics['m_Offset'],'enabled':True,'paths':paths}],nativePhysics=[{'path':poly['path'],'id':f"GlobalObjectId_V1-2-{guid}-{poly['id']}-0",'trigger':True,'effector':False,'bounds':bounds,'json':poly['json']}])
        regions.append(region)
    assert len(regions)==6
    data['regions']=regions;data['localAdoptionReceipt']='docs/implementation/screenshot-issues-20261115/README.md'
    for item in room['patch']['added']:
        if item.get('hazardBinding'):item['hazardBinding']['regionObjectIds']=[r['objectId'] for r in regions]

base['unityTiles']=list(tiles.values())
base['savedAt']=datetime.datetime.now(datetime.timezone.utc).isoformat()
base['publicationNote']='2026-11-15 local screenshot geometry/contact checks completed; online publication not performed. Measured transition loading spikes remain; full route not certified.'
base['snapshotId']='unity-screenshot-'+digest(json.dumps(changes,sort_keys=True))[:20]
(OUT/'baseline-sync-check.json').write_text(json.dumps({'rooms':changes,'missingSprites':missing,'newTileEntries':len(tiles)-old_tile_count},indent=2),encoding='utf-8')
if '--write' in sys.argv:
    # Preserve every unrelated room/top-level JSON value byte-for-byte.
    original=(DATA/'unity-baseline.json').read_text(encoding='utf-8-sig')
    decoder=json.JSONDecoder();parsed=decoder.decode(original)
    for key in ['savedAt','publicationNote','snapshotId','unityTiles']:
        old=json.dumps(parsed[key],ensure_ascii=False,separators=(',',':'));new=json.dumps(base[key],ensure_ascii=False,separators=(',',':'))
        token=json.dumps(key)+':';start=original.index(token)+len(token);_,end=decoder.raw_decode(original,start);original=original[:start]+new+original[end:]
    for row in changes:
        room=next(r for r in base['rooms'].values() if r['name']==row['name']);token=json.dumps(room['roomId'])+':';start=original.index(token)+len(token);_,end=decoder.raw_decode(original,start);original=original[:start]+json.dumps(room,ensure_ascii=False,separators=(',',':'))+original[end:]
    (DATA/'unity-baseline.json').write_text(original,encoding='utf-8')
    for filename,value in [('mechanisms.json',mechanisms),('hazards.json',hazards)]:
        target=DATA/filename;backup=OUT/'backup/docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'/filename
        if not backup.exists():backup.write_bytes(target.read_bytes())
        target.write_text(json.dumps(value,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
print(json.dumps({'rooms':changes,'missingSprites':len(missing)},ensure_ascii=False))
