"""Read-only scan of saved room geometry and sprite alpha. Findings are candidates."""
from pathlib import Path
import sys,json,re,hashlib,collections,functools
from PIL import Image
sys.dont_write_bytecode=True
ROOT=Path.cwd();OUT=ROOT/'docs/implementation/later-room-defects-20261116'
sys.path.insert(0,str(ROOT/'docs/design/planning/screenshot-issues-20261115'))
from inspect_serialized import load
guid={}
for meta in (ROOT/'Assets/GameResource/Windward').rglob('*.meta'):
    m=re.search(r'^guid: ([0-9a-f]+)',meta.read_text(encoding='utf-8-sig'),re.M)
    if m:guid[m[1]]=Path(str(meta)[:-5])
@functools.lru_cache(None)
def tile_info(key):
    path=guid.get(key)
    if not path:return {'missingGuid':key}
    docs=load(path);mono=next((d for typ,d,_ in docs.values() if typ=='MonoBehaviour'),{})
    sprite=next((d for typ,d,_ in docs.values() if typ=='Sprite'),None)
    result={'tile':path.relative_to(ROOT).as_posix(),'physics':mono.get('_physics')}
    if not sprite:return result
    tex=guid.get(sprite['m_RD']['texture'].get('guid'));rect=sprite['m_Rect']
    result.update(texture=tex.relative_to(ROOT).as_posix() if tex else None,rect=[rect[k] for k in ['x','y','width','height']])
    if tex:
        im=Image.open(tex).convert('RGBA');x,y,w,h=map(round,result['rect']);alpha=im.crop((x,im.height-y-h,x+w,im.height-y)).getchannel('A')
        result.update(alphaFraction=sum(v>0 for v in alpha.getdata())/(w*h),alphaBounds=alpha.getbbox())
    return result
rooms=[];candidates=[];orphans=[];boards=[]
for path in sorted((ROOT/'Assets/Game/Levels/Windward').rglob('*_Content.unity')):
    docs=load(path);gos={k:d for k,(t,d,_) in docs.items() if t=='GameObject'}
    transforms={k:d for k,(t,d,_) in docs.items() if t=='Transform' and 'm_GameObject' in d};bygo={d['m_GameObject']['fileID']:k for k,d in transforms.items()}
    def hierarchy(go):
        t=transforms.get(bygo.get(go),{});parent=t.get('m_Father',{}).get('fileID',0)
        return (hierarchy(transforms[parent]['m_GameObject']['fileID'])+'/' if parent in transforms else '')+gos[go].get('m_Name','prefab-ref-'+str(go))
    def active(go):
        t=transforms.get(bygo.get(go),{});parent=t.get('m_Father',{}).get('fileID',0)
        return bool(gos[go].get('m_IsActive',1)) and (active(transforms[parent]['m_GameObject']['fileID']) if parent in transforms else True)
    maps=[];small=[]
    for fid,(typ,d,_) in docs.items():
        if typ!='Tilemap':continue
        go=d['m_GameObject']['fileID'];name=hierarchy(go)
        if 'tilemap-9201271789905852344/Tiles' not in name or not active(go):continue
        for entry in d.get('m_Tiles',[]):
            cell=entry['first'];index=entry['second']['m_TileIndex'];ref=d['m_TileAssetArray'][index]['m_Data'];info=tile_info(ref.get('guid',''))
            if info.get('alphaFraction',1)<.20:
                c={'room':path.stem.replace('_Content',''),'scene':path.relative_to(ROOT).as_posix(),'map':fid,'cell':[cell[k] for k in 'xyz'],**info}
                candidates.append(c);small.append(c)
        maps.append({'id':fid,'cells':len(d.get('m_Tiles',[]))})
    for fid,(typ,d,_) in docs.items():
        go=d.get('m_GameObject',{}).get('fileID',0)
        if go not in gos or not active(go):continue
        name=hierarchy(go)
        if 'Collider2D' in typ and d.get('m_Enabled') and not d.get('m_IsTrigger') and ('RetainedPhysics' in name or '__V6' in name):orphans.append({'room':path.stem.replace('_Content',''),'id':fid,'type':typ,'path':name})
        if typ=='SpriteRenderer' and ('OriginalBoard' in name or 'RouteStep' in name):
            t=transforms[bygo[go]];boards.append({'room':path.stem.replace('_Content',''),'id':fid,'path':name,'scale':t['m_LocalScale'],'position':t['m_LocalPosition']})
    rooms.append({'name':path.stem.replace('_Content',''),'scene':path.relative_to(ROOT).as_posix(),'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'bodyMaps':maps,'lowAlphaCells':len(small)})
OUT.mkdir(parents=True,exist_ok=True)
for name,value in [('rooms',rooms),('low-alpha-candidates',candidates),('retained-physics-candidates',orphans),('board-transforms',boards)]:
    (OUT/(name+'.json')).write_text(json.dumps(value,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'rooms':len(rooms),'lowAlphaCellsByRoom':dict(collections.Counter(x['room'] for x in candidates)),'retainedPhysicsByRoom':dict(collections.Counter(x['room'] for x in orphans)),'boardSegmentsByRoom':dict(collections.Counter(x['room'] for x in boards))},ensure_ascii=False))
