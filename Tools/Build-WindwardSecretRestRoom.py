"""Bake Rest's original solid cells and generated one-way platforms; Mountain is read-only."""
import hashlib,json,pathlib
root=pathlib.Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
room=next(r for r in read(root/'Migration/Mountain/room-reconstruction-catalog.json')['rooms'] if r['id']=='forest/572031565')
boxes=[];maps=[]
for entry in room['maps']:
    if not entry['activeTerrainCandidate']:continue
    path=root/entry['path'];assert sha(path)==entry['sha256']
    data=read(path);spans={}
    for cell in data['cells']:
        assert cell['tileSource']=='Assets/Level/TempLevel/tempTile.asset'
        q=cell['worldGridQuad'];x0,x1=min(v['x'] for v in q),max(v['x'] for v in q);y0,y1=min(v['y'] for v in q),max(v['y'] for v in q)
        assert abs(x1-x0-1)<1e-6 and abs(y1-y0-1)<1e-6
        spans.setdefault((y0,y1),[]).append((x0,x1))
    for (y0,y1),pieces in sorted(spans.items()):
        merged=[]
        for a,b in sorted(pieces):
            if merged and abs(merged[-1][1]-a)<1e-6:merged[-1][1]=b
            else:merged.append([a,b])
        boxes.extend(dict(x=(a+b)/2,y=(y0+y1)/2,w=b-a,h=y1-y0) for a,b in merged)
    maps.append(entry)
support=root/'Migration/Mountain/checkpoint-support-audit.json';audit=read(support)
platforms=[p for p in audit['generatedPlatforms'] if p['mapId'].startswith(room['id']+'/') and p['activeInHierarchy']]
assert len(platforms)==6 and all(p['serializedPrefabReference']['guid']=='68f00d58e3ade574786049a638e4ce6f' for p in platforms)
result=dict(sourceRoom=room['id'],sourceName=room['sourceName'],spawn=dict(x=224,y=102),boxes=boxes,flowers=[],platforms=platforms,maps=maps,platformPrefab=audit['platformPrefab'],supportAuditSha256=sha(support),scope='Original static collision plus six RuleTile-generated one-way supports and hidden wall; checkpoint is not implemented; camera area is not safety classification')
(root/'Migration/Mountain/s3-secret-rest-room.json').write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print('boxes',len(boxes),'solid cells',sum(m['cellCount'] for m in maps),'oneways',len(platforms))
print('near secret', [b for b in boxes if b['x']+b['w']/2>222 and b['x']-b['w']/2<240 and 94<b['y']<109])
