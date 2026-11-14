import {shapedRoom} from './shape.mjs';
import{validatePatch}from'./core.mjs';
import{gridSnap}from'./editing.mjs';
export const CONTENT_GRID_REVISION='integer-content-grid-20261102-r1';
const roles=new Set(['terrain','collision','decoration']);
const cellKey=i=>i.cell?.join(':')??(i.copySource?.itemId?.match(/^[^:]+:(-?\d+):(-?\d+):(-?\d+)$/)?.slice(1).join(':'));
export function rawItems(room,patch){return room.current.items.filter(i=>!patch.changes[i.id]?.deleted).map(i=>({...i,x:i.x+(patch.changes[i.id]?.dx??0),y:i.y+(patch.changes[i.id]?.dy??0)})).concat(patch.added)}
export function calibrateRoom(room,patch){
 if(patch.contentGridRevision===CONTENT_GRID_REVISION)return structuredClone(patch);
 let result=structuredClone(patch),items=rawItems(room,patch),owners=new Map(),moved=0,paired=0,nonUnit=0,maxShift=0;
 for(let i of items.filter(i=>i.role==='terrain'&&cellKey(i))){let key=cellKey(i);if(!owners.has(key))owners.set(key,[]);owners.get(key).push(i)}
 for(let i of items){if(!roles.has(i.role)||i.derivedPort)continue;
  let x=gridSnap(i.x),y=gridSnap(i.y),owner;
  if(i.role==='collision'&&cellKey(i)){
   owner=(owners.get(cellKey(i))??[]).map(v=>({v,d:Math.hypot(v.x-i.x,v.y-i.y)})).filter(v=>v.d<=2).sort((a,b)=>a.d-b.d||b.v.order-a.v.order)[0]?.v;
   if(owner){x=gridSnap(owner.x);y=gridSnap(owner.y);paired++}
  }
  let dx=x-i.x,dy=y-i.y;if(i.w!==1||i.h!==1)nonUnit++;if(!dx&&!dy)continue;moved++;maxShift=Math.max(maxShift,Math.hypot(dx,dy));
  let added=result.added.find(v=>v.id===i.id);
  if(added){added.x=x;added.y=y}else{let c=result.changes[i.id]??={};c.dx=Number(((c.dx??0)+dx).toFixed(8));c.dy=Number(((c.dy??0)+dy).toFixed(8));if(!c.dx&&!c.dy&&!c.deleted)delete result.changes[i.id]}
 }
 result.contentGridRevision=CONTENT_GRID_REVISION;
 result.contentGridAudit={moved,pairedCollision:paired,nonUnitSizesPreserved:nonUnit,maxShift:Number(maxShift.toFixed(5)),referenceUnchanged:true};
 return result;
}
export function calibrateStore(data,store){let next=structuredClone(store);for(let room of data.rooms){let old=next.rooms[room.id];if(old?.sourceFingerprint&&old.sourceFingerprint!==room.current.fingerprint)throw Error('草稿来源不匹配，已停止校准：'+room.name);if(old)validatePatch(room,old.patch);let patch=calibrateRoom(room,old?.patch??{changes:{},added:[],notes:''});next.rooms[room.id]={...old,roomId:room.id,name:room.name,scene:room.scene,sourceFingerprint:room.current.fingerprint,originalFingerprint:room.original.fingerprint,frame:shapedRoom(room,patch).frame,patch}}next.contentGridRevision=CONTENT_GRID_REVISION;return next}
