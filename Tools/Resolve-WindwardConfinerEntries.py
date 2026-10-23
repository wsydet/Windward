"""Read-only Confiner, serialized level entry and exit source inventory."""
import runpy
from pathlib import Path
api=runpy.run_path(str(Path(__file__).with_name('Resolve-WindwardCameraCheckpoints.py')))
globals().update({k:v for k,v in api.items() if not k.startswith('__')})
CONF='a2fba25a5cd15594e8f050a11e386c80'; EXIT='9b1f47d818005994a9e705ce507ee8f6'; PLAYER='a3977741b57b1a944a07be7667eec5f5'; REBIRTH='f2948a70fbc275a48aef103a3ccf634e'
confiner_records=[];entry_records=[];exit_records=[]
build=next(iter(yaml.load(read('ProjectSettings/EditorBuildSettings.asset').split('--- !u!1045 &1',1)[1],Loader=yaml.CSafeLoader).values()))
enabled=[s for s in build['m_Scenes'] if s['enabled']]
def object_info(obj):
    go=obj[0].ref(obj[2]['m_GameObject']);t=transform(go);pos,scale,active,proof=geometry(t)
    return go,t,{'source':obj[3],'configuration':obj[2],'worldPosition':dict(zip('xyz',pos)),'worldScale':dict(zip('xyz',scale)),'activeInHierarchy':active,'transformChain':proof,'name':go[2]['m_Name']}
for level,root in roots.items():
    for c in walk(root):
        for ident,b in c.blocks.items():
            if not b['stripped'] and b['type']==114 and 'm_BoundingShape2D:' in b['raw']:
                assert CONF in b['raw'],'Review alternate Confiner component'
            if b['stripped'] or b['type']!=114 or not any(g in b['raw'] for g in (CONF,EXIT,PLAYER)):continue
            obj=c.obj(ident);guid=obj[2]['m_Script']['guid'];go,t,info=object_info(obj)
            info.update(id=c.key+'/'+str(ident),levelId=level,scriptEnabled=bool(obj[2]['m_Enabled']))
            if guid==CONF:
                assert obj[2]['m_ConfineMode']==0,'Unsupported 3D Confiner'
                boundary=c.ref(obj[2]['m_BoundingShape2D']);assert boundary,'Missing Confiner boundary'
                bg,bt,bi=object_info(boundary);typ=boundary[0].blocks[boundary[1]]['type']
                assert typ==60,f'Unsupported boundary type {typ}'
                bp,bs,ba,proof=geometry(bt);bd=boundary[2];off=bd['m_Offset']
                paths=bd['m_Points']['m_Paths'];world_paths=[]
                for points in paths:
                    assert len(points)>=3,'Invalid polygon'
                    world_paths.append([{a:bp[n]+bs[n]*(p[a]+off[a]) for n,a in enumerate('xy')} for p in points])
                points=[p for path in world_paths for p in path]
                bi.update(type='PolygonCollider2D',worldPaths=world_paths,worldAabb={edge:{a:fn(p[a] for p in points) for a in 'xy'} for edge,fn in [('min',min),('max',max)]})
                info['boundary']=bi
                cameras=[o for o in components(go) if o[0].blocks[o[1]]['type']==114 and 'm_Lens' in o[2]]
                assert len(cameras)==1,'Expected camera on Confiner GameObject'
                info['camera']={'source':cameras[0][3],'configuration':cameras[0][2]}
                info['linkedCameraChecks']=[r['id'] for r in records if r['kind']=='camera' and r['camera']['source']['fileID']==str(cameras[0][1]) and r['camera']['transformChain'][-1]['context']==cameras[0][0].key]
                info['staticValidity']=bool(info['activeInHierarchy'] and info['scriptEnabled'] and bi['activeInHierarchy'] and bd['m_Enabled'])
                info['runtimeCameraCenterRange']=None
                confiner_records.append(info)
            elif guid==PLAYER:
                assert go[2]['m_TagString']=='Player','Unexpected player tag'
                rb=[o for o in components(go) if o[0].blocks[o[1]]['type']==114 and o[2].get('m_Script',{}).get('guid')==REBIRTH]
                assert len(rb)==1,'Expected RebirthControl on source player'
                info['serializedRebirthPosition']=rb[0][2]['rebirthPos'];info['rebirthSource']=rb[0][3]
                info['entryMeaning']='Serialized player starting pose; not a new-project checkpoint or runtime-spawn verification'
                colliders=[o for o in components(go) if o[0].blocks[o[1]]['type'] in (61,58,60,64,66,70)]
                assert colliders and all(o[0].blocks[o[1]]['type']==61 for o in colliders),'Review player shape'
                info['serializedPlayerColliders']=[box(o,t) for o in colliders]
                entry_records.append(info)
            else:
                boxes=[o for o in components(go) if o[0].blocks[o[1]]['type'] in (61,58,60,64,66,70)]
                assert boxes and all(o[0].blocks[o[1]]['type']==61 for o in boxes),'Unsupported exit collider'
                info['colliders']=[box(o,t) for o in boxes]
                index=next(i for i,s in enumerate(enabled) if s['path']==scenes[level]);destination=enabled[index+1]
                next_id=next((k for k,p in scenes.items() if p==destination['path']),'ending' if destination['path']=='Assets/Level/End.unity' else None)
                assert next_id,'Unmapped old build destination'
                info['sourceTransition']={'buildIndex':index,'nextBuildIndex':index+1,'destinationScene':destination['path'],'delaySeconds':1,'triggerTag':'Player','usesScaledWaitForSeconds':True,'duplicateGuardInSource':False}
                info['migrationRoute']={'fromLevelId':level,'nextLevelId':next_id,'status':'Explicit source-derived route data only; formal level entry/exit not connected'}
                exit_records.append(info)
for file in ['TpControl.cs','TpControl.cs.meta','PlayerControl.cs','PlayerControl.cs.meta','RebirthControl.cs.meta']:read('Assets/Script/'+file)
conf_source='Library/PackageCache/com.unity.cinemachine@2.8.9/Runtime/Behaviours/CinemachineConfiner.cs'
read(conf_source);read(conf_source+'.meta')
assert len(entry_records)==3 and len(exit_records)==3,'Expected one serialized player and exit per level'
for level in scenes:
    assert sum(r['levelId']==level for r in entry_records)==1
    assert sum(r['levelId']==level for r in exit_records)==1
    entry=next(r for r in entry_records if r['levelId']==level)
    entry['containingSourceCheckpoints']=[r['id'] for r in records if r['levelId']==level and r['kind']=='checkpoint' and any(contains(b['worldAabb'],entry['worldPosition']) for b in r['colliders'])]
    entry['overlappingInitialPlayerBoxes']=[r['id'] for r in records if r['levelId']==level and r['kind']=='checkpoint' and any(overlap(b['worldAabb'],p['worldAabb']) for b in r['colliders'] for p in entry['serializedPlayerColliders'])]
for p,h in HASHES.items():assert hashlib.sha256((SOURCE/p).read_bytes()).hexdigest()==h,'Source drift '+p
result={'schemaVersion':1,'scope':'Serialized Confiner polygons, player initial poses and exits. Camera boundary is not a safe region. No Unity runtime or S2 acceptance.','sources':[{'path':p,'sha256':h} for p,h in sorted(HASHES.items())],'buildScenes':build['m_Scenes'],'confiners':confiner_records,'entries':entry_records,'exits':exit_records}
result['cameraCheckpointEvidence']={'path':'Migration/Mountain/camera-checkpoint-regions.json','sha256':hashlib.sha256((ROOT/'Migration/Mountain/camera-checkpoint-regions.json').read_bytes()).hexdigest()}
(ROOT/'Migration/Mountain/confiner-entry-exit.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
lines=['# Confiner、出生位置和出口静态审计','','Confiner 表中 min/max 仅为多边形包围盒，不是相机中心可移动范围，更不是安全区。精确顶点、覆盖值和父链见 JSON。','','| 来源 | 层级激活 | 边界 min | 边界 max | 顶点数 | 屏幕边缘约束 | 阻尼 |','| --- | --- | --- | --- | --- | --- | --- |']
for r in confiner_records:
    b=r['boundary'];lines.append(f"| {r['id']} | {r['activeInHierarchy']} | {xy(b['worldAabb']['min'])} | {xy(b['worldAabb']['max'])} | {sum(map(len,b['worldPaths']))} | {r['configuration']['m_ConfineScreenEdges']} | {r['configuration']['m_Damping']} |")
lines+=['','| 关卡 | 序列化出生 XY | 初始 rebirthPos | 包含出生中心的检查点 |','| --- | --- | --- | --- |']
for r in entry_records:lines.append(f"| {r['levelId']} | {xy(r['worldPosition'])} | {xy(r['serializedRebirthPosition'])} | {'<br>'.join(r['containingSourceCheckpoints']) or '无'} |")
lines+=['','| 关卡 | 出口世界 XY | 触发 min | 触发 max | 来源下一关 |','| --- | --- | --- | --- | --- |']
for r in exit_records:
    for b in r['colliders']:lines.append(f"| {r['levelId']} | {xy(r['worldPosition'])} | {xy(b['worldAabb']['min'])} | {xy(b['worldAabb']['max'])} | {r['migrationRoute']['nextLevelId']} |")
lines+=['',f"实际静态核对：{len(confiner_records)} 个 Confiner、3 个玩家起始位置、3 个出口，{len(HASHES)} 份来源哈希一致。",'旧出口延迟 1 秒后按 buildIndex+1 转场；新项目须显式关卡路由，并接入一次性事务与保存，未迁移旧脚本。','未验证实际首帧出生、相机约束求解、出口重复触发/保存/加载或构建；S2 门槛不变。']
(ROOT/'docs/implementation/evidence/confiner-entry-exit-audit.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
print(json.dumps({'confiners':len(confiner_records),'entries':[(r['levelId'],r['worldPosition']) for r in entry_records],'exits':[(r['levelId'],r['worldPosition']) for r in exit_records],'sourceHashes':len(HASHES)},ensure_ascii=False,indent=2))
