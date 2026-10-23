"""All original collapse instances and audio; original Broken Road geometry. Mountain read-only."""
from pathlib import Path
import json,hashlib
root=Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
resolver=root/'Tools/Resolve-WindwardCameraCheckpoints.py'
api={'__file__':str(resolver)}
exec(resolver.read_text(encoding='utf-8-sig').split("scenes={'prologue'")[0],api)
catalog=read(root/'Migration/Mountain/mechanism-source-catalog.json')
rooms=read(root/'Migration/Mountain/room-reconstruction-catalog.json')['rooms']
contexts={level:api['Context'](path,level) for level,path in [('forest','Assets/Level/Level-Forest/Level-Forest.unity'),('summit','Assets/Level/Level-Top.unity')]}
items=[]
for m in catalog['mechanisms']:
    if m['kind']!='collapsing-platform':continue
    assert all(v==1 for v in m['worldScale'].values())
    box=m['colliders'][0]['configuration'];assert box['m_Offset']==dict(x=0,y=0)
    tiles=[]
    for support in catalog['supportComponents']:
        if support['id'] not in m['supportComponentIds']:continue
        c=contexts[m['levelId']]
        for part in support['id'].split('/')[1:-1]:c=c.child(int(part))
        script=c.obj(int(support['source']['fileID']));go=c.ref(script[2]['m_GameObject'])
        audio=next((x for x in api['components'](go) if x[0].blocks[x[1]]['type']==82),None)
        pos,scale,active,proof=api['geometry'](api['transform'](go))
        assert scale==[1,1,1] and pos[1]==m['worldPosition']['y']
        a=audio[2] if audio else {}
        tiles.append(dict(offset=pos[0]-m['worldPosition']['x'],volume=a.get('m_Volume',0),pitch=a.get('m_Pitch',1),clip=a.get('m_audioClip',{}).get('guid'),audioAbsent=audio is None,source=audio[3] if audio else go[3]))
    tiles.sort(key=lambda t:t['offset'])
    width=box['m_Size']['x'];assert len(tiles)==width
    assert [t['offset'] for t in tiles]==[i-(width-1)/2 for i in range(width)]
    room=next(r for r in rooms if m['id'] in r['objectIds'])
    items.append(dict(id=m['id'],position=m['worldPosition'],width=width,height=box['m_Size']['y'],active=m['activeInHierarchy'],enabled=m['scriptEnabled'],collapseDelay=m['parameters']['maxFrames']/60,recoveryDelay=m['parameters']['reFrames']/60,canRecover=bool(m['parameters']['isCanRe']),tiles=tiles,source=m['source'],room=room['id'],roomName=room['sourceName']))
sources=[dict(path=p,sha256=h) for p,h in sorted(api['HASHES'].items())]
for s in sources:assert sha(api['SOURCE']/s['path'])==s['sha256']
(root/'Migration/Mountain/s3-collapse-collection.json').write_text(json.dumps(dict(items=items,sources=sources,scope='17 original instance candidates; prefab authoring not route or S3 acceptance'),ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
room=next(r for r in rooms if r['id']=='forest/518576824');boxes=[];platforms=[];maps=[]
for entry in room['maps']:
    path=root/entry['path'];assert sha(path)==entry['sha256'];data=read(path)
    if entry['activeInHierarchy'] and entry['tilemapEnabled']:
        objects=data['effectiveConfiguration'].get('m_TileObjectToInstantiateArray',[])
        for cell in data['cells']:
            idx=cell['indices']['m_TileObjectToInstantiateIndex']
            if idx==65535:continue
            ref=objects[idx]['m_Data'];assert ref['guid']=='68f00d58e3ade574786049a638e4ce6f'
            matrix=data['effectiveConfiguration']['m_TileMatrixArray'][cell['indices']['m_TileMatrixIndex']]['m_Data']
            assert all(float(matrix['e'+str(i)+str(j)])==(1 if i==j else 0) for i in range(4) for j in range(4))
            platforms.append(dict(id=data['id']+'/spawn-'+','.join(map(str,cell['cell'])),worldOrigin=cell['worldAnchor']))
    if not entry['activeTerrainCandidate']:continue
    spans={}
    for cell in data['cells']:
        # forest9_0 has a verified Unity-imported four-corner +/-0.5 physics shape.
        assert cell['tileSource'] in ('Assets/Level/TempLevel/tempTile.asset','Assets/Tile/temp/forest9_0.asset')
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
result=dict(sourceRoom=room['id'],sourceName=room['sourceName'],spawn=dict(x=29,y=1.7),boxes=boxes,flowers=[],platforms=platforms,maps=maps,collapseIds=[m['id'] for m in items if m['room']==room['id']],excludedObjectIds=[i for i in room['objectIds'] if '/collapsing-platform-' not in i])
(root/'Migration/Mountain/s3-collapse-broken-road.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(instances=len(items),widths=[i['width'] for i in items],boxes=len(boxes),supports=len(platforms),room=result['sourceName'],excluded=result['excludedObjectIds']),ensure_ascii=False))
