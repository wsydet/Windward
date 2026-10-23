"""Static source machine inventory; never imports old gameplay into Unity."""
import runpy
from pathlib import Path
api=runpy.run_path(str(Path(__file__).with_name('Resolve-WindwardCameraCheckpoints.py')))
globals().update({k:v for k,v in api.items() if not k.startswith('__')})
KINDS={'CloudControl':'cloud','MoveMachineControl':'wind-machine','DandelionControl':'dandelion','BrokenStone':'collapsing-platform','DandelionCollsion':'dandelion-sensor','BrokenAnim':'collapse-occupancy','MovePlatformTemp':'platform-velocity-proxy'}
GUID_KIND={};SCRIPT_PATHS={}
for name,kind in KINDS.items():
    path='Assets/Script/Machine/'+name+'.cs';read(path)
    guid=re.search(r'^guid: (\w+)',read(path+'.meta'),re.M)[1]
    GUID_KIND[guid]=kind;SCRIPT_PATHS[kind]=path
ASSETS={}
for ext in ('*.controller.meta','*.anim.meta'):
    for meta in (SOURCE/'Assets').rglob(ext):
        match=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig'),re.M)
        if match:ASSETS[match[1]]=meta.relative_to(SOURCE).as_posix()[:-5]
animations={}
def animation(guid):
    if guid in animations:return
    path=ASSETS[guid];read(path+'.meta');blocks=document(path)
    entry={'path':path,'guid':guid,'clips':[],'events':[]}
    animations[guid]=entry
    if path.endswith('.anim'):
        obj=next(b for b in blocks.values() if b['type']==74);data=parsed(obj)
        entry.update(events=data.get('m_Events',[]),stopTime=data.get('m_AnimationClipSettings',{}).get('m_StopTime'),loopTime=data.get('m_AnimationClipSettings',{}).get('m_LoopTime'),sourceLine=obj['line'])
    else:
        for b in blocks.values():
            for match in re.finditer(r'guid: ([a-f0-9]{32})',b['raw']):
                child=match[1]
                if child in ASSETS and ASSETS[child].endswith('.anim') and child not in entry['clips']:
                    entry['clips'].append(child);animation(child)
PARAMETERS={'cloud':['speedX','acc','tempSpeedY','maxFrame','isCanDown'],'wind-machine':['normalAccX','normalAccY','windAccY','windSpeedY','normalSpeedY','weakDiffSpeedX','strongDiffSpeedX','tempLeaveFrame','tempFrame'],'dandelion':['speedX','speedY','mashJumpFrame'],'collapsing-platform':['maxFrames','reFrames','isCanRe']}
primary=[];support=[]
for level,root in roots.items():
    for c in walk(root):
        for ident,b in c.blocks.items():
            if b['stripped'] or b['type']!=114 or not any(g in b['raw'] for g in GUID_KIND):continue
            obj=c.obj(ident);kind=GUID_KIND[obj[2]['m_Script']['guid']];go=c.ref(obj[2]['m_GameObject']);t=transform(go)
            pos,scale,active,proof=geometry(t);comps=components(go)
            raw=parsed(b);config=obj[2]
            item={'id':c.key+'/'+kind+'-'+str(ident),'levelId':level,'kind':kind,'name':go[2]['m_Name'],'scriptSource':SCRIPT_PATHS[kind],'source':obj[3],'baseConfiguration':raw,'configuration':config,'worldPosition':dict(zip('xyz',pos)),'worldScale':dict(zip('xyz',scale)),'activeInHierarchy':active,'scriptEnabled':bool(config['m_Enabled']),'transformChain':proof,'parameters':{p:config[p] for p in PARAMETERS.get(kind,[])},'colliders':[],'animators':[]}
            for comp in comps:
                typ=comp[0].blocks[comp[1]]['type']
                if typ==61:
                    shape=box(comp,t);shape['type']='BoxCollider2D';item['colliders'].append(shape)
                elif typ==58:
                    assert abs(abs(scale[0])-abs(scale[1]))<1e-7,'Review nonuniform circle scale'
                    cd=comp[2];radius=abs(scale[0])*cd['m_Radius'];center={a:pos[n]+scale[n]*cd['m_Offset'][a] for n,a in enumerate('xy')}
                    item['colliders'].append({'type':'CircleCollider2D','source':comp[3],'configuration':cd,'worldCenter':center,'worldRadius':radius,'worldAabb':{'min':{a:center[a]-radius for a in 'xy'},'max':{a:center[a]+radius for a in 'xy'}},'enabled':bool(cd['m_Enabled']),'isTrigger':bool(cd['m_IsTrigger']),'activeInHierarchy':active})
                elif typ in (60,64,66,70):raise ValueError('Review unsupported machine collider '+item['id'])
                elif typ==50:item['rigidbody']={'source':comp[3],'configuration':comp[2]}
                elif typ==95:
                    ref=comp[2]['m_Controller'];item['animators'].append({'source':comp[3],'configuration':comp[2]})
                    if ref.get('guid'):animation(ref['guid'])
            if kind in PARAMETERS:
                item['resetRuleId']=kind
                (primary).append(item)
            else:
                field={'dandelion-sensor':'dc','collapse-occupancy':'bs','platform-velocity-proxy':'rb'}[kind]
                target=c.ref(config[field]);assert target,'Missing linked machine component'
                item['linkedComponent']={'context':target[0].key,'fileID':str(target[1]),'source':target[3]}
                support.append(item)
read('Assets/Script/WindArea.cs');read('Assets/Script/PlayerControl.cs');read('Assets/Script/PlayerControl.cs.meta');read('ProjectSettings/TimeManager.asset')
linked_primary={(r['id'].rsplit('/',1)[0],r['source']['fileID']):r for r in primary}
for r in primary:
    r['supportComponentIds']=[]
    r['migrationResetPolicy']={'death':'return-to-initial-via-owned-reset' if r['kind'] in ('cloud','wind-machine') else 'own-recovery-policy-not-blanket-checkpoint-rollback','sceneReload':'recreate-initial-state','newRun':'recreate-initial-state','saveTransientState':False,'status':'Specification-derived intent only; T04/S4 integration unverified'}
    if r['kind'] in ('cloud','wind-machine'):r['initialResetWorldPosition']=r['worldPosition']
    if r['kind']=='dandelion':
        p=r['parameters'];r['derivedLaunchOutputs']={'playerRight':{'x':p['speedX'],'y':p['speedY'],'frameParameter':p['mashJumpFrame']},'playerLeft':{'x':-p['speedX'],'y':p['speedY'],'frameParameter':p['mashJumpFrame']},'playerCenter':{'x':None,'xMeaning':'not assigned by branch','y':1.5*p['speedY'],'frameParameter':p['mashJumpFrame']+5},'machineRight':{'x':0.5*p['speedX'],'y':0.8*p['speedY'],'frameParameter':p['mashJumpFrame']},'machineLeft':{'x':-0.7*p['speedX'],'y':0.5*p['speedY'],'frameParameter':p['mashJumpFrame']}}
for r in support:
    link=r['linkedComponent'];target=linked_primary.get((link['context'],link['fileID']))
    assert target is not None,'Unmatched auxiliary owner '+r['id']
    r['ownerMechanismId']=target['id'];target['supportComponentIds'].append(r['id'])
# Preserve source comparisons and frame semantics; no automatic conversion to gameplay durations.
reset_rules={
'cloud':{'death':'Update: rc.isDying && !rc.isRebirth && isStart starts a 0.5 second coroutine; source may schedule repeatedly. Then rFrame=0, isStart=false, collider=false, isCanMove=false.','cycle':'FixedUpdate increments rFrame while started; >=maxFrame disables collision/motion. Animation RebirthPosChange restores Start-captured world position; EndRebirth enables collider/motion.','migration':'T02 movement support + project wind/animation lifecycle; T04 reset integration deferred; use idempotent death/reset and event timeout fallback.'},
'wind-machine':{'death':'If rc.isDying && isFree && !isBack && !rc.isRebirth: sitTimes=2, isLeave=true, isStart=true.','cycle':'isLeave && sitTimes>=2 sets isBack; zero velocity, isFree=false, all own BoxCollider2D disabled. Animation Back restores Start-captured world position; ReBirth restores isFree, clears isBack/sitTimes, enables collision.','migration':'T02 support and T03 launch; project source registration and lifecycle. T04 reset integration deferred.'},
'dandelion':{'death':'No direct player-death reset hook in these two source scripts.','cycle':'Wind sensor sets direction and isInWind; while in wind disables launch box. Wind exit clears a bool; no wind and no player/machine occupancy reenables box. Animation Down clears launch-direction state.','migration':'Preserve receiver-specific asymmetric outputs; use T03 with accepted-only cleanup; track wind/occupancy by source rather than booleans. Own recovery rules, not blanket checkpoint rollback.'},
'collapsing-platform':{'death':'No direct player-death reset hook in BrokenStone/BrokenAnim.','cycle':'Standing player marked on ground sets isTouch. FixedUpdate increments rFrame; >=maxFrames hides/disables. Leaving while touched also collapses immediately. Hidden rReFrame increments; >=reFrames && isCanRe restores. Child occupancy blocks restore while Player/Machine overlaps.','migration':'T07 state machine for countdown/early departure/occupied recovery; project appearance/configuration. Own recovery; do not assume all states roll back on player death.'}}
launch_rules={'player':{'right':'dx >= 0.6: (+speedX,speedY), mashJumpFrame','center':'-0.6 <= dx < 0.6: vertical 1.5*speedY, isUP=true, mashJumpFrame+5; does not assign a new X speed','left':'dx < -0.6: (-speedX,speedY), mashJumpFrame'},'machine':{'right':'dx >= 0: (+0.5*speedX,0.8*speedY), mashJumpFrame','left':'dx < 0: (-0.7*speedX,0.5*speedY), mashJumpFrame'},'frameBoundary':'Consumers use <= duration counter, not <; preserve raw counters and verify conversion before S3. 60 Hz interpretation per specification.'}
for path,h in HASHES.items():assert hashlib.sha256((SOURCE/path).read_bytes()).hexdigest()==h,'Source drift '+path
counts={level:{kind:sum(r['levelId']==level and r['kind']==kind for r in primary) for kind in PARAMETERS} for level in scenes}
result={'schemaVersion':1,'scope':'Static source mechanism inventory only. S2/T01 pending; S3 not integrated or accepted. No persistence of transient counters implied.','counts':counts,'sources':[{'path':p,'sha256':h} for p,h in sorted(HASHES.items())],'mechanisms':primary,'supportComponents':support,'animations':list(animations.values()),'sourceResetRules':reset_rules,'dandelionLaunchRules':launch_rules,'sourceTiming':{'serializedFixedTimestep':0.016666668,'interpretationHz':60,'nominalCloudSeconds':4,'nominalCollapseSeconds':40/60,'nominalRecoverySeconds':2,'warning':'Counter comparison/order and animation transitions still need runtime validation; not a promise of exact end-to-end durations'},'stageDependencies':{'cloud':['S2','T02'],'wind-machine':['S2','T02','T03'],'dandelion':['S2','T03'],'collapsing-platform':['S2','T07'],'combinedDeathReset':['S4','T04']}}
(ROOT/'Migration/Mountain/mechanism-source-catalog.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
lines=['# 风驱机关、蒲公英及塌陷平台静态审计','','只记录来源序列化初始状态；不表示可玩、运行复位或 S3 验收。精确父链、原值、场景覆盖和辅助组件见 JSON。','','| 来源 ID | 关卡 | 类型 | 世界 XY | 激活 | 参数 |','| --- | --- | --- | --- | --- | --- |']
for r in primary:lines.append(f"| {r['id']} | {r['levelId']} | {r['kind']} | {xy(r['worldPosition'])} | {r['activeInHierarchy']} | {json.dumps(r['parameters'],ensure_ascii=False)} |")
lines+=['','## 动画事件来源','','| 动画 | 时长 | 循环 | 事件 time / function |','| --- | --- | --- | --- |']
for a in animations.values():
    if a['path'].endswith('.anim'):lines.append(f"| {a['path']} | {a['stopTime']} | {a['loopTime']} | {'; '.join(str(e['time'])+' / '+e['functionName'] for e in a['events']) or '无'} |")
lines+=['',f"实际解析 {len(primary)} 个主机关、{len(support)} 个辅助组件、{len(animations)} 份控制器/动画，{len(HASHES)} 份来源哈希一致。",'未接入 S3；没有 Unity 编译、运行、死亡复位或构建验证。']
(ROOT/'docs/implementation/evidence/mechanism-source-audit.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
print(json.dumps({'counts':counts,'primary':len(primary),'support':len(support),'animations':len(animations),'sources':len(HASHES)},ensure_ascii=False,indent=2))
