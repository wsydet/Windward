"""Static secret-wall candidates only. Original carrier solutions remain gated by P01/P04."""
import json,pathlib,hashlib
root=pathlib.Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
catalog=read(root/'Migration/Mountain/room-reconstruction-catalog.json')
for ident,spawn in [('237546509',dict(x=151,y=91)),('1128353692',dict(x=202.5,y=146.2))]:
    room=next(r for r in catalog['rooms'] if r['id']=='forest/'+ident)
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
    result=dict(sourceRoom=room['id'],sourceName=room['sourceName'],spawn=spawn,boxes=boxes,flowers=[],platforms=platforms,maps=maps,sourceMapHashes={m['path']:m['sha256'] for m in room['maps']},excludedObjectIds=[x for x in room['objectIds'] if '/secret-wall-' not in x],scope='Static local ledge to original hidden wall only. No carriers, substitute supports, checkpoint/collectible business or full original solution. P01/P04 remain open.')
    (root/('Migration/Mountain/s3-secret-mantis-'+ident+'.json')).write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
    print(ident,len(boxes),'boxes',len(platforms),'original generated supports','spawn',spawn)

