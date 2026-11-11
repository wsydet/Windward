"""Join live Unity source evidence. This does not partition or rewrite Unity scenes.

Room IDs are reserved from camera keys, never from order or old room count.
Spatial contacts are review candidates, never inferred routes or difficulty grades.
"""
import gzip
import hashlib
import itertools
import json
import re
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'docs/implementation/evidence/stage2-camera-rooms-20261028'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def dump(name, value):
    (OUT / name).write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')


def contains(box, p):
    return all(box['min'][a] <= p[a] <= box['max'][a] for a in 'xy')


def intersects(a, b):
    return all(a['min'][k] <= b['max'][k] and b['min'][k] <= a['max'][k] for k in 'xy')


def room_id(chapter, key):
    return 'wwr-' + chapter + '-' + hashlib.sha256(key.encode()).hexdigest()[:16]


raw_path = OUT / 'live-source-inventory.json'
live = read(raw_path) if raw_path.exists() else json.loads(gzip.decompress((OUT / 'live-source-inventory.json.gz').read_bytes()))
source = read(ROOT / 'Migration/Mountain/camera-checkpoint-regions.json')
catalog = read(ROOT / 'Migration/Mountain/room-reconstruction-catalog.json')
old_rooms = {r['id']: r for r in catalog['rooms']}
source_maps = {m['id']: dict(m, oldBlockId=r['id']) for r in catalog['rooms'] for m in r['maps']}
secret_map_sources = {o['id']: o for o in catalog['objects'] if o['kind']=='secret-wall'}
source_cameras = {r['id']: r for r in source['regions'] if r['kind'] == 'camera'}
rooms, exclusions, summaries, dependencies, maps, compatibility, spatial, chapters = [], [], [], [], [], [], [], []

for chapter in live['chapters']:
    cid = chapter['id']
    eligible = [c for c in chapter['cameras'] if c['active'] and any(b['enabled'] and b['isTrigger'] for b in c['colliders'])]
    assert len({c['cameraKey'] for c in eligible}) == len(eligible), 'Multiple active triggers sharing camera: review identity first'
    by_old = {}
    for camera in eligible:
        key = camera['cameraKey']
        camera['roomId'] = room_id(cid, key)
        camera['oldBlockId'] = '/'.join(camera['sourceId'].split('/')[:2])
        by_old.setdefault(camera['oldBlockId'], []).append(camera)
    def contacts(position):
        return [c['roomId'] for c in eligible if any(contains(b['world'], position) for b in c['colliders'] if b['enabled'])]
    def source_group(path):
        for oid in old_rooms:
            if oid + '/' in path:
                return oid
        return None
    def ref_owner(path):
        group = source_group(path or '')
        return [c['roomId'] for c in by_old.get(group, [])] or ['chapter-host-or-unresolved']
    for camera in chapter['cameras']:
        src = source_cameras[camera['sourceId']]
        assert camera['active'] == bool(src['activeInHierarchy'] and src['scriptEnabled'])
        if camera not in eligible:
            exclusions.append(dict(chapter=cid, sourceId=camera['sourceId'], reason='Disabled trigger; shares registered camera; no independent playable segment inferred', active=camera['active'], cameraKey=camera['cameraKey'], aliasesRoomIds=[c['roomId'] for c in eligible if c['cameraKey'] == camera['cameraKey']]))
            continue
        oid = camera['oldBlockId']
        old = old_rooms[oid]
        objs = [o for o in catalog['objects'] if o['levelId'] == cid and o['activeInHierarchy'] and any(contains(b['world'], o['position']) for b in camera['colliders'] if b['enabled'])]
        checkpoints = [c for c in chapter['checkpoints'] if camera['roomId'] in contacts(c['position'])]
        rooms.append(dict(roomId=camera['roomId'], status='reserved-source-segment-candidate', chapter=cid, legacyLevelId=cid, oldBlockId=oid, oldBlockName=old['sourceName'], sourceTriggerId=camera['sourceId'], cameraKey=camera['cameraKey'], source=src['source'], sourceCamera=src['camera'], liveTriggerGlobalId=camera['key'], liveCameraGlobalId=camera['camera'], sourceScene=chapter['scenePath'], sourceSceneGuid=chapter['sceneGuid'], independentScenePath=None, follow=camera['follow'], cameraPosition=camera['cameraPosition'], triggerBoxes=camera['colliders'], playableBoundary=None, boundaryStatus='Trigger boxes are detection geometry only. Persistent camera ownership in gaps and cross-boundary dependencies require route evidence.', checkpoints=checkpoints, challengeEvidence=dict(sourceObjects=[dict(id=o['id'],kind=o['kind'],position=o['position'],oldBlock=o['roomId']) for o in objs], presenceByKind=dict(Counter(o['kind'] for o in objs)), scale=None, grade=None, requiredActions=None, consecutiveOperations=None, failureCost=None, status='Raw per-segment mechanism and recovery facts collected; no grade inferred'), outgoing=[], incoming=[], routeStatus='Pending actual route and branch/return verification'))
    for cp in chapter['checkpoints']:
        compatibility.append(dict(kind='checkpoint', legacyLevelId=cid, legacyId=cp['id'], recoveryPosition=cp['position'], candidateRoomIds=contacts(cp['position']), status='Preserve ID and chapter LevelId; no runtime migration installed', snapshotScene=Path(chapter['scenePath']).stem))
    for m in chapter['maps']:
        group = source_group(m['path'])
        hits = Counter()
        outside = 0
        for cell in m['cells']:
            found = contacts(cell['world'])
            if not found:
                outside += 1
            hits.update(found)
        root_source_id = m['path'].split('[')[0]
        secret_source = secret_map_sources.get(root_source_id)
        source_map = source_maps.get(secret_source['associatedTilemapId'] if secret_source else root_source_id)
        if source_map:
            group = source_map['oldBlockId']
        maps.append(dict(chapter=cid, key=m['key'], path=m['path'], sourceGroup=group, sourceMapPacket=source_map, secretSourceObject=secret_source, sourceGroupCandidateRooms=[c['roomId'] for c in by_old.get(group,[])], mapCellCount=len(m['cells']), active=m['active'], anchor=m['anchor'], grid=m['grid'], transform=dict(position=m['position'],rotation=m['rotation'],scale=m['scale']), occupiedCellOriginsInTriggers=dict(hits), originsOutsideEveryTrigger=outside, contentOwnership='Unassigned; contacts are audit evidence, not clipping instructions', contentHash=hashlib.sha256(json.dumps(m['cells'],sort_keys=True,separators=(',',':')).encode()).hexdigest()))
    for b in chapter['behaviors']:
        owners = ref_owner(b['path'])
        for ref in b['refs']:
            if ref['scene'] != chapter['scenePath']:
                continue
            targets = ref_owner(ref['path'])
            if owners != targets or 'chapter-host-or-unresolved' in owners:
                dependencies.append(dict(chapter=cid, component=b['key'],type=b['type'],path=b['path'],candidateOwners=owners,field=ref['field'],target=ref['target'],targetPath=ref['path'],candidateTargetOwners=targets,status='Explicit shared host or cross-content binding contract required; do not duplicate owners'))
        if '_pickupId' in b['strings']:
            compatibility.append(dict(kind='pickup',legacyLevelId=cid,legacyId=b['strings']['_pickupId'],candidateRoomIds=contacts(b['position']),status='Preserve world pickup identity and catalog mapping; no reward clone',position=b['position']))
    for a,b in itertools.combinations(eligible,2):
        ba,bb=a['colliders'][0]['world'],b['colliders'][0]['world']
        dx=max(ba['min']['x']-bb['max']['x'],bb['min']['x']-ba['max']['x'],0)
        dy=max(ba['min']['y']-bb['max']['y'],bb['min']['y']-ba['max']['y'],0)
        if (dx==0 and dy<=16) or (dy==0 and dx<=16):
            spatial.append(dict(a=a['roomId'],b=b['roomId'],chapter=cid,gapX=dx,gapY=dy,status='Spatial review pair only; direction, traversability and branch role unknown'))
    chapters.append(dict(chapter=cid,legacyScene=chapter['scenePath'],legacySceneGuid=chapter['sceneGuid'],scheme=chapter['scheme'],legacyNext=chapter['next'],entry=chapter['entry'],entryCandidates=contacts(chapter['entry']),roomIds=[c['roomId'] for c in eligible],graphStatus='Incomplete; do not treat array order as route',hostOwnership=dict(player='one chapter host',scope='one official session host',camera='one camera manager plus source registrations',bgm='one chapter presentation owner',progress='legacy chapter LevelId until explicit compatibility is implemented',worldReset='requires complete cross-content participant membership')))
    summaries.append(dict(chapter=cid,triggerObjects=len(chapter['cameras']),enabledDistinctCameraCandidates=len(eligible),disabled=len(chapter['cameras'])-len(eligible),followSegments=sum(c['follow'] for c in eligible),maps=len(chapter['maps']),cells=sum(len(m['cells']) for m in chapter['maps']),checkpoints=len(chapter['checkpoints']),confirmedRoomSceneCount=0))

probe_path=OUT/'source-boundary-probe.json'
if probe_path.exists():
    probe=read(probe_path)
    by_source={r['sourceTriggerId']:r for r in rooms}
    previous=None
    for frame in probe['frames']:
        current=frame['current']
        if current and previous and current!=previous:
            a,b=by_source[previous],by_source[current]
            edge=dict(fromRoomId=a['roomId'],toRoomId=b['roomId'],kind='observed-original-unsplit-scene',evidence='source-boundary-probe.json',frame=frame['frame'],x=frame['x'],y=frame['y'],independentSceneVerified=False)
            a['outgoing'].append(edge);b['incoming'].append(edge)
        if current:previous=current

draft_path=OUT/'content-drafts.json'
drafts=read(draft_path) if draft_path.exists() else []
for draft in drafts:
    room=next(r for r in rooms if r['oldBlockId']+'/'==draft['sourceBlock'])
    room['contentDraftScenePath']=draft['destination']
    room['contentDraftSceneGuid']=draft['sceneGuid']
    room['contentDraftStatus']=draft['status']
    room['trialBlockers']=draft['diagnostics']
    room['challengeEvidence']['observedBoundaryActions']={
        'scope':'Original unsplit prologue A/B only',
        'walkAttempt':'Blocked at x=19.4800072 before camera switch; no traversal pass',
        'successAttempt':'Ordinary jump plus right movement, settle in B, then left movement back to A',
        'failureCost':'Checkpoint changed to B while camera was still A during walking attempt; room-local checkpoint ownership needs explicit review',
        'evidence':['probe-attempt2-walk-blocked.json','source-boundary-probe.json'],
        'grade':None,
    }

dump('segment-candidates.json',dict(schema=1,scope='Reserved candidate identities only, not final room count or runtime scene descriptors',summary=summaries,rooms=rooms,excludedTriggers=exclusions))
dump('chapter-source-mapping.json',chapters)
dump('map-ownership-review.json',maps)
dump('cross-content-references.json',dependencies)
dump('legacy-identity-mapping.json',compatibility)
dump('spatial-review-pairs.json',spatial)
dump('old-block-segment-mapping.json',[dict(oldBlockId=oid,name=r['sourceName'],groupKind=r['groupKind'],cameraCandidates=[x['roomId'] for x in rooms if x['oldBlockId']==oid],sourceCameraIds=r['cameraIds'],status='Source grouping only; no content partition inferred') for oid,r in old_rooms.items()])
dump('summary.json',dict(chapters=summaries,reservedCandidateIds=len(rooms),finalRoomCount=None,contentDrafts=len(drafts),sourceMaps=len(maps),cells=sum(x['mapCellCount'] for x in maps),hostOrUnresolvedReferenceRecords=len(dependencies),legacyCheckpoints=sum(x['kind']=='checkpoint' for x in compatibility),legacyPickups=sum(x['kind']=='pickup' for x in compatibility),sourceGroupsWithMultipleActiveCameraCandidates=[oid for oid in old_rooms if sum(r['oldBlockId']==oid for r in rooms)>1],mapsWithOriginsInMultipleTriggers=sum(len(x['occupiedCellOriginsInTriggers'])>1 for x in maps),mapsWithOriginsOutsideTriggers=sum(x['originsOutsideEveryTrigger']>0 for x in maps),sourceProbeRecorded=probe_path.exists()))
table=['# 镜头段候选登记（非最终小关清单）','','ID依据源cameraKey的SHA256前16位保留，和排序无关。独立内容草稿只有A/B两份；其余未拆分。难度等级均未定，逐段原始机关/检查点依据见segment-candidates.json。','','| 预留roomId | 章节／旧块 | 原显示名（仅来源） | 镜头 | 内容状态 |','| --- | --- | --- | --- | --- |']
for r in rooms:
    table.append('| '+r['roomId']+' | '+r['oldBlockId']+' | '+r['oldBlockName']+' | '+('跟随' if r['follow'] else '固定')+' | '+('不完整内容草稿；正式试玩被阻止' if r.get('contentDraftScenePath') else '未拆分，待路线与边界核对')+' |')
(OUT/'segment-register.md').write_text('\n'.join(table)+'\n',encoding='utf-8')
if raw_path.exists():
    (OUT/'live-source-inventory.json.gz').write_bytes(gzip.compress(raw_path.read_bytes(),mtime=0))
    raw_path.unlink()
print(json.dumps(read(OUT/'summary.json'),ensure_ascii=False))
