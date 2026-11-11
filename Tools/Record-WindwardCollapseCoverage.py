"""Record source-instance coverage, never equate saved prefab checks with route acceptance."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import json,hashlib
root=Path(__file__).resolve().parents[1]
data=json.loads((root/'Migration/Mountain/s3-collapse-collection.json').read_text(encoding='utf-8-sig'))
records=[]
groups={
 '84070461':('20261021-055636','WindwardCrossroadCompleteGeometry',False),
 '755032477':('20261021-055636','WindwardCrossroadCompleteGeometry',False),
 '177000620':('20261021-075604','WindwardCollapseFlying',False),
 '880314573':('20261021-080304','WindwardCollapseBounce',False),
 '510565179':('20261021-081301','WindwardCollapseBrokenRoad',True),
 '1550652704':('20261021-081301','WindwardCollapseBrokenRoad',True),
 '1517040715414756448':('20261021-081301','WindwardCollapseBrokenRoad',True),
 '89930769':('20261021-081511','WindwardCollapsePlatformless',True),
 '1055567370':('20261021-081511','WindwardCollapsePlatformless',True),
 '578296993':('20261021-083205','WindwardCollapseRoomforest_828152402',True),
 '106561083':('20261021-083205','WindwardCollapseRoomforest_754588450',True),
 '294689761':('20261021-084028','WindwardCollapseRoomforest_754588450',True),
 '1547821031':('20261021-082617','WindwardCollapseRoomforest_1399359012',True),
 '146416902':('20261021-082617','WindwardCollapseRoomsummit_116232857',True),
 '1928488932':('20261021-082617','WindwardCollapseRoomsummit_845093209',True),
}
for item in data['items']:
    key=item['id'].split('/')[1]
    prefab='Assets/Game/Development/Windward/CollapseSources/'+item['id'].replace('/','_')+'.prefab'
    assert (root/prefab).exists()
    r=dict(id=item['id'],room=item['room'],roomName=item['roomName'],prefab=prefab,prefabSha256=hashlib.sha256((root/prefab).read_bytes()).hexdigest(),savedBindingsAudit='docs/implementation/evidence/collapse-collection-saved-audit.txt',newCollectionPrefabRuntimeExercised=False,sourceInstanceLocalRouteEvidence=None,fullOriginalRoomAccepted=False)
    if key in groups:
        run,scene,exercised=groups[key];report='docs/implementation/evidence/s3-mushroom-'+run+'.txt';assert (root/report).exists()
        assert (root/('Assets/Game/Development/Windward/'+scene+'.unity')).exists()
        r.update(sourceInstanceLocalRouteEvidence=report,evidenceSceneName=scene,newCollectionPrefabRuntimeExercised=exercised)
    if key in ('106561083','294689761'):
        chain='docs/implementation/evidence/s3-mushroom-20261021-085108.txt'
        assert 'CASE PASS collapse-sticker-chain' in (root/chain).read_text(encoding='utf-8-sig')
        r['continuousPairRouteEvidence']=chain
    if key=='1547821031':
        combo='docs/implementation/evidence/s3-mushroom-20261021-085942.txt'
        assert 'CASE PASS collapse-between-combo' in (root/combo).read_text(encoding='utf-8-sig')
        r['mushroomDandelionWaveCombinationEvidence']=combo
    records.append(r)
out=dict(scope='Source instance evidence across independent candidates. New collection prefabs of previously tested four instances are not retroactively runtime accepted. Mixed reports only support their named passing cases.',prefabCount=len(records),sourceInstancesWithLocalRouteEvidence=len(groups),newCollectionPrefabsRuntimeExercised=sum(r['newCollectionPrefabRuntimeExercised'] for r in records),sourceInstancesAwaitingRoomRuntimeEvidence=len(records)-len(groups),S3Accepted=False,P01P04Closed=False,instances=records)
(root/'Migration/Mountain/s3-collapse-instance-coverage.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print({k:v for k,v in out.items() if k not in ('scope','instances')})
