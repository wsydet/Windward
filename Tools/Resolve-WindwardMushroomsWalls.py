"""Static directional mushrooms and visual secret walls; Mountain stays read-only."""
import runpy
from pathlib import Path
api=runpy.run_path(str(Path(__file__).with_name('Resolve-WindwardMechanisms.py')))
globals().update({k:v for k,v in api.items() if not k.startswith('__')})
MUSH='fa9b7f7e5003cdf46b7a600dc038d095';WALL='5ecc4e5fea74fe5499e2ab602abf8603'
prior_animation_guids=set(animations)
def get_transform(go):
    c,_,d,_=go
    return next(c.ref(x['component']) for x in d['m_Component'] if c.blocks[x['component']['fileID']]['type']==4)
def matmul(a,b):return [[sum(a[i][k]*b[k][j] for k in range(3)) for j in range(3)] for i in range(3)]
def point(m,p):return {'x':m[0][0]*p['x']+m[0][1]*p['y']+m[0][2],'y':m[1][0]*p['x']+m[1][1]*p['y']+m[1][2]}
def pose(t):
    m=[[1.,0.,0.],[0.,1.,0.],[0.,0.,1.]];z=0.;sz=1.;active=True;proof=[]
    for obj in chain(t):
        c,i,d,e=obj;q=d['m_LocalRotation'];assert abs(q['x'])<1e-7 and abs(q['y'])<1e-7,'Non-planar rotation'
        assert abs(q['z']**2+q['w']**2-1)<1e-5,'Invalid rotation'
        angle=2*math.atan2(q['z'],q['w']);co=math.cos(angle);si=math.sin(angle);p=d['m_LocalPosition'];s=d['m_LocalScale']
        m=matmul(m,[[co*s['x'],-si*s['y'],p['x']],[si*s['x'],co*s['y'],p['y']],[0,0,1]])
        z+=sz*p['z'];sz*=s['z'];go=c.ref(d['m_GameObject']);active=active and bool(go[2]['m_IsActive'])
        proof.append({'context':c.key,'source':e,'name':go[2]['m_Name'],'activeSelf':go[2]['m_IsActive'],'position':p,'rotation':q,'scale':s})
    return m,z,active,proof
def projected(c,ident,fields):
    block=c.blocks[ident]
    if block['stripped']:
        d=parsed(block);return projected(c.child(d['m_PrefabInstance']['fileID']),d['m_CorrespondingSourceObject']['fileID'],fields)
    values={}
    for field in fields:
        match=re.search(r'^  '+re.escape(field)+r': ([^\r\n]+)',block['raw'],re.M)
        if match:values[field]=yaml.load(match[1],Loader=yaml.CSafeLoader)
    base=copy.deepcopy(values);overrides=[];array_count=0
    if 'm_TilesCount' in fields:
        section=re.search(r'^  m_Tiles:(.*?)(?=^  \w|\Z)',block['raw'],re.M|re.S)
        values['m_TilesCount']=len(re.findall(r'^  - first:',section[1],re.M)) if section else 0
        base['m_TilesCount']=values['m_TilesCount']
    addresses={(c.guid,ident)};cursor=c
    while cursor.parent:
        for mod in cursor.mods:
            target=mod['target']
            if (target.get('guid'),target['fileID']) not in addresses:continue
            prop=mod['propertyPath'];parts=prop.split('.')
            if prop=='m_Tiles.Array.size' and 'm_TilesCount' in fields:
                values['m_TilesCount']=int(mod['value'])
            elif parts[0] in fields and 'Array' not in parts:
                value=mod['value']
                if isinstance(value,str):value=yaml.load(value,Loader=yaml.CSafeLoader) if value else mod['objectReference']
                elif value is None:value=mod['objectReference']
                node=values
                for p in parts[:-1]:node=node.setdefault(p,{})
                node[parts[-1]]=value
            else:
                array_count+=1;continue
            overrides.append({'context':cursor.parent.key,'sourceFile':cursor.parent.path,'instanceLine':cursor.parent.blocks[int(cursor.key.rsplit('/',1)[1])]['line'],'property':prop,'value':mod['value'],'target':target})
        aliases=set();instance_id=int(cursor.key.rsplit('/',1)[1])
        for aid,ab in cursor.parent.blocks.items():
            if ab['stripped']:
                ad=parsed(ab);ref=ad['m_CorrespondingSourceObject']
                if ad['m_PrefabInstance']['fileID']==instance_id and (ref.get('guid'),ref['fileID']) in addresses:aliases.add((cursor.parent.guid,aid))
        addresses=aliases;cursor=cursor.parent
    return {'source':{'file':c.path,'line':block['line'],'fileID':str(ident)},'base':base,'effective':values,'overrides':overrides,'unexpandedOtherOverrideCount':array_count}
items=[]
for level,root in roots.items():
    for c in walk(root):
        for ident,b in c.blocks.items():
            if b['stripped'] or b['type']!=114 or not (MUSH in b['raw'] or WALL in b['raw']):continue
            obj=c.obj(ident);kind='directional-mushroom' if obj[2]['m_Script']['guid']==MUSH else 'secret-wall'
            go=c.ref(obj[2]['m_GameObject']);t=get_transform(go);matrix,z,active,proof=pose(t)
            position=point(matrix,{'x':0,'y':0});position['z']=z
            r={'id':c.key+'/'+kind+'-'+str(ident),'levelId':level,'kind':kind,'name':go[2]['m_Name'],'source':obj[3],'baseConfiguration':parsed(b),'configuration':obj[2],'worldPosition':position,'worldMatrixXY':matrix,'activeInHierarchy':active,'scriptEnabled':bool(obj[2]['m_Enabled']),'transformChain':proof,'components':[]}
            for component in go[2]['m_Component']:
                ci=component['component']['fileID'];cc=go[0];typ=cc.blocks[ci]['type']
                if typ in (1839735485,19719996,66,483693784):
                    fields={1839735485:['m_Color','m_Origin','m_Size','m_TileAnchor','m_TileOrientation','m_TilesCount'],19719996:['m_Enabled','m_IsTrigger','m_UsedByComposite','m_Offset'],66:['m_Enabled','m_IsTrigger','m_GeometryType','m_GenerationType','m_Offset','m_EdgeRadius'],483693784:['m_Enabled','m_SortingOrder']}[typ]
                    r['components'].append({'unityClassId':typ,**projected(cc,ci,fields)})
                elif typ==61:
                    box_obj=cc.obj(ci);d=box_obj[2];assert not d.get('m_AutoTiling') and not d.get('m_UsedByComposite') and not d.get('m_EdgeRadius'),'Unsupported box mode'
                    vertices=[point(matrix,{'x':d['m_Offset']['x']+sx*d['m_Size']['x']/2,'y':d['m_Offset']['y']+sy*d['m_Size']['y']/2}) for sx,sy in [(-1,-1),(1,-1),(1,1),(-1,1)]]
                    r['components'].append({'unityClassId':typ,'source':box_obj[3],'configuration':d,'worldVertices':vertices,'worldCenter':point(matrix,d['m_Offset']),'worldAabb':{edge:{a:fn(v[a] for v in vertices) for a in 'xy'} for edge,fn in [('min',min),('max',max)]}})
                elif typ==95:
                    animator=cc.obj(ci);r['components'].append({'unityClassId':typ,'source':animator[3],'configuration':animator[2]})
                    if animator[2]['m_Controller'].get('guid'):animation(animator[2]['m_Controller']['guid'])
            if kind=='directional-mushroom':
                d=obj[2];direction='up' if d['isUp'] else 'right' if d['dirX']==1 else 'left' if d['dirX']==-1 else None
                assert direction,'Unsupported launch direction';r['direction']=direction
                r['derivedOutputs']={'player':{'x':None if d['isUp'] else d['dirX']*d['xMashSpeedX'],'y':d['mashSpeedY'] if d['isUp'] else d['xMashSpeedY'],'frameParameter':d['mashJumpFrame']},'machine':{'x':None if d['isUp'] else d['dirX']*0.75*d['xMashSpeedX'],'y':d['mashSpeedY'] if d['isUp'] else d['xMashSpeedY'],'frameParameter':d['mashJumpFrame']},'nullXMeaning':'Up branch does not assign horizontal speed; not a zero-X command','coordinateRule':'World gameplay X/Y from script parameters; do not rotate launch vector by artwork Transform'}
            else:
                tilemaps=[x for x in r['components'] if x['unityClassId']==1839735485];assert len(tilemaps)==1,'Expected Tilemap on secret wall'
                r['serializedTileCount']=tilemaps[0]['effective']['m_TilesCount']
                r['exactWorldTriggerGeometry']=None;r['geometryStatus']='Tilemap/composite generated geometry not reconstructed; serialized tile count is not a trigger polygon or visible-pixel count'
            items.append(r)
for p in ['Assets/Script/Machine/MashroomControl.cs','Assets/Script/Machine/MashroomControl.cs.meta','Assets/Script/WallSecret.cs','Assets/Script/WallSecret.cs.meta']:read(p)
for p,h in HASHES.items():assert hashlib.sha256((SOURCE/p).read_bytes()).hexdigest()==h,'Source drift '+p
counts={level:{kind:sum(r['levelId']==level and r['kind']==kind for r in items) for kind in ['directional-mushroom','secret-wall']} for level in scenes}
result={'schemaVersion':1,'scope':'Static source inventory only; no S3 integration/acceptance, S2 remains gated. Secret walls affect Tilemap alpha, not collision removal.','counts':counts,'sources':[{'path':p,'sha256':h} for p,h in sorted(HASHES.items())],'items':items,'animations':[a for g,a in animations.items() if g not in prior_animation_guids],'triggerRules':{'mushroom':'OnTriggerEnter2D accepts Player/Machine. No isOn guard; upward assigns Y only, side assigns world X/Y. Player branch refreshes existing wind and wall-jump eligibility. Down animation event clears isOn; AudioMush plays sound/impulse.','wall':'Player OnTriggerEnter2D starts FadeOut coroutine. Tilemap alpha subtracts Time.deltaTime/fadeTime each frame then clamps to zero. No collider disable/removal, exit fade-in or direct death reset. No repeated-entry coroutine guard.','migration':'T03 launch and project accepted-only refresh; visual-only secret wall logic with owned/idempotent fade. No gameplay-region classification inferred.'}}
(ROOT/'Migration/Mountain/mushroom-secret-wall-catalog.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
lines=['# 方向蘑菇与隐藏墙静态来源审计','','隐藏墙的精确 Tilemap/Composite 触发多边形未重建；空 Tilemap 脚本对象仍保留来源记录，不计作有效隐藏墙内容。','','| 来源 ID | 世界 XY | 类型/方向 | 激活 | 配置摘要 |','| --- | --- | --- | --- | --- |']
for r in items:
    summary=json.dumps(r['derivedOutputs'],ensure_ascii=False) if r['kind']=='directional-mushroom' else f"fadeTime={r['configuration']['fadeTime']}; serializedTiles={r['serializedTileCount']}"
    lines.append(f"| {r['id']} | {xy(r['worldPosition'])} | {r.get('direction',r['kind'])} | {r['activeInHierarchy']} | {summary} |")
lines+=['','## 动画事件','','| 动画 | 事件 |','| --- | --- |']
for a in result['animations']:
    if a['path'].endswith('.anim'):lines.append(f"| {a['path']} | {'; '.join(str(e['time'])+' / '+e['functionName'] for e in a['events']) or '无'} |")
lines+=['',f"静态来源哈希 {len(HASHES)} 份一致。没有 Unity 编译/运行、T03 接线或 S3 验收。"]
(ROOT/'docs/implementation/evidence/mushroom-secret-wall-audit.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
print(json.dumps({'counts':counts,'directions':{d:sum(r.get('direction')==d for r in items) for d in ['up','left','right']},'nonemptyWalls':sum(r.get('serializedTileCount',0)>0 for r in items),'sources':len(HASHES)},ensure_ascii=False,indent=2))
