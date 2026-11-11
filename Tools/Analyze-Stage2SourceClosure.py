"""Complete source provenance and boundary-review evidence without generating room scenes."""
from collections import Counter
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
OLD=ROOT/'docs/implementation/evidence/stage2-camera-rooms-20261028'
R2=ROOT/'docs/implementation/evidence/stage2-camera-rooms-r2-20261028'
OUT=ROOT/'docs/implementation/evidence/stage2-camera-rooms-r3-20261028'


def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def dump(name,value):(OUT/name).write_text(json.dumps(value,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')


planpath=ROOT/'Migration/Mountain/s4-formal-assembly-plan.json'
plan=read(planpath)
roots=read(R2/'live-root-inventory.json')
review=read(R2/'root-ownership-review.json')
review_by_id={r['sourceGlobalId']:r for r in review}
rooms=read(OLD/'segment-candidates.json')['rooms']
source_indices={key:{r['checkpointId'] if key=='checkpoints' else r['id']:r for r in plan[key]} for key in ['maps','mechanisms','supports','hazards','checkpoints']}
source_indices['pickups']={r['id']:r for r in read(ROOT/'Migration/Mountain/room-reconstruction-catalog.json')['objects'] if r['kind']=='sticker-pickup'}
provenance=[]
hazards=[]
for chapter in roots:
    for root in chapter['roots']:
        name=root['name']
        normalized=name.removeprefix('WindwardPickup.')
        matches=[dict(kind=kind,id=normalized,plan='Migration/Mountain/s4-formal-assembly-plan.json' if kind!='pickups' else 'Migration/Mountain/room-reconstruction-catalog.json') for kind,index in source_indices.items() if normalized in index]
        r=review_by_id[root['key']]
        status='explicit-source-record' if matches else 'project-shared-host-role' if r['review']=='shared-host-role-declared' else 'unresolved-source'
        provenance.append(dict(chapter=chapter['id'],sourceScene=chapter['scenePath'],sourceRoot=name,sourceGlobalId=root['key'],status=status,sourceMatches=matches,ownershipReview=r['review'],proposedOwner=r['proposedOwner'],provenanceIsNotOwnershipAcceptance=True))
        if normalized in source_indices['hazards']:
            source=source_indices['hazards'][normalized]
            collider=next(c for c in root['colliders'] if c['type']=='UnityEngine.BoxCollider2D')
            expected=source['worldAabb']
            exact=all(abs(collider[side][i]-expected[side][axis])<.0001 for side in ['min','max'] for i,axis in enumerate('xy'))
            relations=[]
            for room in rooms:
                if room['chapter']!=chapter['id']:continue
                # Keep horizontal projection and full 2D overlap separate. Neither assigns an owner.
                box=room['triggerBoxes'][0]['world']
                xoverlap=max(0,min(collider['max'][0],box['max']['x'])-max(collider['min'][0],box['min']['x']))
                yoverlap=max(0,min(collider['max'][1],box['max']['y'])-max(collider['min'][1],box['min']['y']))
                if xoverlap>0:
                    relations.append(dict(roomId=room['roomId'],sourceBlock=room['oldBlockId'],overlapX=xoverlap,overlapY=yoverlap,areaOverlap=xoverlap>0 and yoverlap>0,meaning='Geometric review evidence only; below-camera death strips remain content even without trigger overlap.'))
            hazards.append(dict(chapter=chapter['id'],id=normalized,source=source['source'],sourceAabb=expected,currentCollider=collider,sourceBoundsMatch=exact,activeMatches=source['activeInHierarchy']==root['activeSelf'] and source['enabled']==collider['active'],candidateRelations=relations,ownershipReview=r['review'],acceptedOwner=r['proposedOwner'] if r['review']=='reviewed-and-retained-in-A-B-draft' else None))

dump('root-source-closure.json',provenance)
dump('hazard-boundary-review.json',hazards)
summary=dict(sourceRoots=len(provenance),uniqueRootIds=len({r['sourceGlobalId'] for r in provenance}),provenanceStatus=dict(Counter(r['status'] for r in provenance)),hazards=len(hazards),hazardBoundsMatchingSource=sum(h['sourceBoundsMatch'] for h in hazards),hazardsActiveMatchingSource=sum(h['activeMatches'] for h in hazards),hazardsWithReviewedOwners=sum(h['acceptedOwner'] is not None for h in hazards),finalPlayableBoundariesAccepted=False,finalRoomCount=None,sourcePlanSha256=hashlib.sha256(planpath.read_bytes()).hexdigest())
assert summary['sourceRoots']==summary['uniqueRootIds']
assert not [r for r in provenance if r['status']=='unresolved-source']
assert summary['hazardBoundsMatchingSource']==summary['hazards']
dump('source-closure-summary.json',summary)
print(json.dumps(summary,ensure_ascii=False))
