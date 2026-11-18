"""Read-only semantic comparison across Unity's save/reindex operation."""
from pathlib import Path
import sys,copy,json
sys.dont_write_bytecode=True
sys.path.insert(0,str(Path('docs/design/planning/screenshot-issues-20261115').resolve()))
from inspect_serialized import load
OUT=Path('docs/implementation/later-room-defects-20261116')
plan=json.loads((OUT/'repair-plan.json').read_text())
results=[]
for row in plan:
    old=load(OUT/'backup'/row['scene']);new=load(row['scene'])
    differences=[]
    for fid,(typ,data,_) in old.items():
        if fid not in new:differences.append({'id':fid,'type':typ,'removed':True});continue
        other=copy.deepcopy(new[fid][1]);data=copy.deepcopy(data)
        if typ=='Tilemap':
            def canonical(d):
                # Saved array order is internal, referenced values are the terrain identity.
                for cell in d.get('m_Tiles',[]):
                    val=cell['second']
                    for key,array in [('m_TileIndex','m_TileAssetArray'),('m_TileSpriteIndex','m_TileSpriteArray'),('m_TileMatrixIndex','m_TileMatrixArray'),('m_TileColorIndex','m_TileColorArray'),('m_TileObjectToInstantiateIndex','m_TileGameObjectArray')]:
                        if key in val and array in d:
                            index=val[key];val[key]=d[array][index].get('m_Data',d[array][index]) if 0<=index<len(d[array]) else index
                for key in list(d):
                    if key.endswith('Array'):d.pop(key)
            canonical(data);canonical(other)
        if data!=other:
            differences.append({'id':fid,'type':typ,'fields':[k for k in set(data)|set(other) if data.get(k)!=other.get(k)]})
    results.append({'room':row['name'],'differences':differences,'added':[{'id':fid,'type':new[fid][0]} for fid in new if fid not in old]})
(OUT/'serialized-integrity.json').write_text(json.dumps(results,indent=2),encoding='utf-8')
for r in results:print(r['room'],r['differences'],r['added'])
