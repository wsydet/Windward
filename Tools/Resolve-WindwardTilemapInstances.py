"""Read-only native Tilemap instance reconstruction. Outputs only Migration/docs.
Expands serialized prefab arrays, never generates Unity collision polygons.
"""
import copy, hashlib, json, math, re
from collections import Counter, defaultdict
from pathlib import Path
import yaml

ROOT=Path(__file__).resolve().parents[1]; SOURCE=Path('C:/Users/wuyu/My/Mountain')
OUT=ROOT/'Migration/Mountain'; DEST=OUT/'TilemapInstances'
HEAD=re.compile(r'^--- !u!(\d+) &(-?\d+)( stripped)?\r?$',re.M)
SCENES={'prologue':'Assets/Level/Level-Prologue.unity','forest':'Assets/Level/Level-Forest/Level-Forest.unity','summit':'Assets/Level/Level-Top.unity'}
TILEMAP=1839735485; RENDERER=483693784; GRID=156049354; TILECOL=19719996
HASHES={}; DOCS={}; GUIDS={}; ZERO_COUNTS=Counter(); TRUNCATED_OVERRIDES=[]; GENERATED_CACHE_OVERRIDES=[]; NONFINITE_OVERRIDES=[]
CONTEXTS={}; EMBEDDED={}
def sha(b):return hashlib.sha256(b).hexdigest()
def read(path):
    b=(SOURCE/path).read_bytes();h=sha(b)
    assert path not in HASHES or HASHES[path]==h,'Source drift '+path
    HASHES[path]=h;return b
def document(path):
    if path in DOCS:return DOCS[path]
    text=read(path).decode('utf-8-sig');heads=list(HEAD.finditer(text));out={};line=1;last=0
    for n,h in enumerate(heads):
        line+=text.count('\n',last,h.start());last=h.start()
        out[int(h[2])]={'type':int(h[1]),'stripped':bool(h[3]),'line':line,'raw':text[h.end():heads[n+1].start() if n+1<len(heads) else len(text)]}
    DOCS[path]=out;return out
def parsed(b):
    if 'data' not in b:b['data']=next(iter(yaml.load(b['raw'],Loader=yaml.CSafeLoader).values()))
    return b['data']
for meta in (SOURCE/'Assets').rglob('*.prefab.meta'):
    m=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig'),re.M)
    if m:GUIDS[m[1]]=meta.relative_to(SOURCE).as_posix()[:-5]

def zero_entry(field):
    # Unity native value-type serialized fields absent from a new slot are zero, not a clone of the last slot.
    # Only observed native Tilemap structures are supported. Unexpected arrays fail closed.
    ZERO_COUNTS[field]+=1
    if field=='m_Tiles':return {'first':dict.fromkeys('xyz',0),'second':{'serializedVersion':2,**dict.fromkeys(['m_TileIndex','m_TileSpriteIndex','m_TileMatrixIndex','m_TileColorIndex','m_TileObjectToInstantiateIndex','dummyAlignment','m_AllTileFlags'],0)}}
    if field in ('m_TileAssetArray','m_TileSpriteArray','m_TileObjectToInstantiateArray'):return {'m_RefCount':0,'m_Data':{'fileID':0}}
    if field=='m_TileMatrixArray':return {'m_RefCount':0,'m_Data':{f'e{i}{j}':0 for i in range(4) for j in range(4)}}
    if field=='m_TileColorArray':return {'m_RefCount':0,'m_Data':dict.fromkeys('rgba',0)}
    raise ValueError('Unsupported resized array '+field)
def apply(data,mod):
    prop=mod['propertyPath'];parts=prop.split('.');node=data
    if len(parts)>1 and parts[1]=='Array':
        field=parts[0];arr=data.get(field)
        if arr=={}:arr=[];data[field]=arr
        assert isinstance(arr,list),('Not array',prop,arr)
        if parts[2]=='size':
            size=int(mod['value']);assert size>=0
            del arr[size:]
            while len(arr)<size:arr.append(zero_entry(field))
            return
        match=re.fullmatch(r'data\[(\d+)\]',parts[2]);assert match,prop
        index=int(match[1]);assert index<len(arr),('Array index outside effective size',prop,len(arr))
        node=arr[index];parts=parts[3:]
    assert parts,prop
    for part in parts[:-1]:
        assert isinstance(node,dict) and part in node,('Unknown property segment',prop,part)
        node=node[part]
    key=parts[-1];assert key in node,('Unknown serialized field',prop)
    old=node[key]
    if isinstance(old,dict) and 'fileID' in old:value=copy.deepcopy(mod['objectReference'])
    elif isinstance(old,str):value='' if mod.get('value') is None else str(mod['value'])
    elif isinstance(old,(int,float)):
        token=str(mod['value'])
        if token.lower() in ('nan','infinity','-infinity','inf','-inf'):value=token
        else:value=int(token) if re.fullmatch(r'-?\d+',token) else float(token)
    else:raise ValueError(('Unsupported scalar override',prop,old))
    node[key]=value

class Context:
    def __init__(self,path,key,parent=None,instance=None):
        CONTEXTS[key]=self
        self.path=path;self.key=key;self.parent=parent;self.instance=instance;self.blocks=document(path);self.children={};self.cache={}
        self.guid=instance['m_SourcePrefab']['guid'] if instance else None
        self.modIndex=defaultdict(list);self.aliasIndex=defaultdict(list)
        if instance:
            for m in instance['m_Modification']['m_Modifications']:self.modIndex[(m['target'].get('guid'),m['target']['fileID'])].append(m)
        for ident,b in self.blocks.items():
            if b['stripped']:
                d=parsed(b);r=d['m_CorrespondingSourceObject']
                self.aliasIndex[(d['m_PrefabInstance']['fileID'],r.get('guid'),r['fileID'])].append(ident)
    def child(self,ident):
        if ident not in self.children:
            d=parsed(self.blocks[ident]);path=GUIDS[d['m_SourcePrefab']['guid']];read(path+'.meta')
            self.children[ident]=Context(path,self.key+'/'+str(ident),self,d)
        return self.children[ident]
    def obj(self,ident):
        ident=int(ident)
        if ident in self.cache:return self.cache[ident]
        block=self.blocks[ident];base=parsed(block)
        if block['stripped']:return self.child(base['m_PrefabInstance']['fileID']).obj(base['m_CorrespondingSourceObject']['fileID'])
        data=copy.deepcopy(base);proof=[];addresses={(self.guid,ident)};c=self
        while c.parent:
            md=c.instance['m_Modification']
            for r in md.get('m_RemovedComponents',[])+md.get('m_RemovedGameObjects',[]):
                if (r.get('guid'),r['fileID']) in addresses:
                    self.cache[ident]=None;return None
            mods=[m for address in addresses for m in c.modIndex.get(address,[])]
            # Each level's final array size is applied before its element diffs; preserve inherited prefix.
            resized={m['propertyPath'].split('.')[0] for m in mods if m['propertyPath'].endswith('.Array.size')}
            for m in sorted(mods,key=lambda m:0 if m['propertyPath'].endswith('.Array.size') else 1):
                if block['type']==66 and m['propertyPath'].split('.')[0] in ('m_CompositePaths','m_ColliderPaths'):
                    GENERATED_CACHE_OVERRIDES.append({'object':self.key+'/'+str(ident),'layer':c.parent.key,'modification':m})
                    continue
                a=re.match(r'^(\w+)\.Array\.data\[(\d+)\]',m['propertyPath'])
                if a and a[1] in resized and int(a[2])>=len(data[a[1]]):
                    TRUNCATED_OVERRIDES.append({'object':self.key+'/'+str(ident),'layer':c.parent.key,'property':m['propertyPath'],'effectiveSize':len(data[a[1]]),'modification':m})
                    continue
                if str(m.get('value')).lower() in ('nan','infinity','-infinity','inf','-inf'):
                    NONFINITE_OVERRIDES.append({'object':self.key+'/'+str(ident),'source':c.parent.path,'layer':c.parent.key,'property':m['propertyPath'],'literal':m['value']})
                try:apply(data,m)
                except Exception as error:raise ValueError((self.key,ident,c.parent.key,m['propertyPath'],str(error))) from error
            if mods:proof.append({'context':c.parent.key,'source':c.parent.path,'instanceFileID':c.key.rsplit('/',1)[1],'modifications':mods})
            alias=set();instance_id=int(c.key.rsplit('/',1)[1])
            for g,i in addresses:
                alias.update((c.parent.guid,a) for a in c.parent.aliasIndex.get((instance_id,g,i),[]))
            addresses=alias;c=c.parent
        if block['type']==66:
            data.pop('m_CompositePaths',None);data.pop('m_ColliderPaths',None)
        obj=(self,ident,data,{'source':self.path,'fileID':str(ident),'line':block['line'],'overrideLayers':proof})
        self.cache[ident]=obj;return obj
    def ref(self,r):
        if not r or not r.get('fileID'):return None
        assert not r.get('guid') or r['guid']==self.guid,('Cross-context reference',self.key,r)
        return self.obj(r['fileID'])
def walk(c):
    yield c
    for ident,b in c.blocks.items():
        if b['type']==1001:yield from walk(c.child(ident))
def comps(go):
    c,_,d,_=go
    return [o for x in d['m_Component'] if (o:=c.ref(x['component'])) is not None]
def transform(go):return next(o for o in comps(go) if o[0].blocks[o[1]]['type'] in (4,224))
def parent(t):
    c,_,d,_=t
    return c.ref(d['m_Father']) if d['m_Father']['fileID'] else c.parent.ref(c.instance['m_Modification']['m_TransformParent']) if c.parent else None
def chain(t):
    result=[];seen=set()
    while t:
        token=(t[0].key,t[1]);assert token not in seen,'Transform cycle';seen.add(token);result.append(t);t=parent(t)
    return result[::-1]
def ident4():return [[1.0 if i==j else 0.0 for j in range(4)] for i in range(4)]
def mul(a,b):return [[sum(a[i][k]*b[k][j] for k in range(4)) for j in range(4)] for i in range(4)]
def point(m,p):return {a:sum(m[i][j]*p[j] for j in range(3))+m[i][3] for i,a in enumerate('xyz')}
def pose(t):
    m=ident4();active=True;proof=[]
    for o in chain(t):
        c,i,d,e=o;q=d['m_LocalRotation'];assert abs(q['x'])<1e-6 and abs(q['y'])<1e-6,'Nonplanar rotation'
        assert abs(q['z']**2+q['w']**2-1)<1e-5
        a=2*math.atan2(q['z'],q['w']);co=math.cos(a);si=math.sin(a);p=d['m_LocalPosition'];s=d['m_LocalScale']
        local=[[co*s['x'],-si*s['y'],0,p['x']],[si*s['x'],co*s['y'],0,p['y']],[0,0,s['z'],p['z']],[0,0,0,1]];m=mul(m,local)
        go=c.ref(d['m_GameObject']);active=active and bool(go[2]['m_IsActive'])
        proof.append({'context':c.key,'source':e,'name':go[2]['m_Name'],'activeSelf':go[2]['m_IsActive'],'position':p,'rotation':q,'scale':s})
    return m,active,proof
def kind(o):return o[0].blocks[o[1]]['type']
def component_record(o):return {'context':o[0].key,'source':o[3],'unityClassId':kind(o),'configuration':o[2]}
def ref_owner(obj,field,index):
    prop=f'{field}.Array.data[{index}].m_Data'
    for layer in reversed(obj[3]['overrideLayers']):
        if any(m['propertyPath']==prop for m in layer['modifications']):return CONTEXTS[layer['context']]
    return obj[0]
def embedded(owner,ref,expected):
    obj=owner.ref(ref);assert obj and kind(obj)==expected,('Unexpected embedded asset',owner.key,ref,expected)
    key=owner.key+'/'+str(ref['fileID'])
    if key not in EMBEDDED:
        EMBEDDED[key]=dict(component_record(obj),id=key,rawSourceYaml=owner.blocks[int(ref['fileID'])]['raw'])
    if expected==114:
        assert 'm_Sprite' in obj[2],'Embedded object is not Tile'
        sr=obj[2]['m_Sprite']
        if sr.get('fileID') and not sr.get('guid'):embedded(obj[0],sr,213)
    return obj

visual_path=OUT/'visual-source-catalog.json';visual=json.loads(visual_path.read_text(encoding='utf-8'))
tile_defs={(t['sourceGuid'],str(t['fileID'])):t for t in visual['tileAssets']}
sprites={(s['sourceGuid'],s['sourceFileID']):s for s in visual['spriteMappings']}
for ext in visual.get('externalPackageResources',[]):
    for fid,s in ext['slices'].items():sprites[(ext['sourceGuid'],fid)]={'status':'resolved-package-sprite','slice':s}
maps=[];instances=[];cells_total=0;refcount_deltas=[]
DEST.mkdir(parents=True,exist_ok=True)
for level,path in SCENES.items():
    read(path+'.meta');root=Context(path,level)
    for c in walk(root):
        if c.instance:
            md=c.instance['m_Modification']
            assert not md.get('m_AddedComponents') and not md.get('m_AddedGameObjects'),'Added prefab objects need explicit handling'
        for ident,b in c.blocks.items():
            if b['stripped'] or b['type']!=TILEMAP:continue
            obj=c.obj(ident)
            if obj is None:continue
            d=obj[2];go=c.ref(d['m_GameObject'])
            if go is None:continue
            t=transform(go);matrix,active,proof=pose(t);components=comps(go)
            grids=[];body=None;body_comps=[]
            for node in reversed(chain(t)):
                node_go=node[0].ref(node[2]['m_GameObject']);nc=comps(node_go)
                if not grids:grids=[x for x in nc if kind(x)==GRID]
                if body is None:
                    body=next((x for x in nc if kind(x)==50),None)
                    if body:body_comps=nc
            assert len(grids)==1,('Missing/ambiguous Grid',c.key,ident)
            grid=grids[0][2];assert grid['m_CellLayout']==0 and grid['m_CellSwizzle']==0,'Unsupported Grid layout/swizzle'
            size=grid['m_CellSize'];gap=grid['m_CellGap'];assert all(abs(gap[a])<1e-7 for a in 'xyz'),'Nonzero Grid gap needs explicit center semantics'
            assert d['m_TileOrientation']==0,'Non-XY tile orientation'
            renderers=[x for x in components if kind(x)==RENDERER];colliders=[x for x in components if kind(x)==TILECOL]
            composites=[x for x in (body_comps or components) if kind(x)==66]
            enabled_renderer=any(x[2]['m_Enabled'] for x in renderers)
            effective_colliders=[]
            for col in colliders:
                if not col[2]['m_Enabled']:continue
                if col[2].get('m_UsedByComposite'):
                    assert len(composites)==1,('Composite ownership unresolved',c.key,ident)
                    if composites[0][2]['m_Enabled']:effective_colliders.append(composites[0])
                else:effective_colliders.append(col)
            collision_types=sorted({'trigger' if x[2]['m_IsTrigger'] else 'solid' for x in effective_colliders})
            role=('visual+' if enabled_renderer else '')+('/'.join(collision_types) if collision_types else 'visual-only' if enabled_renderer else 'neither')
            if role=='visual+visual-only':role='visual-only'
            map_id=c.key+'/tilemap-'+str(ident)
            rawcells=d.get('m_Tiles',[]) or [];assert isinstance(rawcells,list)
            coords=set();cells=[];used=defaultdict(Counter)
            def array_value(field,index,allow_none=False):
                if index==65535 and allow_none:return None
                arr=d.get(field,[]);assert 0<=index<len(arr),(map_id,field,index,len(arr))
                used[field][index]+=1;return arr[index]['m_Data']
            for cell in rawcells:
                pos=cell['first'];key=tuple(pos[a] for a in 'xyz');assert key not in coords,('Duplicate tile coordinate',map_id,key);coords.add(key)
                v=cell['second'];tile=array_value('m_TileAssetArray',v['m_TileIndex']);sprite=array_value('m_TileSpriteArray',v['m_TileSpriteIndex'],True)
                color=array_value('m_TileColorArray',v['m_TileColorIndex']);cm=array_value('m_TileMatrixArray',v['m_TileMatrixIndex']);spawn=array_value('m_TileObjectToInstantiateArray',v['m_TileObjectToInstantiateIndex'],True)
                td=tile_defs.get((tile.get('guid'),str(tile.get('fileID'))))
                if tile.get('fileID') and not tile.get('guid'):
                    local=embedded(ref_owner(obj,'m_TileAssetArray',v['m_TileIndex']),tile,114)
                    td={'source':local[0].path+'#'+str(local[1]),'configuration':local[2]}
                assert not tile.get('fileID') or td is not None,('Tile identity not in visual catalog',tile)
                sm=sprites.get((sprite.get('guid'),str(sprite.get('fileID')))) if sprite else None
                if sprite and sprite.get('fileID') and not sprite.get('guid'):
                    local=embedded(ref_owner(obj,'m_TileSpriteArray',v['m_TileSpriteIndex']),sprite,213)
                    sm={'status':'embedded-sprite-null-texture' if local[2].get('m_RD',{}).get('texture',{}).get('fileID',0)==0 else 'embedded-sprite-declaration'}
                assert not sprite or not sprite.get('fileID') or sm is not None,('Sprite identity not in visual catalog',sprite)
                anchor=point(matrix,[(pos[a]+d['m_TileAnchor'][a])*size[a] for a in 'xyz'])
                corners=[point(matrix,[(pos['x']+dx)*size['x'],(pos['y']+dy)*size['y'],pos['z']*size['z']]) for dx,dy in [(0,0),(1,0),(1,1),(0,1)]]
                cells.append({'cell':list(key),'indices':{k:v[k] for k in v if k.startswith('m_')},'worldAnchor':anchor,'worldGridQuad':corners,
                    'tileSource':td['source'] if td else None,'spriteStatus':sm['status'] if sm else 'null-sprite'})
            for field,counts in used.items():
                for index,count in counts.items():
                    stored=d[field][index]['m_RefCount']
                    if count!=stored:refcount_deltas.append({'mapId':map_id,'array':field,'index':index,'serializedRefCount':stored,'actualCellReferences':count})
            # Retain full effective tables; each cell's indices reconstruct color/matrix/tile/sprite/spawn data.
            record={'id':map_id,'levelId':level,'name':go[2]['m_Name'],'source':obj[3],'activeInHierarchy':active,'tilemapEnabled':bool(d['m_Enabled']),
                'roleFromEnabledComponents':role,'effectiveCollisionKinds':collision_types,'geometryStatus':'Grid quads/anchors only; not sprite outlines, Tile/RuleTile evaluated collision shapes or Composite polygons',
                'worldMatrix':matrix,'transformChain':proof,'grid':component_record(grids[0]),'renderers':[component_record(x) for x in renderers],
                'tilemapColliders':[component_record(x) for x in colliders],'compositeColliders':[component_record(x) for x in composites],
                'rigidbody':component_record(body) if body else None,'gameObjectLayer':go[2]['m_Layer'],
                'effectiveConfiguration':{k:v for k,v in d.items() if k!='m_Tiles'},'cellCount':len(cells),'cells':cells}
            name=level+'-'+sha(map_id.encode())[:16]+'.json';target=DEST/name
            target.write_text(json.dumps(record,ensure_ascii=False,separators=(',',':'))+'\n',encoding='utf-8')
            bounds=None
            if cells:bounds={side:{a:fn(p[a] for cell in cells for p in cell['worldGridQuad']) for a in 'xyz'} for side,fn in [('min',min),('max',max)]}
            maps.append({k:record[k] for k in ['id','levelId','name','activeInHierarchy','tilemapEnabled','roleFromEnabledComponents','cellCount'] } | {'path':target.relative_to(ROOT).as_posix(),'sha256':sha(target.read_bytes()),'worldGridAabb':bounds,'arrayOverrideLayers':len(obj[3]['overrideLayers'])})
            instances.append(record);cells_total+=len(cells)
    print(level,'maps',sum(m['levelId']==level for m in maps),'cells',sum(m['cellCount'] for m in maps if m['levelId']==level),flush=True)

# Independent previous narrow prologue extractor; compare the same 217 cells after inherited transforms.
whitebox_path=OUT/'prologue-whitebox.json';whitebox=json.loads(whitebox_path.read_text(encoding='utf-8-sig'))
crosschecks=[]
for room in whitebox['rooms']:
    found=[x for x in instances if x['id']==f"prologue/{room['sourceInstance']}/tilemap-6271823670962273789"]
    assert len(found)==1,'Missing old whitebox collision map'
    actual=sorted((round(c['worldAnchor']['x'],5),round(c['worldAnchor']['y'],5)) for c in found[0]['cells'])
    expected=sorted((round(c['x'],5),round(c['y'],5)) for c in room['cells'])
    assert actual==expected,('Independent prologue positions differ',room['sourceInstance'])
    crosschecks.append({'instance':room['sourceInstance'],'cells':len(actual),'matches':True})
for p,h in HASHES.items():assert sha((SOURCE/p).read_bytes())==h,'Source drift '+p
counts={level:{'maps':sum(m['levelId']==level for m in maps),'nonempty':sum(m['levelId']==level and m['cellCount']>0 for m in maps),'cells':sum(m['cellCount'] for m in maps if m['levelId']==level)} for level in SCENES}
result={'schemaVersion':1,'scope':'Effective serialized Tilemap instance arrays and planar parent TRS. No Unity runtime/import, RuleTile evaluation, Composite generation or reachability acceptance.',
    'counts':counts,'maps':maps,'embeddedSceneAssets':list(EMBEDDED.values()),'referenceCountDifferences':refcount_deltas,'truncatedArrayOverrides':TRUNCATED_OVERRIDES,'excludedGeneratedCompositeCacheOverrides':GENERATED_CACHE_OVERRIDES,'nonFiniteSourceOverrides':NONFINITE_OVERRIDES,'zeroInitializedExpandedSlots':dict(ZERO_COUNTS),'arraySemantics':'Preserve inherited prefix, resize to explicit size, zero native value fields in new slots, apply in-range element overrides; retain stale out-of-range diffs separately without growing arrays. Non-finite source literals retained as strings, never repaired silently. Generated Composite cache is excluded from effective configuration. Unsupported structures fail closed. Runtime import unverified.',
    'independentPrologueChecks':crosschecks,'projectEvidence':[{'path':p.relative_to(ROOT).as_posix(),'sha256':sha(p.read_bytes())} for p in [visual_path,whitebox_path]],
    'sources':[{'path':p,'sha256':h} for p,h in sorted(HASHES.items())]}
(OUT/'tilemap-instance-catalog.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
lines=['# Tilemap实例静态重建证据','','角色取实际启用Renderer/Collider配置；格子四边形不是碰撞多边形，不判断安全区。','','| 实例ID | 名称 | 激活 | 配置角色 | 格子数 | 数据 |','| --- | --- | --- | --- | ---: | --- |']
for m in maps:lines.append(f"| {m['id']} | {m['name']} | {m['activeInHierarchy']} | {m['roleFromEnabledComponents']} | {m['cellCount']} | {m['path']} |")
lines+=['',f'总地图 {len(maps)}，格子 {cells_total}；来源哈希 {len(HASHES)}；序章独立坐标交叉验证 {len(crosschecks)} 组；序列化RefCount差异 {len(refcount_deltas)} 项单独保留。']
(ROOT/'docs/implementation/evidence/tilemap-instance-audit.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
(ROOT/'docs/implementation/evidence/tilemap-instance-audit.json').write_text(json.dumps({'counts':counts,'maps':len(maps),'cells':cells_total,'sourceHashes':len(HASHES),'refCountDifferences':len(refcount_deltas),'crossChecks':crosschecks},indent=2)+'\n',encoding='utf-8')
print(json.dumps(counts))
