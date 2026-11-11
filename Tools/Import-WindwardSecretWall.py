"""Copy only original Crossroad Tile and texture dependencies, preserving GUID/subsprites."""
import hashlib,json,pathlib,re,shutil
root=pathlib.Path(__file__).resolve().parents[1]
old=root.parent/'Mountain'
data=json.loads((root/'Migration/Mountain/TilemapInstances/forest-607fb9aec84aaa97.json').read_text(encoding='utf-8-sig'))
sources={c['tileSource'] for c in data['cells']}
texture_guids={a['m_Data']['guid'] for a in data['effectiveConfiguration']['m_TileSpriteArray']}
def index(folder):
    result={}
    for p in folder.rglob('*.meta'):
        m=re.search(r'^guid: (\w+)',p.read_text(encoding='utf-8-sig',errors='replace'),re.M)
        if m:result[m[1]]=p.with_suffix('')
    return result
src=index(old/'Assets');dst=index(root/'Assets')
sources.update(str(src[g].relative_to(old)).replace('\\','/') for g in texture_guids)
records=[]
for relative in sorted(sources):
    p=old/relative;meta=pathlib.Path(str(p)+'.meta');guid=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig'),re.M)[1]
    target=dst.get(guid,root/'Assets/GameResource/Windward/Art/Mechanisms/Secret'/p.name)
    if target.exists():
        assert target.read_bytes()==p.read_bytes(),str(target)
    else:
        target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,target);shutil.copyfile(meta,str(target)+'.meta')
    records.append(dict(source=relative,target=str(target.relative_to(root)).replace('\\','/'),guid=guid,sha256=hashlib.sha256(p.read_bytes()).hexdigest(),sourceMetaSha256=hashlib.sha256(meta.read_bytes()).hexdigest()))
cells=[]
for c in data['cells']:
    tile=next(a for a in records if a['source']==c['tileSource'])
    cells.append(dict(x=c['cell'][0],y=c['cell'][1],tile=tile['target']))
output=dict(sourceId=data['id'],origin=dict(x=223,y=128.75),fadeTime=1,cells=cells,assets=records)
(root/'Migration/Mountain/s3-secret-crossroad.json').write_text(json.dumps(output,indent=2)+'\n',encoding='utf-8')
print('Imported/reused',len(records),'assets for',len(cells),'original cells')
