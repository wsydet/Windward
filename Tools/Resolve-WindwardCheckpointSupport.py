"""Read-only audit of four forest respawn origins and source BoxCollider support."""
import ast
import hashlib
import json
import math
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
OLD=Path('C:/Users/wuyu/My/Mountain')
BASE=ROOT/'Migration/Mountain'
INPUTS={}
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def load(name):
    p=BASE/name;INPUTS[p.relative_to(ROOT).as_posix()]=sha(p)
    return json.loads(p.read_text(encoding='utf-8-sig'))

# Reuse only the read-only parser definitions/initialization, not its catalog-writing driver.
helper=ROOT/'Tools/Resolve-WindwardCameraCheckpoints.py'
INPUTS[helper.relative_to(ROOT).as_posix()]=sha(helper)
tree=ast.parse(helper.read_text(encoding='utf-8'));prefix=[]
for node in tree.body:
    if isinstance(node,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='scenes' for t in node.targets):break
    prefix.append(node)
else:raise ValueError('Parser driver boundary changed')
api={'__file__':str(helper)}
exec(compile(ast.Module(body=prefix,type_ignores=[]),str(helper),'exec'),api)
Context=api['Context'];walk=api['walk'];chain=api['chain']

def matmul(a,b):return [[sum(a[i][k]*b[k][j] for k in range(3)) for j in range(3)] for i in range(3)]
def point(m,x,y):return {'x':m[0][0]*x+m[0][1]*y+m[0][2],'y':m[1][0]*x+m[1][1]*y+m[1][2]}
def bounds(ps):return {s:{a:f(p[a] for p in ps) for a in 'xy'} for s,f in [('min',min),('max',max)]}
def get_transform(go):
    c=go[0]
    return next(c.ref(x['component']) for x in go[2]['m_Component'] if c.blocks[x['component']['fileID']]['type']==4)
def pose(t):
    m=[[1.,0.,0.],[0.,1.,0.],[0.,0.,1.]];active=True;proof=[]
    for obj in chain(t):
        c,i,d,e=obj;q=d['m_LocalRotation'];assert abs(q['x'])<1e-7 and abs(q['y'])<1e-7
        angle=2*math.atan2(q['z'],q['w']);co=math.cos(angle);si=math.sin(angle);p=d['m_LocalPosition'];s=d['m_LocalScale']
        m=matmul(m,[[co*s['x'],-si*s['y'],p['x']],[si*s['x'],co*s['y'],p['y']],[0,0,1]])
        go=c.ref(d['m_GameObject']);active=active and bool(go[2]['m_IsActive'])
        proof.append({'context':c.key,'source':e,'name':go[2]['m_Name'],'activeSelf':go[2]['m_IsActive'],
                      'position':p,'rotation':q,'scale':s})
    return m,active,proof

room_data=load('room-reconstruction-catalog.json')
checkpoint_data=load('camera-checkpoint-regions.json')
mechanisms=load('mechanism-source-catalog.json')
entries=load('confiner-entry-exit.json')
tilemaps=load('tilemap-instance-catalog.json')
root=Context('Assets/Level/Level-Forest/Level-Forest.unity','forest')
boxes=[];other_collider_types={};script_assets={}
for meta in (OLD/'Assets').rglob('*.cs.meta'):
    import re
    match=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig'),re.M)
    if match:script_assets[match[1]]=meta.relative_to(OLD).as_posix()[:-5]
for c in walk(root):
    for ident,block in c.blocks.items():
        if block['stripped']:continue
        typ=block['type']
        if typ in (58,60,64,66,68,70,19719996):other_collider_types[typ]=other_collider_types.get(typ,0)+1
        if typ!=61:continue
        obj=c.obj(ident);d=obj[2];go=c.ref(d['m_GameObject']);t=get_transform(go)
        m,active,proof=pose(t);off=d['m_Offset'];size=d['m_Size']
        vertices=[point(m,off['x']+dx*size['x']/2,off['y']+dy*size['y']/2) for dx,dy in [(-1,-1),(1,-1),(1,1),(-1,1)]]
        attached=[];body=None;ancestors=chain(t)
        for n in reversed(ancestors):
            ng=n[0].ref(n[2]['m_GameObject'])
            for ref in ng[2]['m_Component']:
                fid=ref['component']['fileID'];bt=n[0].blocks[fid]['type']
                if bt==50 and body is None:
                    b=n[0].ref(ref['component']);body={'context':b[0].key,'source':b[3],'configuration':b[2]}
        for ref in go[2]['m_Component']:
            fid=ref['component']['fileID'];bt=c.blocks[fid]['type']
            if bt==114:
                s=c.ref(ref['component']);attached.append({'source':s[3],'scriptPath':script_assets.get(s[2].get('m_Script',{}).get('guid')),'configuration':s[2]})
        boxes.append({'id':c.key+'/box-'+str(ident),'source':obj[3],'name':go[2]['m_Name'],
                      'gameObjectSource':go[3],'tag':go[2]['m_TagString'],'layer':go[2]['m_Layer'],
                      'configuration':d,'worldPosition':point(m,0,0),'worldCenter':point(m,off['x'],off['y']),
                      'worldVertices':vertices,'worldAabb':bounds(vertices),'worldMatrixXY':m,'transformChain':proof,
                      'activeInHierarchy':active,'enabled':bool(d['m_Enabled']),'isTrigger':bool(d['m_IsTrigger']),
                      'rigidbody':body,'attachedScripts':attached})

targets=['forest/572031565','forest/754588450','forest/1490415776','forest/1658144489']
target_checkpoints=[o for o in room_data['objects'] if o['kind']=='checkpoint' and
                    any(o['id'].startswith(room+'/') for room in targets)]
assert len(target_checkpoints)==4
for cp in target_checkpoints:
    p=cp['position'];print(cp['roomId'],p,flush=True)
    for b in boxes:
        a=b['worldAabb']
        if b['activeInHierarchy'] and b['enabled'] and not b['isTrigger'] and a['min']['x']-2<=p['x']<=a['max']['x']+2 and abs(a['max']['y']-p['y'])<6:
            print(b['id'],b['name'],b['tag'],a,'scripts',[s['scriptPath'] for s in b['attachedScripts']],flush=True)

out={'scope':'Full forest BoxCollider2D serialized initial shapes. Candidate support only; no Unity physics or S2 acceptance.',
     'boxCount':len(boxes),'otherColliderTypes':other_collider_types,'boxes':boxes,
     'sources':[{'path':p,'sha256':h} for p,h in sorted(api['HASHES'].items())],
     'inputs':[{'path':p,'sha256':h} for p,h in INPUTS.items()]}
for item in out['sources']:assert sha(OLD/item['path'])==item['sha256']
(BASE/'checkpoint-support-boxes.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('Box sources',len(boxes),'other types',other_collider_types)

# RuleTile-generated GameObjects are not serialized scene PrefabInstances and were absent above.
visual=load('visual-source-catalog.json')
tiles={t['source']:t for t in visual['tileAssets']}
platform_guid='68f00d58e3ade574786049a638e4ce6f'
platform_path=api['source'](platform_guid)
platform=Context(platform_path,'platform-prefab')
platform_go=platform.obj(4399194261594171275)
platform_box=platform.obj(4399194261594171273)
platform_effector=platform.obj(4399194261594171274)
assert platform_go[2]['m_TagString']=='Platform'
assert platform_box[2]['m_Enabled'] and not platform_box[2]['m_IsTrigger'] and platform_box[2]['m_UsedByEffector']
assert platform_effector[2]['m_Enabled'] and platform_effector[2]['m_UseOneWay']
rule_path='Library/PackageCache/com.unity.2d.tilemap.extras@2.2.5/Runtime/Tiles/RuleTile/RuleTile.cs'
assert 'guid: 9d1514134bc4fbd41bb739b1b9a49231' in api['read'](rule_path+'.meta')
rule_code=api['read'](rule_path)
assert 'instantiatedGameObject.transform.localPosition = gameObjectTranslation + tmpMap.CellToLocalInterpolated(position + tmpMap.tileAnchor);' in rule_code
assert 'instantiatedGameObject.transform.localScale = gameObjectScale;' in rule_code
code_specs={
    'Assets/Script/RebirthArea.cs':[(14,18)],
    'Assets/Script/RebirthControl.cs':[(33,48),(53,95),(98,112)],
    'Assets/Script/PlayerControl.cs':[(162,177),(440,465),(904,942),(995,1021)],
    'Assets/Script/Machine/MoveMachineControl.cs':[(70,100),(208,265),(269,284)],
    'Assets/Script/Machine/BrokenStone.cs':[(32,59)],
    rule_path:[(343,385),(394,425)]}
snippets=[]
for path,ranges in code_specs.items():
    text=api['read'](path);lines=text.splitlines()
    snippets.append({'path':path,'sha256':api['HASHES'][path],
                     'encodingNote':'Code identifiers/ASCII preserved; non-UTF8 comments may be replacement-decoded. Raw bytes hashed.',
                     'ranges':[{'start':a,'end':b,'code':'\n'.join(f'{i}: {lines[i-1]}' for i in range(a,b+1) if not lines[i-1].strip().startswith('//'))} for a,b in ranges]})

# Verify animation clip references from the source player controller; times are clip-local declarations.
player_source=Context('Assets/Prefab/Player.prefab','player-prefab')
player_anim=next(player_source.obj(i) for i,b in player_source.blocks.items() if b['type']==95)
controller_guid=player_anim[2]['m_Controller']['guid']
controller_path=None
for meta in (OLD/'Assets').rglob('*.controller.meta'):
    if 'guid: '+controller_guid in meta.read_text(encoding='utf-8-sig'):
        controller_path=meta.relative_to(OLD).as_posix()[:-5];break
assert controller_path
controller=api['read'](controller_path);api['read'](controller_path+'.meta')
events=[]
for path in ['Assets/Anim/temp-anim/death.anim','Assets/Anim/temp-anim/rebirth.anim']:
    guid=re.search(r'^guid: (\w+)',api['read'](path+'.meta'),re.M)[1]
    assert guid in controller, path
    doc=api['document'](path);block=next(b for b in doc.values() if b['type']==74);clip=api['parsed'](block)
    events.append({'path':path,'controllerPath':controller_path,'events':clip['m_Events'],
                   'note':'Referenced by source controller. State transitions, clip speeds and wall-clock sequencing are not simulated.'})

spawned=[];all_spawn_counts={};all_spawn_map_ids=[]
identity={f'e{i}{j}':int(i==j) for i in range(4) for j in range(4)}
for entry in tilemaps['maps']:
    data=json.loads((ROOT/entry['path']).read_text(encoding='utf-8'))
    assert sha(ROOT/entry['path'])==entry['sha256']
    config=data['effectiveConfiguration'];arr=config['m_TileObjectToInstantiateArray'];map_count=0
    for cell in data['cells']:
        index=cell['indices']['m_TileObjectToInstantiateIndex']
        if index==65535:continue
        assert index<len(arr)
        prefab=arr[index]['m_Data']
        if not prefab.get('fileID'):continue
        map_count+=1
        if not any(data['id'].startswith(room+'/') for room in targets):continue
        assert prefab.get('guid')==platform_guid
        tile=tiles[cell['tileSource']];td=tile['configuration']
        api['read'](tile['source']);api['read'](tile['source']+'.meta')
        assert td['m_DefaultGameObject']==prefab
        assert all(r['m_GameObject']==prefab and r['m_RuleTransform']==0 for r in td['m_TilingRules'])
        assert config['m_TileOrientationMatrix']==identity
        assert config['m_TileMatrixArray'][cell['indices']['m_TileMatrixIndex']]['m_Data']==identity
        w=data['worldMatrix']
        assert all(abs(w[i][j]-int(i==j))<1e-7 for i in range(3) for j in range(3)),data['id']
        anchor=cell['worldAnchor'];bc=platform_box[2];off=bc['m_Offset'];size=bc['m_Size']
        aabb={side:{a:anchor[a]+off[a]+sign*size[a]/2 for a in 'xy'} for side,sign in [('min',-1),('max',1)]}
        spawned.append({'id':data['id']+'/spawn-'+','.join(map(str,cell['cell'])),
                        'mapId':data['id'],'cell':cell['cell'],'tileSource':cell['tileSource'],
                        'spawnIndex':index,'serializedPrefabReference':prefab,'worldOrigin':anchor,
                        'predictedColliderAabb':aabb,'activeInHierarchy':data['activeInHierarchy'],
                        'prefabColliderEnabled':bool(bc['m_Enabled']),'geometryBasis':'Source RuleTile StartUp plus fixed/identity transforms; Unity instance unverified',
                        'sourceComponentRole':data['roleFromEnabledComponents']})
    if map_count:
        all_spawn_counts[entry['levelId']]=all_spawn_counts.get(entry['levelId'],0)+map_count
        all_spawn_map_ids.append({'mapId':entry['id'],'spawnCellCount':map_count,'sourceComponentRole':entry['roleFromEnabledComponents']})

forest_entry=next(e for e in entries['entries'] if e['levelId']=='forest')
physical=next(b for b in forest_entry['serializedPlayerColliders'] if b['enabled'] and not b['isTrigger'])
body_config=physical['configuration'];scale=forest_entry['worldScale']
assert scale['y']==1
foot_offset=body_config['m_Offset']['y']-body_config['m_Size']['y']/2
by_object={o['id']:o for o in room_data['objects']}
by_checkpoint={c['id']:c for c in checkpoint_data['regions'] if c['kind']=='checkpoint'}
records=[]
for old in target_checkpoints:
    cp=by_checkpoint[old['id']];p=cp['checkpointPosition'];room=old['roomId']
    assert p=={a:cp['worldPosition'][a] for a in 'xy'}
    assert cp['tag']=='BirthArea' and all(c['configuration']['m_Offset']=={'x':0,'y':0} for c in cp['colliders'])
    below=[s for s in spawned if s['activeInHierarchy'] and s['predictedColliderAabb']['min']['x']-1e-7<=p['x']<=s['predictedColliderAabb']['max']['x']+1e-7 and s['predictedColliderAabb']['max']['y']<=p['y']+foot_offset]
    top=max(s['predictedColliderAabb']['max']['y'] for s in below)
    nearest=[s for s in below if abs(s['predictedColliderAabb']['max']['y']-top)<1e-7]
    # Both facing variants: the old collider has an asymmetric X offset but the same foot height.
    body_variants=[]
    for facing in (-1,1):
        offset=body_config['m_Offset'];size=body_config['m_Size']
        aabb={side:{'x':p['x']+facing*offset['x']+sign*size['x']/2,
                    'y':p['y']+offset['y']+sign*size['y']/2} for side,sign in [('min',-1),('max',1)]}
        body_variants.append({'facing':facing,'bodyAabbAtTeleport':aabb})
    nearby=[]
    for m in mechanisms['mechanisms']:
        if by_object[m['id']]['roomId']!=room:continue
        tests=[]
        for collider in m['colliders']:
            a=collider['worldAabb']
            tests.append({'worldAabb':a,'enabled':collider['enabled'],'isTrigger':collider['isTrigger'],
                          'coversRespawnX':a['min']['x']<=p['x']<=a['max']['x'],
                          'topBelowRespawnFeet':a['max']['y']<=p['y']+foot_offset})
        nearby.append({'id':m['id'],'kind':m['kind'],'initialWorldPosition':m['worldPosition'],
                       'initialResetWorldPosition':m.get('initialResetWorldPosition'),'colliderTests':tests,
                       'sourceResetRule':mechanisms['sourceResetRules'][m['kind']]})
    serial_under=[b['id'] for b in boxes if b['activeInHierarchy'] and b['enabled'] and not b['isTrigger']
                  and b['tag']!='Player' and b['worldAabb']['min']['x']<=p['x']<=b['worldAabb']['max']['x']
                  and top-1e-7<=b['worldAabb']['max']['y']<=p['y']+foot_offset]
    records.append({'checkpointId':cp['id'],'sourceRoomId':room,'sourceRoomName':next(r['sourceName'] for r in room_data['rooms'] if r['id']==room),
                    'checkpointSource':cp['source'],'serializedReBirthPosUnusedByPlayer':cp['configuration']['reBirthPos'],
                    'triggerTransformWorldPosition':cp['worldPosition'],'triggerColliders':cp['colliders'],
                    'codeRespawnOrigin':p,'respawnOriginMeaning':'RebirthControl.OnTriggerStay2D stores collider Transform world position; Back assigns it directly. Latest callback can replace it.',
                    'priorStaticGridTopGap':old['gridDirectlyBelowReferencePoint']['verticalGap'],
                    'oneWaySupportCandidates':nearest,'predictedPlatformTopY':top,'originToPlatformTopGap':p['y']-top,
                    'bodyFootOffset':foot_offset,'initialFeetToPlatformTopGap':p['y']+foot_offset-top,
                    'conditionalSettledPlayerOrigin':{'x':p['x'],'y':top-foot_offset},
                    'settledPositionCondition':'No horizontal input or later checkpoint overwrite; source-sized body; generated one-way platform present and physics accepts landing. Not an observed runtime result.',
                    'bodyVariants':body_variants,'sameRoomMechanisms':nearby,'serializedSolidBoxesCloserUnderOrigin':serial_under,
                    'preservedCrossRoomGridRelations':[r for q in old['queries'] for r in q['gridRelations'] if not r['sameSourceRoom']],
                    'runtimeVerified':False})

source_hashes=dict(api['HASHES'])
for data in (room_data,checkpoint_data,mechanisms,entries,tilemaps):
    for s in data['sources']:
        assert s['path'] not in source_hashes or source_hashes[s['path']]==s['sha256']
        source_hashes[s['path']]=s['sha256']
for p,h in source_hashes.items():assert sha(OLD/p)==h,p
for p,h in INPUTS.items():assert sha(ROOT/p)==h,p
summary={'targetCheckpoints':len(records),'forestSerializedBoxes':len(boxes),'expandedSpawnCandidatesInFourRooms':len(spawned),
         'allSceneSpawnCellReferences':all_spawn_counts,'allSceneMapsWithSpawnReferences':len(all_spawn_map_ids),
         'sourcesVerified':len(source_hashes),'runtimeVerified':False}
result={'schemaVersion':1,'scope':'Four source respawn origins and conditional one-way support. No checkpoints moved, no physics/route acceptance; S2 remains gated.',
        'summary':summary,'checkpoints':records,'generatedPlatforms':spawned,
        'allSceneSpawnReferenceInventory':all_spawn_map_ids,
        'platformPrefab':{'path':platform_path,'gameObject':platform_go[2],'box':platform_box[2],'effector':platform_effector[2],
                          'note':'RuleTile.StartUp replaces prefab root position/rotation/scale. Do not add saved root X=-1.25 to cell anchor.'},
        'sourcePlayerBody':physical,'codeEvidence':snippets,'animationEvidence':events,
        'serializedBoxEvidence':{'path':'Migration/Mountain/checkpoint-support-boxes.json','sha256':sha(BASE/'checkpoint-support-boxes.json')},
        'inputs':[{'path':p,'sha256':h} for p,h in INPUTS.items()],
        'sources':[{'path':p,'sha256':h} for p,h in sorted(source_hashes.items())]}
(BASE/'checkpoint-support-audit.json').write_text(json.dumps(result,ensure_ascii=False,indent=2,allow_nan=False)+'\n',encoding='utf-8')
(ROOT/'docs/implementation/evidence/checkpoint-support-summary.json').write_text(json.dumps({'summary':summary,'catalogSha256':sha(BASE/'checkpoint-support-audit.json'),
    'points':[{'id':r['checkpointId'],'teleport':r['codeRespawnOrigin'],'platformTop':r['predictedPlatformTopY'],
               'oldGridGap':r['priorStaticGridTopGap'],'platformGap':r['originToPlatformTopGap'],'conditionalSettledOrigin':r['conditionalSettledPlayerOrigin']} for r in records]},ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(summary))
for r in records:print(r['sourceRoomId'],r['originToPlatformTopGap'],r['conditionalSettledPlayerOrigin'])
