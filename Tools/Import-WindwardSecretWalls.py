"""Import populated original secret walls; preserve empty/inactive inventory and GUIDs."""
import hashlib, json, pathlib, re, shutil
root = pathlib.Path(__file__).resolve().parents[1]
old = root.parent / 'Mountain'
read = lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
catalog = read(root/'Migration/Mountain/mushroom-secret-wall-catalog.json')
maps = {d['id']:(p,d) for p in (root/'Migration/Mountain/TilemapInstances').glob('*.json') for d in [read(p)]}
def index(folder):
    result = {}
    for p in folder.rglob('*.meta'):
        m = re.search(r'^guid: (\w+)', p.read_text(encoding='utf-8-sig', errors='replace'), re.M)
        if m: result[m[1]] = p.with_suffix('')
    return result
src, dst = index(old/'Assets'), index(root/'Assets')
assets, walls = {}, []
for w in catalog['items']:
    if w['kind'] != 'secret-wall': continue
    component = next(c for c in w['components'] if c['unityClassId']==1839735485)
    p, data = maps[w['id'].rsplit('/',1)[0]+'/tilemap-'+str(component['source']['fileID'])]
    cfg = data['effectiveConfiguration']
    # Every original instance currently uses identity cell transforms and white cell color.
    for c in data['cells']:
        matrix = cfg['m_TileMatrixArray'][c['indices']['m_TileMatrixIndex']]['m_Data']
        assert all(float(matrix['e'+str(i)+str(j)]) == (1 if i==j else 0) for i in range(4) for j in range(4)), w['id']
        color = cfg['m_TileColorArray'][c['indices']['m_TileColorIndex']]['m_Data']
        assert all(float(v)==1 for v in color.values()), w['id']
    sources = {c['tileSource'] for c in data['cells']}
    for c in data['cells']:
        g = cfg['m_TileSpriteArray'][c['indices']['m_TileSpriteIndex']]['m_Data']['guid']
        sources.add(src[g].relative_to(old).as_posix())
    for relative in sorted(sources):
        if relative in assets: continue
        original = old/relative; meta = pathlib.Path(str(original)+'.meta')
        guid = re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig'),re.M)[1]
        target = dst.get(guid,root/'Assets/GameResource/Windward/Art/Mechanisms/Secret'/original.name)
        if target.exists():
            assert target.read_bytes()==original.read_bytes(),str(target)
            assert re.search(r'^guid: (\w+)',pathlib.Path(str(target)+'.meta').read_text(encoding='utf-8-sig'),re.M)[1]==guid
        else:
            target.parent.mkdir(parents=True,exist_ok=True)
            shutil.copyfile(original,target); shutil.copyfile(meta,str(target)+'.meta')
        dst[guid]=target
        assets[relative]=dict(source=relative,target=target.relative_to(root).as_posix(),guid=guid,sha256=sha(original),sourceMetaSha256=sha(meta))
    renderer = data['renderers'][0]['configuration']
    walls.append(dict(id=w['id'],active=w['activeInHierarchy'],enabled=w['scriptEnabled'],fadeTime=w['configuration']['fadeTime'],origin=w['worldPosition'],color=cfg['m_Color'],sortingOrder=renderer.get('m_SortingOrder',0),sourceMap=p.relative_to(root).as_posix(),sourceMapSha256=sha(p),cells=[dict(x=c['cell'][0],y=c['cell'][1],tile=assets[c['tileSource']]['target']) for c in data['cells']],triggerEvidence=w['exactWorldTriggerGeometry']))
output=dict(walls=walls,assets=list(assets.values()),scope='Original static import; room routes require separate runtime validation')
(root/'Migration/Mountain/s3-secret-all.json').write_text(json.dumps(output,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(instances=len(walls),populated=sum(bool(w['cells']) for w in walls),activePopulated=sum(bool(w['cells']) and w['active'] for w in walls),assets=len(assets),cells=sum(len(w['cells']) for w in walls))))
