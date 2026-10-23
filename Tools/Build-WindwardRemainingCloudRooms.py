"""Original remaining cloud room inputs. Mountain stays read-only; no runtime acceptance."""
import json,pathlib,hashlib
root=pathlib.Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
catalog=read(root/'Migration/Mountain/room-reconstruction-catalog.json')
for ident,spawn in [('1873305656',dict(x=-15,y=-5)),('572574749',dict(x=62,y=6.5)),('1352656841',dict(x=106,y=18)),('811923621',dict(x=226,y=47))]:
    room=next(r for r in catalog['rooms'] if r['id']=='summit/'+ident)
    boxes=[];maps=[];platforms=[]
    for entry in room['maps']:
        p=root/entry['path'];assert sha(p)==entry['sha256']
        data=read(p)
        if entry['activeInHierarchy'] and entry['tilemapEnabled']:
            objects=data['effectiveConfiguration'].get('m_TileObjectToInstantiateArray',[])
            for cell in data['cells']:
                index=cell['indices']['m_TileObjectToInstantiateIndex']
                if index==65535:continue
                ref=objects[index]['m_Data'];assert ref['guid']=='68f00d58e3ade574786049a638e4ce6f'
                matrix=data['effectiveConfiguration']['m_TileMatrixArray'][cell['indices']['m_TileMatrixIndex']]['m_Data']
                assert all(float(matrix['e'+str(i)+str(j)])==(1 if i==j else 0) for i in range(4) for j in range(4))
                platforms.append(dict(id=data['id']+'/spawn-'+','.join(map(str,cell['cell'])),worldOrigin=cell['worldAnchor'],sourceMap=entry['path'],sourcePrefab=ref))
        if not entry['activeTerrainCandidate']:continue
        spans={}
        for cell in data['cells']:
            assert cell['tileSource']=='Assets/Level/TempLevel/tempTile.asset'
            q=cell['worldGridQuad'];a,b=min(v['x'] for v in q),max(v['x'] for v in q);lo,hi=min(v['y'] for v in q),max(v['y'] for v in q)
            assert abs(b-a-1)<1e-6 and abs(hi-lo-1)<1e-6
            spans.setdefault((lo,hi),[]).append((a,b))
        for (lo,hi),pieces in sorted(spans.items()):
            merged=[]
            for a,b in sorted(pieces):
                if merged and abs(merged[-1][1]-a)<1e-6:merged[-1][1]=b
                else:merged.append([a,b])
            boxes.extend(dict(x=(a+b)/2,y=(lo+hi)/2,w=b-a,h=hi-lo) for a,b in merged)
        maps.append(entry)
    assert not any(abs(b['x']-spawn['x'])<b['w']/2+.5 and abs(b['y']-spawn['y'])<b['h']/2+.89 for b in boxes),'spawn intersects original solid'
    result=dict(sourceRoom=room['id'],sourceName=room['sourceName'],spawn=spawn,boxes=boxes,flowers=[],platforms=platforms,maps=maps,sourceMapHashes={m['path']:m['sha256'] for m in room['maps']},excludedObjectIds=[x for x in room['objectIds'] if '/secret-wall-' not in x],scope='Original collision and generated-platform data for independent cloud candidates; no runtime acceptance. P01/P04 closed; S4 checkpoint business excluded.')
    (root/('Migration/Mountain/s3-remaining-cloud-'+ident+'.json')).write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
    print(ident,len(boxes),'boxes',len(platforms),'original generated supports','spawn',spawn)

