import {shapedRoom} from './shape.mjs';
import {effectivePorts,portRect} from './editing.mjs';

export const SAFETY_TYPE='transparent-safety-wall';
export const SAFETY_LAYER='transparent-safety-wall';
export const isSafetyWall=i=>i?.terrainType===SAFETY_TYPE;
export function installSafetyLayers(data){
  for(const room of data.rooms)if(!room.current.layers.some(l=>l.id===SAFETY_LAYER))room.current.layers.push({id:SAFETY_LAYER,name:'透明安全墙',role:'safety-wall',visible:true,order:900000,virtualEditorLayer:true});
  return data;
}
function intersects(a,b){return a.x<b.x+b.w-1e-6&&a.x+a.w>b.x+1e-6&&a.y<b.y+b.h-1e-6&&a.y+a.h>b.y+1e-6;}
export function safetyCellAllowed(room,patch,x,y){
  const r=shapedRoom(room,patch),w=r.frame[2],h=r.frame[3];
  if(!Number.isInteger(x)||!Number.isInteger(y)||(x!==0&&x!==w-1)||y<0||y>=h)return false;
  return !effectivePorts(r,patch).some(p=>intersects({x,y,w:1,h:1},portRect(r,p)));
}
export function createSafetyWall(room,x,y,id){return{id:'new:'+id,roomId:room.id,terrainType:SAFETY_TYPE,terrainTypeVersion:1,layer:SAFETY_LAYER,role:'safety-wall',x,y,w:1,h:1,tile:-1,sprite:-1,visible:true,order:900000,gameVisible:false,collisionIntent:'solid',wallActions:false};}
export function paintSafetyWall(room,patch,items,x,y,newId,erase=false){
  if(!safetyCellAllowed(room,patch,x,y))throw Error('透明安全墙只能放在左右一格保护带，并须避开合法出入口');
  if(!erase&&items.some(i=>!isSafetyWall(i)&&(i.role==='collision'||i.bodyCollision||i.collisionIntent==='solid')&&intersects(i,{x,y,w:1,h:1})))throw Error('此格已有实体阻挡，无需重复铺设透明安全墙');
  const hit=new Set(items.filter(i=>isSafetyWall(i)&&i.x===x&&i.y===y).map(i=>i.id));
  const next=structuredClone(patch);next.added=next.added.filter(i=>!hit.has(i.id));
  for(const id of hit)if(!id.startsWith('new:'))next.changes[id]={...next.changes[id],deleted:true};
  if(!erase)next.added.push(createSafetyWall(room,x,y,newId()));
  return next;
}
export function validateSafetyWalls(room,patch){
  const raw=room.current.items.filter(i=>!patch.changes[i.id]?.deleted).map(i=>({...i,x:i.x+(patch.changes[i.id]?.dx??0),y:i.y+(patch.changes[i.id]?.dy??0)})).concat(patch.added);
  const occupied=new Set();
  for(const i of raw){
    if(i.terrainType!==undefined&&!isSafetyWall(i))throw Error('未知的显式地形类型');
    if(i.role==='safety-wall'&&!isSafetyWall(i))throw Error('透明安全墙缺少类型身份');
    if(!isSafetyWall(i))continue;
    if(i.terrainTypeVersion!==1||i.roomId!==room.id||i.layer!==SAFETY_LAYER||i.role!=='safety-wall'||i.w!==1||i.h!==1||i.tile!==-1||i.sprite!==-1||i.gameVisible!==false||i.collisionIntent!=='solid'||i.wallActions!==false||i.terrainGroup!==undefined||!safetyCellAllowed(room,patch,i.x,i.y))throw Error('透明安全墙类型、尺寸、房间归属或位置无效');
    const key=`${i.x},${i.y}`;if(occupied.has(key))throw Error('透明安全墙格子重复');occupied.add(key);
  }
}
export function safetyWallPlan(room,items,sourceSceneSha256){
  return{version:1,terrainType:SAFETY_TYPE,roomId:room.id,frame:[...room.frame],sourceSceneSha256,cells:items.filter(isSafetyWall).map(i=>[i.x,i.y]).sort((a,b)=>a[0]-b[0]||a[1]-b[1])};
}
export function drawSafetyWall(ctx,i,x,y,scale){
  ctx.save();ctx.fillStyle='rgba(107,201,245,.14)';ctx.fillRect(x,y,1,1);
  ctx.strokeStyle='#8edcff';ctx.lineWidth=1/scale;ctx.setLineDash([3/scale,2/scale]);ctx.strokeRect(x+.04,y+.04,.92,.92);ctx.setLineDash([]);
  ctx.beginPath();ctx.moveTo(x+.15,y+.75);ctx.lineTo(x+.75,y+.15);ctx.moveTo(x+.35,y+.85);ctx.lineTo(x+.85,y+.35);ctx.stroke();ctx.restore();
}
