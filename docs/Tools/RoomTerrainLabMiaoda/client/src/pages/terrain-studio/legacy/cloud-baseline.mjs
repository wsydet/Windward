// The published baseline is already available when a draft opens. Save only edited rooms
// from that exact snapshot; older drafts retain their complete room payloads.
export function changedDraftRooms(store,baseline,baseSnapshot){
 const rows=Object.values(store.rooms);
 if(baseSnapshot&&baseSnapshot!==baseline.snapshotId)return rows;
 return rows.filter(row=>JSON.stringify(row.patch)!==JSON.stringify(baseline.rooms[row.roomId]?.patch));
}
