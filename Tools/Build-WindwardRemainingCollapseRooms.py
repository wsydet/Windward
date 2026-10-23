"""Seven original room geometry candidates, with explicit carrier exclusions."""
from pathlib import Path
import json,hashlib,math
root=Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rooms=read(root/'Migration/Mountain/room-reconstruction-catalog.json')['rooms']
items=read(root/'Migration/Mountain/s3-collapse-collection.json')['items']
mushrooms=read(root/'Migration/Mountain/mushroom-secret-wall-catalog.json')['items']
room_ids=['forest/828152402','forest/754588450','forest/1399359012','forest/1820702166','summit/116232857','summit/519855983','summit/845093209']
outputs=[]
for ident in room_ids:
    room=next(r for r in rooms if r['id']==ident);boxes=[];platforms=[];maps=[]
    for entry in room['maps']:
        p=root/entry['path'];assert sha(p)==entry['sha256'];data=read(p)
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
    platforms_here=[i for i in items if i['room']==ident]
    # Candidate ledges are geometric suggestions, not reachability or checkpoint decisions.
    ledges=[]
    for b in boxes:
        for x in sorted(set([b['x'],b['x']-b['w']/2+.55,b['x']+b['w']/2-.55])):
            y=b['y']+b['h']/2+.9
            if any(abs(o['x']-x)<o['w']/2+.4-.01 and abs(o['y']-y)<o['h']/2+.89-.01 for o in boxes):continue
            ledges.append(dict(x=round(x,3),y=round(y,3)))
    first=platforms_here[0]['position']
    ledges.sort(key=lambda p:abs(p['x']-first['x'])+abs(p['y']-first['y']))
    assert ledges
    blocked=[i for i in room['objectIds'] if '/wind-machine-' in i or '/cloud-' in i]
    springs=[]
    for m in mushrooms:
        if m['id'] not in room['objectIds'] or m['kind']!='directional-mushroom':continue
        config=m['configuration'];mat=m['worldMatrixXY'];angle=math.degrees(math.atan2(mat[1][0],mat[0][0]));sx=math.hypot(mat[0][0],mat[1][0]);sy=math.hypot(mat[0][1],mat[1][1]);assert abs(mat[0][0]*mat[0][1]+mat[1][0]*mat[1][1])<1e-6
        assert mat[0][0]*mat[1][1]-mat[0][1]*mat[1][0]>0
        box=next(c['configuration'] for c in m['components'] if c['unityClassId']==61)
        assert config['mushClip']['guid']=='3881650b705d0b3448aa888b4f0c0ea5'
        springs.append(dict(id=m['id'],position=m['worldPosition'],angle=angle,scale=dict(x=sx,y=sy,z=1),up=bool(config['isUp']),direction=config['dirX'],upSpeed=config['mashSpeedY'],sideX=config['xMashSpeedX'],sideY=config['xMashSpeedY'],frames=config['mashJumpFrame'],size=box['m_Size'],offset=box['m_Offset'],active=m['activeInHierarchy'],enabled=m['scriptEnabled']))
    out=dict(sourceRoom=ident,sourceName=room['sourceName'],spawn=ledges[0],boxes=boxes,flowers=[],mushrooms=springs,platforms=platforms,maps=maps,collapseIds=[i['id'] for i in platforms_here],carrierDependencies=blocked,excludedObjectIds=[i for i in room['objectIds'] if '/collapsing-platform-' not in i and i not in [m['id'] for m in springs]],geometricLedgeCandidates=ledges,scope='Original terrain/collapse and directional mushroom candidates; carrier routes not implemented, no runtime acceptance')
    path='Migration/Mountain/s3-collapse-room-'+ident.replace('/','-')+'.json'
    (root/path).write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n',encoding='utf-8');outputs.append(path)
    print(ident,len(boxes),'boxes',len(platforms),'supports', 'carrier',bool(blocked),'collapse',[(i['position']['x'],i['position']['y']) for i in platforms_here], 'ledges',ledges[:7])
(root/'Migration/Mountain/s3-collapse-remaining-rooms.json').write_text(json.dumps(dict(paths=outputs),indent=2)+'\n',encoding='utf-8')
