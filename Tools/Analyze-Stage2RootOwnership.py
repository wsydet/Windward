"""Review manifest only. Does not create scenes or infer final playable boundaries."""
from collections import Counter
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
OLD=ROOT/'docs/implementation/evidence/stage2-camera-rooms-20261028'
OUT=ROOT/'docs/implementation/evidence/stage2-camera-rooms-r2-20261028'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def dump(name,value):
    (OUT/name).write_text(json.dumps(value,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')


chapters=read(OUT/'live-root-inventory.json')
rooms=read(OLD/'segment-candidates.json')['rooms']
maps=read(OLD/'map-ownership-review.json')
catalog=read(ROOT/'Migration/Mountain/room-reconstruction-catalog.json')
by_block={r['oldBlockId']:r['roomId'] for r in rooms}
source_maps={m['path'].split('[')[0]:m for m in maps}
source_objects={o['id']:o for o in catalog['objects']}
reviewed_hazards={r['sourceRoot']:r for r in read(OUT/'adjacent-drafts-metadata.json')}
records=[]
for chapter in chapters:
    cid=chapter['id']
    for root in chapter['roots']:
        name=root['name']
        map_prefixes=[key for key in source_maps if name.startswith(key+'/spawn-')]
        map_source_name=name if name in source_maps else max(map_prefixes,key=len) if map_prefixes else None
        owner=None
        basis=[]
        review='unresolved'
        if name in reviewed_hazards:
            owner=reviewed_hazards[name]['roomId']
            review='reviewed-and-retained-in-A-B-draft'
            basis=['Complete original underfloor hazard strip reviewed against source geometry; collider not clipped.']
        elif map_source_name:
            group=source_maps[map_source_name]['sourceGroup']
            owner=by_block.get(group)
            if owner:
                review='source-map-group-proposal'
                basis=['Explicit original map/secret-visual/generated-support provenance to '+str(group), 'Keep complete root and its Grid/Anchor/Prefab; contact across cameras does not split this root.']
            else:
                owner='chapter-shared-geometry:'+cid
                review='shared-source-grid-proposal'
                basis=['Original scene-root Grid is not a named camera segment; retain as shared geometry pending composition contract.']
        else:
            matching=[block for block in by_block if name.startswith(block+'/')]
            if matching:
                block=max(matching,key=len)
                owner=by_block[block]
                review='source-namespace-proposal'
                basis=['Source root namespace belongs to '+block, 'Namespace is provenance, not proof of playable boundary or cross-boundary mechanism ownership.']
            else:
                obj=source_objects.get(name.removeprefix('WindwardPickup.'))
                if obj and obj.get('roomId') in by_block:
                    owner=by_block[obj['roomId']]
                    review='legacy-spatial-assignment-needs-review'
                    basis=['Legacy reconstruction catalog associates object with '+obj['roomId'], 'May be based on spatial proximity; do not adopt automatically.']
        if owner is None:
            types={c['type'] for c in root['components']}
            if name in ['WindwardPlayer','WindwardSceneScope','WindwardCamera','WhiteboxLight','WindwardPlayerOccupancyPolicy','WindwardOriginalPresentation'] or 'Game.WindwardFlow.WindwardRegion' in types or 'Game.WindwardFlow.WindwardExit' in types:
                owner='chapter-host:'+cid
                review='shared-host-role-declared'
                basis=['Single chapter owner for player/lifecycle/cameras/presentation/regions/exit; preserve the exact source root and references.']
            else:
                owner='unresolved:'+cid
                review='unresolved-no-automatic-owner'
                basis=['No authoritative source-group assignment; retain source root until explicit ownership review.']
        records.append(dict(chapter=cid,sourceScene=chapter['scenePath'],sourceRoot=name,sourceGlobalId=root['key'],proposedOwner=owner,review=review,basis=basis,wholeRoot=True,clip=False,independentRuntimeVerified=False,componentTypes=dict(Counter(c['type'] for c in root['components'])),references=root['refs']))

by_name={(r['chapter'],r['sourceRoot']):r for r in records}
deps=[]
for record in records:
    for ref in record['references']:
        target=by_name[(record['chapter'],ref['targetRoot'])]
        if record['proposedOwner']!=target['proposedOwner']:
            deps.append(dict(chapter=record['chapter'],sourceRoot=record['sourceRoot'],sourceOwner=record['proposedOwner'],targetRoot=target['sourceRoot'],targetOwner=target['proposedOwner'],componentType=ref['type'],field=ref['field'],status='Proposed owners differ; reference must be rebound by a verified formal contract before moving roots across runtime scenes.'))
summary=dict(sourceRoots=len(records),uniqueGlobalIds=len({r['sourceGlobalId'] for r in records}),chapters={c['id']:len(c['roots']) for c in chapters},reviewCounts=dict(Counter(r['review'] for r in records)),proposedCrossOwnerReferences=len(deps),implementedRoomScenes=0,wholeRootManifestOnly=True)
assert summary['sourceRoots']==summary['uniqueGlobalIds']
dump('root-ownership-review.json',records)
dump('cross-owner-bindings-review.json',deps)
dump('root-ownership-summary.json',summary)
print(json.dumps(summary,ensure_ascii=False))
