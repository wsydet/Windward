// Whole-room actions operate on a patch only. Scene objects and storage are untouched.
export function restoreRoomPatch(baseline){return structuredClone(baseline)}
export function copyOriginalLayout(room,patch,newId){
 if(!room.original?.items?.length)throw Error('本房没有可复制的原版布局');
 const next=structuredClone(patch),current=room.current.items;
 next.changes={};next.added=[];delete next.terrainRuleCells;
 for(const i of current){
  if(i.role==='reference')continue;
  if(i.role==='mechanism'){const original=room.original.items.find(v=>v.id===i.id);if(original)next.changes[i.id]={dx:original.x-i.x,dy:original.y-i.y};}else if(i.role==='pickup'){
   const original=room.original.items.find(v=>v.pickupBinding?.pickupId===i.pickupBinding?.pickupId&&v.role==='pickup');
   if(!original)throw Error('原版缺少对应拾取物，已取消整房复制');
   next.changes[i.id]={dx:original.x-i.x,dy:original.y-i.y};
  }else next.changes[i.id]={deleted:true};
 }
 for(const i of room.original.items){
  if(['reference','pickup','protection','mechanism'].includes(i.role)||i.derivedPort)continue;
  const item=structuredClone(i);item.id='new:'+newId();delete item.object;delete item.unityRuleAsset;delete item.terrainGroup;delete item.terrainMask;delete item.ruleSourceTile;delete item.terrainFill;
  item.copySource={roomId:room.id,version:'original',itemId:i.id,fingerprint:room.original.fingerprint};
  next.added.push(item);
 }
 // Frame, ports and fall-death remain the current editing configuration.
 // Exact source coordinates preserve the visible left layout, including staging outside the frame.
 next.whiteFrame=false;
 return next;
}
