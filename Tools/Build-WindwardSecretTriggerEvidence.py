"""Resolve original generated Composite paths for comparison, respecting final array sizes."""
import copy,json,pathlib,re,yaml
root=pathlib.Path(__file__).resolve().parents[1]
old=root.parent/'Mountain'
data=json.loads((root/'Migration/Mountain/s3-secret-all.json').read_text(encoding='utf-8-sig'))
result=[]
for wall in data['walls']:
    tilemap=json.loads((root/wall['sourceMap']).read_text(encoding='utf-8-sig'))
    comp=tilemap['compositeColliders'][0]; source=comp['source']
    text=(old/source['source']).read_text(encoding='utf-8-sig')
    block=re.search(r'^--- !u!66 &'+source['fileID']+r'\r?\n(.*?)(?=^---|\Z)',text,re.M|re.S)
    original=yaml.safe_load(block[1])['CompositeCollider2D']
    paths=copy.deepcopy(original.get('m_CompositePaths',{}).get('m_Paths',[]))
    for layer in source.get('overrideLayers',[]):
        mods={m['propertyPath']:m['value'] for m in layer['modifications']}
        prefix='m_CompositePaths.m_Paths'
        if prefix+'.Array.size' in mods:
            size=int(mods[prefix+'.Array.size']);paths=paths[:size]+[[] for _ in range(max(0,size-len(paths)))]
        for i,path in enumerate(paths):
            key=prefix+'.Array.data['+str(i)+']'
            if key+'.Array.size' in mods:
                size=int(mods[key+'.Array.size']);paths[i]=path[:size]+[dict(x=0,y=0) for _ in range(max(0,size-len(path)))]
            for j,point in enumerate(paths[i]):
                for axis in ('x','y'):
                    field=key+'.Array.data['+str(j)+'].'+axis
                    if field in mods:point[axis]=float(mods[field])
    # CompositePaths uses lowercase float vectors. ColliderPaths' uppercase fixed-point cache is separate.
    normalized=[[dict(x=float(p['x']),y=float(p['y'])) for p in path] for path in paths]
    result.append(dict(id=wall['id'],active=wall['active'],cellCount=len(wall['cells']),paths=normalized))
(root/'Migration/Mountain/s3-secret-original-paths.json').write_text(json.dumps(dict(walls=result),indent=2)+'\n',encoding='utf-8')
print([(w['id'],[len(p) for p in w['paths']]) for w in result if w['cellCount']])
