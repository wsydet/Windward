import {validateSafetyWalls} from './safety-walls.mjs';
import {applyMechanismAuthoring} from './mechanism-authoring.mjs';
import {applyCanonical,validateCanonical} from './canonical-art.mjs';
import {applyLayeredDecorations,validateLayeredPatch} from './layered-decorations.mjs';
import{validateMechanismEdits,isEmptySecretWall}from'./mechanisms.mjs';
import{validateFallDeath}from'./fall-death.mjs';
import{normalizeHazards,validateHazards}from'./hazards.mjs';
export{configureHazards}from'./hazards.mjs';
import{validatePickupEdits}from'./pickups.mjs';
import{normalizeDecorations}from'./decorations.mjs';
export{configureDecorations}from'./decorations.mjs';
export{configureTerrainRules}from'./terrain-rules.mjs';
import{applyTerrainRules,validateTerrainPatch}from'./terrain-rules.mjs';
import{validateShape,validateWorldFrame,shapedRoom,portFits}from'./shape.mjs';
import{effectivePorts,applyPortCuts,validatePorts,roomWhiteFrame,gridSnap,portGroups}from'./editing.mjs';
export const blank=()=>({changes:{},added:[],notes:''});
export const overlap=(a,b)=>a.x<b.x+b.w-1e-6&&a.x+a.w>b.x+1e-6&&a.y<b.y+b.h-1e-6&&a.y+a.h>b.y+1e-6;
function materializeBase(room,patch){let items=room.current.items.filter(i=>!patch.changes[i.id]?.deleted&&(i.protectionKind!==1||roomWhiteFrame(room,patch))).map(i=>{let c=patch.changes[i.id];return c?{...i,x:i.x+(c.dx||0),y:i.y+(c.dy||0)}:i}).concat(patch.added);items=normalizeHazards(room,normalizeDecorations(room,items));if(patch.roomShape&&roomWhiteFrame(room,patch)){items=items.filter(i=>i.protectionKind!==1);let w=room.frame[2],h=room.frame[3];for(let [n,r]of [{x:0,y:0,w:1,h},{x:w-1,y:0,w:1,h},{x:1,y:0,w:w-2,h:1},{x:1,y:h-2,w:w-2,h:2}].entries())items.push({id:'shape-wall:'+n,...r,layer:'generated',role:'protection',protectionKind:1,sprite:-1,tile:-1,visible:true,order:5,derivedPort:true});return applyCanonical(room,applyLayeredDecorations(room,applyTerrainRules(room,patch,applyPortCuts(room,items,{...patch,portEdits:portGroups(room,patch)}))))}return applyCanonical(room,applyLayeredDecorations(room,applyTerrainRules(room,patch,applyPortCuts(room,items,patch))))}
export function move(patch,ids,dx,dy){let p=structuredClone(patch);for(let id of ids){let a=p.added.find(i=>i.id===id);if(a){a.x+=dx;a.y+=dy}else{let c=p.changes[id]??={};c.dx=(c.dx||0)+dx;c.dy=(c.dy||0)+dy;if(Math.abs(c.dx)<1e-8&&Math.abs(c.dy)<1e-8&&!c.deleted)delete p.changes[id]}}return p}
export function erase(patch,ids){let p=structuredClone(patch);p.added=p.added.filter(i=>!ids.has(i.id));for(let id of ids)if(!id.startsWith('new:'))p.changes[id]={...p.changes[id],deleted:true};return p}
export function bounds(items){if(!items.length)return null;let x=Math.min(...items.map(i=>i.x)),y=Math.min(...items.map(i=>i.y));return{x,y,w:Math.max(...items.map(i=>i.x+i.w))-x,h:Math.max(...items.map(i=>i.y+i.h))-y}}
export function validatePatch(room,p){if(!p||typeof p!=='object'||!p.changes||typeof p.changes!=='object'||!Array.isArray(p.added))throw Error('草稿结构不正确');if(p.whiteFrame!==undefined&&typeof p.whiteFrame!=='boolean')throw Error('白框配置无效');let known=new Map(room.current.items.map(i=>[i.id,i]));for(let [id,c] of Object.entries(p.changes)){if(!known.has(id))throw Error('草稿引用未知地块');if(known.get(id).role==='reference')throw Error('草稿不能修改锁定参考');if(!c||[c.dx??0,c.dy??0].some(v=>typeof v!=='number'||!Number.isFinite(v)||Math.abs(v)>10000))throw Error('移动坐标无效')}let seen=new Set();for(let i of p.added){if(!i.id?.startsWith('new:')||seen.has(i.id)||![i.x,i.y,i.w,i.h].every(Number.isFinite)||i.w<=0||i.h<=0||i.w>100||i.h>100||!['terrain','collision','protection','decoration','platform','hazard','mechanism','safety-wall'].includes(i.role))throw Error('新增地块无效');seen.add(i.id)}if(p.added.length>30000)throw Error('新增地块数量超限');validateSafetyWalls(room,p);validateMechanismEdits(room,p);validateHazards(room,p);validatePickupEdits(room,p);validateTerrainPatch(p);validateLayeredPatch(room,p);validateCanonical(room,p);validateShape(p.roomShape);validateWorldFrame(p.worldFrame,p.roomShape?.size??room.size);validateFallDeath(shapedRoom(room,p),p);validatePorts(shapedRoom(room,p),p.roomShape?p.portEdits?.filter(x=>portFits(shapedRoom(room,p),x)):p.portEdits);return structuredClone(p)}

export function alignToGrid(room,patch,ids,step){let p=structuredClone(patch),seen=new Set();for(let i of materialize(room,patch)){if(!ids.has(i.id)||seen.has(i.id)||i.role==='reference'||i.derivedPort)continue;seen.add(i.id);let dx=gridSnap(i.x,step)-i.x,dy=gridSnap(i.y,step)-i.y;if(dx||dy)p=move(p,new Set([i.id]),dx,dy)}return p}

export function materialize(room,patch){return applyMechanismAuthoring(room,patch,materializeBase(room,patch)).filter(i=>!isEmptySecretWall(i));}
