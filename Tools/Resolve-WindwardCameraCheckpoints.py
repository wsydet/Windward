"""Read-only Mountain serialized camera/checkpoint audit; outputs only in Windward."""
import copy, hashlib, json, math, re
from pathlib import Path
import yaml
ROOT=Path(__file__).resolve().parents[1]
SOURCE=Path('C:/Users/wuyu/My/Mountain')
CAM='ac8465c4f7372c94191cb9425e00fedd'
BIRTH='931a2fe83d98d124793bc8fe590654b5'
HEAD=re.compile(r'^--- !u!(\d+) &(-?\d+)( stripped)?\r?$',re.M)
DOCS={}; HASHES={}; GUIDS={}
def read(path):
    raw=(SOURCE/path).read_bytes(); HASHES.setdefault(path,hashlib.sha256(raw).hexdigest())
    assert HASHES[path]==hashlib.sha256(raw).hexdigest(),path
    return raw.decode('utf-8-sig', errors='replace')
def document(path):
    if path in DOCS:return DOCS[path]
    text=read(path); heads=list(HEAD.finditer(text)); blocks={}; line=1; last=0
    for i,h in enumerate(heads):
        line+=text.count('\n',last,h.start());last=h.start()
        blocks[int(h[2])]={'type':int(h[1]),'stripped':bool(h[3]),'line':line,'raw':text[h.end():heads[i+1].start() if i+1<len(heads) else len(text)]}
    DOCS[path]=blocks;return blocks
def parsed(block):
    if 'data' not in block:block['data']=next(iter(yaml.load(block['raw'], Loader=yaml.CSafeLoader).values()))
    return block['data']
for meta in (SOURCE/'Assets').rglob('*.prefab.meta'):
    txt=meta.read_text(encoding='utf-8-sig'); match=re.search(r'^guid: (\w+)',txt,re.M)
    if match:GUIDS[match[1]]=meta.relative_to(SOURCE).as_posix()[:-5]
def source(guid):
    path=GUIDS[guid];read(path+'.meta');return path
class Context:
    def __init__(self,path,key,parent=None,inst=None):
        self.path=path;self.key=key;self.parent=parent;self.inst=inst;self.blocks=document(path);self.children={};self.cache={}
        self.guid=None if parent is None else inst['m_SourcePrefab']['guid']
        self.mods=[] if parent is None else inst['m_Modification']['m_Modifications']
    def child(self,ident):
        if ident not in self.children:
            inst=parsed(self.blocks[ident]);self.children[ident]=Context(source(inst['m_SourcePrefab']['guid']),self.key+'/'+str(ident),self,inst)
        return self.children[ident]
    def obj(self,ident):
        ident=int(ident)
        if ident in self.cache:return self.cache[ident]
        block=self.blocks[ident];data=copy.deepcopy(parsed(block))
        if block['stripped']:
            child=self.child(data['m_PrefabInstance']['fileID'])
            return child.obj(data['m_CorrespondingSourceObject']['fileID'])
        applied=[];c=self;addresses={(self.guid,ident)}
        while c.parent:
            modification=c.inst['m_Modification']
            for removed in modification.get('m_RemovedComponents',[]) + modification.get('m_RemovedGameObjects',[]):
                if (removed.get('guid'),removed.get('fileID')) in addresses:raise ValueError('Consulted object removed by override')
            for mod in c.mods:
                target=mod['target']
                if (target.get('guid'),target['fileID']) not in addresses:continue
                prop=mod['propertyPath'];parts=prop.split('.')
                if 'Array' in parts:
                    # Only consulted objects are required to have supported property paths.
                    raise ValueError(f'Unsupported array override {self.key} {ident} {prop}')
                value=mod['objectReference'] if mod.get('objectReference',{}).get('fileID',0) else mod.get('value')
                if isinstance(value,str):
                    if re.fullmatch(r'-?\d+',value):value=int(value)
                    elif re.fullmatch(r'-?(?:\d+\.?\d*|\.\d+)(?:[eE][+-]?\d+)?',value):value=float(value)
                node=data
                for part in parts[:-1]:node=node.setdefault(part,{})
                if isinstance(node.get(parts[-1]),dict) and 'fileID' in node[parts[-1]]:
                    value=mod['objectReference']
                node[parts[-1]]=value
                applied.append({'context':c.parent.key,'sourceFile':c.parent.path,'instanceLine':c.parent.blocks[int(c.key.rsplit('/',1)[1])]['line'],'property':prop,'value':value,'sourceTarget':target})
            # Outer overrides can target a stripped alias in the containing prefab.
            aliases=set()
            instance_id=int(c.key.rsplit('/',1)[1])
            for alias_id,alias_block in c.parent.blocks.items():
                if not alias_block['stripped']:continue
                alias=parsed(alias_block);ref=alias['m_CorrespondingSourceObject']
                if alias['m_PrefabInstance']['fileID']==instance_id and (ref.get('guid'),ref['fileID']) in addresses:
                    aliases.add((c.parent.guid,alias_id))
            addresses=aliases
            c=c.parent
        result=(self,ident,data,{'file':self.path,'line':block['line'],'fileID':str(ident),'overrides':applied})
        self.cache[ident]=result;return result
    def ref(self,ref):
        if not ref or not ref.get('fileID'):return None
        if ref.get('guid') and ref['guid']!=self.guid:raise ValueError(f'External ref {ref}')
        return self.obj(ref['fileID'])
def components(obj):
    c,_,d,_=obj
    return [c.ref(v['component']) for v in d['m_Component']]
def transform(go):return next(o for o in components(go) if o[0].blocks[o[1]]['type'] in (4,224))
def parent(t):
    c,_,d,_=t
    if d['m_Father']['fileID']:return c.ref(d['m_Father'])
    if c.parent:return c.parent.ref(c.inst['m_Modification']['m_TransformParent'])
    return None
def chain(t):
    result=[];seen=set()
    while t:
        token=(t[0].key,t[1]);assert token not in seen,'Transform cycle';seen.add(token)
        result.append(t);t=parent(t)
    return result[::-1]
def geometry(t):
    pos=[0.,0.,0.];scale=[1.,1.,1.];proof=[];active=True
    for obj in chain(t):
        c,i,d,e=obj;q=d['m_LocalRotation']
        assert all(abs(q[a])<1e-7 for a in 'xyz') and abs(abs(q['w'])-1)<1e-7,f'Rotated chain {c.key}/{i}: {q}'
        p=d['m_LocalPosition'];s=d['m_LocalScale']
        for n,a in enumerate('xyz'):pos[n]+=scale[n]*p[a];scale[n]*=s[a]
        go=c.ref(d['m_GameObject']);active=active and bool(go[2]['m_IsActive'])
        proof.append({'context':c.key,'transform':e,'name':go[2]['m_Name'],'gameObject':go[3],'activeSelf':go[2]['m_IsActive'],'position':p,'rotation':q,'scale':s})
    return pos,scale,active,proof
def box(obj,t):
    d=obj[2];pos,scale,active,proof=geometry(t)
    assert not d.get('m_AutoTiling') and not d.get('m_UsedByComposite') and not d.get('m_EdgeRadius'),'Unsupported box mode'
    off=d['m_Offset'];size=d['m_Size'];center=[pos[n]+scale[n]*off[a] for n,a in enumerate('xy')];half=[abs(scale[n])*size[a]/2 for n,a in enumerate('xy')]
    return {'source':obj[3],'configuration':d,'worldCenter':dict(zip('xy',center)),'worldAabb':{'min':dict(zip('xy',[center[n]-half[n] for n in range(2)])),'max':dict(zip('xy',[center[n]+half[n] for n in range(2)]))},'activeInHierarchy':active,'enabled':bool(d['m_Enabled']),'isTrigger':bool(d['m_IsTrigger'])}
def walk(context):
    yield context
    for ident,b in context.blocks.items():
        if b['type']==1001:yield from walk(context.child(ident))
def camera_for(script,t):
    if script[2]['isOther']:return script[0].ref(script[2]['vCamera'])
    for node in reversed(chain(t)):
        go=node[0].ref(node[2]['m_GameObject'])
        for comp in components(go):
            if comp[0].blocks[comp[1]]['type']==114 and 'm_Priority' in comp[2] and 'm_Lens' in comp[2]:return comp
    raise ValueError('CameraCheck has no ancestor virtual camera')
scenes={'prologue':'Assets/Level/Level-Prologue.unity','forest':'Assets/Level/Level-Forest/Level-Forest.unity','summit':'Assets/Level/Level-Top.unity'}
records=[];counts={};roots={};tagged_births=set();recorded_births=set()
for level,path in scenes.items():
    roots[level]=Context(path,level)
    contexts=list(walk(roots[level]));counts[level]={'contexts':len(contexts),'cameraChecks':0,'checkpoints':0}
    for c in contexts:
        for ident,b in c.blocks.items():
            if b['stripped']:continue
            if b['type']==1 and 'm_TagString: BirthArea' in b['raw']:
                go=c.obj(ident)
                if go[2]['m_TagString']=='BirthArea':tagged_births.add((c.key,ident))
            if b['type']!=114 or not (CAM in b['raw'] or BIRTH in b['raw']):continue
            script=c.obj(ident);kind='camera' if script[2]['m_Script']['guid']==CAM else 'checkpoint'
            go=c.ref(script[2]['m_GameObject']);t=transform(go);pos,scale,active,proof=geometry(t)
            colliders=[o for o in components(go) if o[0].blocks[o[1]]['type'] in (61,58,60,64,66,70)]
            assert colliders and all(o[0].blocks[o[1]]['type']==61 for o in colliders),'Non-box or absent trigger'
            record={'id':c.key+'/'+kind+'-'+str(ident),'levelId':level,'kind':kind,'name':go[2]['m_Name'],'source':script[3],'configuration':script[2],'worldPosition':dict(zip('xyz',pos)),'worldScale':dict(zip('xyz',scale)),'activeInHierarchy':active,'scriptEnabled':bool(script[2]['m_Enabled']),'transformChain':proof,'colliders':[box(o,t) for o in colliders]}
            if kind=='camera':
                camera=camera_for(script,t);cameraGo=camera[0].ref(camera[2]['m_GameObject']);cp,cs,ca,cc=geometry(transform(cameraGo))
                record['camera']={'source':camera[3],'configuration':camera[2],'worldPosition':dict(zip('xyz',cp)),'activeInHierarchy':ca,'transformChain':cc,'binding':'explicit vCamera' if script[2]['isOther'] else 'nearest parent virtual camera'}
            else:
                record['checkpointPosition']=dict(zip('xy',pos));record['tag']=go[2]['m_TagString']
                assert record['tag']=='BirthArea','Checkpoint tag mismatch'
                recorded_births.add((go[0].key,go[1]))
            records.append(record);counts[level]['cameraChecks' if kind=='camera' else 'checkpoints']+=1
assert tagged_births==recorded_births,'BirthArea-tagged objects missing from checkpoint scan'
for file in ['CameraCheck.cs','CameraCheck.cs.meta','RebirthArea.cs','RebirthArea.cs.meta','RebirthControl.cs','LevelManager.cs']:read('Assets/Script/'+file)
pickups=json.loads((ROOT/'Migration/Mountain/pickup-trigger-regions.json').read_text(encoding='utf-8-sig'))
for entry in pickups['sources']:assert hashlib.sha256((SOURCE/entry['path']).read_bytes()).hexdigest()==entry['sha256'],'Stale pickup evidence'
def contains(bounds,p):return all(bounds['min'][a]<=p[a]<=bounds['max'][a] for a in 'xy')
def overlap(a,b):return all(a['min'][k]<=b['max'][k] and b['min'][k]<=a['max'][k] for k in 'xy')
relations=[]
for pickup in pickups['pickups']:
    raw_index=json.loads((ROOT/'Migration/Mountain/pickup-source-index.json').read_text(encoding='utf-8-sig'))
    source_pickup=next(p for p in raw_index['pickups'] if p['pickupId']==pickup['pickupId'])
    pc=roots[pickup['levelId']].child(int(source_pickup['sourcePrefabInstance']))
    pp,ps,pa,proof=geometry(pc.obj(2671575898444952199))
    assert all(abs(pp[n]-pickup['rootPosition'][a])<1e-7 for n,a in enumerate('xyz')),'Independent pickup transform mismatch'
    hits=[]
    for r in records:
        if r['levelId']!=pickup['levelId']:continue
        for j,b in enumerate(r['colliders']):
            bounds=b['worldAabb'];pbox=pickup['trigger']['worldAabb']
            center=contains(bounds,pickup['trigger']['worldCenter']);intersects=overlap(bounds,pbox)
            if center or intersects:hits.append({'regionId':r['id'],'kind':r['kind'],'colliderIndex':j,'containsPickupCenter':center,'containsEntirePickupBox':contains(bounds,pbox['min']) and contains(bounds,pbox['max']),'overlapsPickupBox':intersects,'activeTrigger':r['activeInHierarchy'] and b['enabled'] and b['isTrigger'],'scriptEnabled':r['scriptEnabled']})
    relations.append({'pickupId':pickup['pickupId'],'levelId':pickup['levelId'],'relations':hits,'gameplayRegionId':None,'safeChallengeClassification':None})
for path,hashval in HASHES.items():assert hashlib.sha256((SOURCE/path).read_bytes()).hexdigest()==hashval,'Source changed '+path
out={'schemaVersion':1,'scope':'Static serialized camera/checkpoint boxes; axis aligned chains only. No safe/challenge classification or runtime acceptance. XY physics relation ignores Z. Boundary touch counts as overlap.','counts':counts,'sources':[{'path':p,'sha256':h} for p,h in sorted(HASHES.items())],'regions':records,'pickupRelations':relations}
out['pickupEvidence']={'path':'Migration/Mountain/pickup-trigger-regions.json','sha256':hashlib.sha256((ROOT/'Migration/Mountain/pickup-trigger-regions.json').read_bytes()).hexdigest()}
out['staticChecks']={'birthAreaCoverage':len(tagged_births),'independentPickupTransformMatches':len(relations),'safeChallengeClassificationsAssigned':0}
(ROOT/'Migration/Mountain/camera-checkpoint-regions.json').write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
def xy(p):return ', '.join(f'{p[a]:.6f}'.rstrip('0').rstrip('.') for a in 'xy')
table=['# CameraCheck 与检查点静态范围审计','','表格显示至小数点后 6 位，JSON 保留原计算精度。范围为 XY；包含边界接触。启用表示层级激活且碰撞组件开启，不证明实际运行触发。相机范围不代表安全区。','','| 来源 ID | 类型 | 层级激活 | 世界位置 XY | 触发 min | 触发 max | 配置 |','| --- | --- | --- | --- | --- | --- | --- |']
for r in records:
    config=f"follow={r['configuration']['isFollow']}, other={r['configuration']['isOther']}" if r['kind']=='camera' else 'BirthArea; 落点取 Transform'
    for b in r['colliders']:table.append(f"| {r['id']} | {r['kind']} | {r['activeInHierarchy']} | {xy(r['worldPosition'])} | {xy(b['worldAabb']['min'])} | {xy(b['worldAabb']['max'])} | {config} |")
table+=['','## 11 点空间关系','','| 拾取点 | 包含中心的启用相机 | 重叠的启用检查点 | 仅静态重叠的禁用对象 |','| --- | --- | --- | --- |']
for p in relations:
    groups=[]
    for predicate in [lambda h:h['kind']=='camera' and h['activeTrigger'] and h['containsPickupCenter'],lambda h:h['kind']=='checkpoint' and h['activeTrigger'],lambda h:not h['activeTrigger']]:
        groups.append('<br>'.join(h['regionId'] for h in p['relations'] if predicate(h)) or '无')
    table.append('| '+p['pickupId']+' | '+' | '.join(groups)+' |')
table+=['',f"静态核对：{len(records)} 个区域记录，{len(tagged_births)} 个 BirthArea 标签对象覆盖，11 个拾取根坐标独立解析一致，{len(HASHES)} 份来源 SHA256 前后一致。",'未验证 Unity 编译/运行、实际相机优先级竞争、检查点触发顺序、可达性或存档；S2 未通过。']
(ROOT/'docs/implementation/evidence/camera-checkpoint-spatial-audit.md').write_text('\n'.join(table)+'\n',encoding='utf-8')
print(json.dumps({'counts':counts,'regions':len(records),'sources':len(HASHES),'checks':out['staticChecks']},ensure_ascii=False,indent=2))
