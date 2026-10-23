"""Instance-level evidence coverage. Scene placement never implies accepted launch."""
import json,re,hashlib
from pathlib import Path
root=Path(__file__).resolve().parents[1]
rooms=[json.loads(p.read_text(encoding='utf-8-sig')) for p in (root/'Migration/Mountain').glob('s3-dandelion-room-*.json')]
rooms.append(json.loads((root/'Migration/Mountain/s3-dandelion-original-room.json').read_text()))
accepted={}
for p in sorted((root/'docs/implementation/evidence').glob('s3-mushroom-*.txt')):
    if not re.fullmatch(r's3-mushroom-\d{8}-\d{6}\.txt',p.name): continue
    text=p.read_text(encoding='utf-8-sig')
    if 'CLEANUP COMPLETE=True' not in text: continue
    for chunk in text.split('CASE BEGIN ')[1:]:
        name=chunk.splitlines()[0]
        if 'CASE PASS '+name not in chunk: continue
        for identity in re.findall(r'accepted=(forest/\d+/dandelion-\d+)',chunk):
            accepted[identity]={'case':name,'report':p.name}
        if name=='dandelion-original-room':
            for room in rooms:
                if room['sourceRoom']=='forest/1778836078':
                    for f in room['flowers']: accepted[f['id']]={'case':name,'report':p.name}
items=[]
for room in rooms:
    for flower in room['flowers']:
        pos=flower['position']; x,y=pos['x'],pos['y']+2.5
        blocked=[b for b in room['boxes'] if abs(b['x']-x)<b['w']/2+.5 and abs(b['y']-y)<b['h']/2+1]
        neighbors=[f['id'] for f in room['flowers'] if f!=flower and abs(f['position']['x']-x)<1.5 and abs(f['position']['y']-y)<2]
        items.append(dict(id=flower['id'],room=room['sourceRoom'],position=pos,
            placed=True,acceptedEvidence=accepted.get(flower['id']),
            diagnosticAboveTerrainOverlap=blocked,nearbyFlowers=neighbors,
            note='AABB screening only; unresolved entries need collision-free approach and real callback, not relocation.'))
result=dict(instances=len(items),withAcceptedEvidence=sum(i['acceptedEvidence'] is not None for i in items),items=items,
            scope='Unique source instances, not test labels. No full-route or S3 signoff.')
(root/'Migration/Mountain/s3-dandelion-instance-coverage.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(result['withAcceptedEvidence'], '/',result['instances'])
