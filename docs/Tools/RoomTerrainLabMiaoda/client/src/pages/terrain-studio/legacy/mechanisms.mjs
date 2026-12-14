import {installMechanismTemplates,validateMechanismAuthoring} from './mechanism-authoring.mjs';
export const isMechanism=i=>i?.role==='mechanism'&&!!i.mechanismBinding;
// Keep the source ID available for validating older drafts, even when there is nothing to draw or move.
export function isEmptySecretWall(item){
 const b=item.mechanismBinding;
 return b?.kind==='secret-wall' && b.emptyVisual===true && !item.mechanismParts?.length &&
   !item.mechanismVisual && item.sprite===-1 && Array.isArray(item.mechanismShapes) &&
   item.mechanismShapes.every(s=>!s.enabled || (Array.isArray(s.points) &&
     s.points.every(([x,y])=>x===s.points[0][0] && y===s.points[0][1])));
}
export function mechanismLabel(item){const b=item.mechanismBinding;return b.kind==='mushroom'?`弹射蘑菇 ${b.up?'↑':b.direction<0?'←':'→'}`:({ 'secret-wall':'隐藏墙',checkpoint:'检查点','unlock-zone':'条件解锁区',cloud:'云载具',dandelion:'蒲公英','collapsing-platform':'消失平台',mantis:'螳螂' }[b.kind]??b.label??'原生机关')+(b.emptyVisual?'（空视觉）':'');}
export function enrichMechanismEditing(data,catalog){
 if(catalog?.schema!=='windward-mechanism-source/v1')throw Error('机关目录版本不正确');
 const ids=new Set();
 for(const binding of catalog.items){
  const key=binding.roomId+'|'+(binding.editorId??'mechanism:'+binding.objectId);if(ids.has(key))throw Error('重复的原生机关编辑身份，请核对Prefab实例');ids.add(key);
  const room=data.rooms.find(r=>r.id===binding.roomId);if(!room||room.current.fingerprint!==binding.sourceFingerprint)throw Error('机关来源指纹不一致');
  let sprite=-1;const {image,visual,parts=[],shapes=[],recoveryMarker,originalSource,currentDisabled,...nativeBinding}=binding;
  const register=(src)=>{let index=data.sprites.findIndex(s=>s.id==='native-mechanism-image:'+src);if(index<0){index=data.sprites.length;data.sprites.push({id:'native-mechanism-image:'+src,src,w:1,h:1,name:binding.label??binding.kind});}return index;};
  const mechanismParts=parts.map(({image,...p})=>({...p,sprite:register(image)}));
  if(image){sprite=data.sprites.findIndex(s=>s.id==='mechanism:'+binding.stableId);if(sprite<0){sprite=data.sprites.length;data.sprites.push({id:'mechanism:'+binding.stableId,src:image,w:visual.w,h:visual.h,name:binding.label??binding.kind});}}
  for(const version of ['original','current']){
   if(version==='current'&&currentDisabled)continue;
   const scene=room[version],id=binding.editorId??'mechanism:'+binding.objectId;
   if(!scene.items.some(i=>i.id===id))scene.items.push({id,layer:'mechanisms',role:'mechanism',tile:-1,sprite,visible:true,order:binding.previewOrder??12,x:binding.x,y:binding.y,w:binding.w,h:binding.h,name:binding.sourceName,...(visual?{mechanismVisual:{...visual}}:{}),mechanismParts,mechanismShapes:shapes,...(recoveryMarker?{mechanismRecoveryMarker:recoveryMarker}:{}),mechanismBinding:{...nativeBinding,preserveIdentity:true,moveOnly:true,preserveBehavior:true}});
   if(!scene.layers.some(l=>l.id==='mechanisms'))scene.layers.push({id:'mechanisms',name:'原生机关',role:'mechanism',order:12,visible:true});
  }
 }
 for(const binding of catalog.items){if(!binding.originalSource)continue;const room=data.rooms.find(r=>r.id===binding.roomId),old=binding.originalSource,item=room.original.items.find(i=>i.id===(binding.editorId??'mechanism:'+binding.objectId));if(!item)continue;Object.assign(item,{x:old.x,y:old.y,w:old.w,h:old.h,order:old.previewOrder??12});item.mechanismParts=(old.parts??[]).map(({image,...part})=>{let index=data.sprites.findIndex(s=>s.id==='native-mechanism-image:'+image);if(index<0){index=data.sprites.length;data.sprites.push({id:'native-mechanism-image:'+image,src:image,w:1,h:1,name:old.label??old.kind});}return{...part,sprite:index};});item.mechanismShapes=old.shapes??[];item.mechanismBinding={...old,preserveIdentity:true,moveOnly:true,preserveBehavior:true};}
 for(const room of data.rooms)room.original.items=room.original.items.filter(i=>!isEmptySecretWall(i));
 installMechanismTemplates(data);
 return data;
}
export function validateMechanismEdits(room,patch){
 const known=new Map(room.current.items.map(i=>[i.id,i]));
 for(const [id,change]of Object.entries(patch.changes??{}))if(isMechanism(known.get(id))&&(change.deleted||Object.keys(change).some(k=>!['dx','dy'].includes(k))))throw Error('原生机关只允许整体平移，不能删除或修改参数');
 if(patch.added?.some(i=>i.mechanismBinding))throw Error('不能从草稿覆盖原生机关绑定');
 validateMechanismAuthoring(room,patch);
}
// Use the registered Unity object and source scene, never an exported replacement object.
export function mechanismMovePlan(room,patch){
 validateMechanismEdits(room,patch);
 return room.current.items.filter(isMechanism).filter(i=>!isEmptySecretWall(i)&&i.mechanismBinding.sourceScene).flatMap(i=>{
  const c=patch.changes?.[i.id],b=i.mechanismBinding,dx=(c?.dx??0)-(b.sourcePatchOffset?.dx??0),dy=(c?.dy??0)-(b.sourcePatchOffset?.dy??0);if(!dx&&!dy)return[];
  return[{schema:'windward-native-mechanism-move/v1',roomId:room.id,objectId:b.objectId,componentId:b.componentId,globalObjectId:b.globalObjectId,globalComponentId:b.globalComponentId,stableId:b.stableId,kind:b.kind,scene:b.sourceScene,expectedSceneSha256:b.sourceSceneSha256,expectedBehaviorSha256:b.sourceBehaviorSha256,sourceWorldPosition:[...b.sourceWorldPosition],deltaWorld:[dx,-dy,0],targetWorldPosition:b.sourceWorldPosition.map((v,k)=>v+[dx,-dy,0][k]),...(b.recoveryPosition?{sourceRecoveryPosition:[...b.recoveryPosition],targetRecoveryPosition:[b.recoveryPosition[0]+dx,b.recoveryPosition[1]-dy]}:{}),preserveIdentity:true,preserveBehavior:true}];
 });
}
export function drawMechanism(ctx,item,x,y,scale,image,images=[]){
 ctx.save();const v=item.mechanismVisual,hasImage=v&&image?.complete&&image.naturalWidth;
 ctx.imageSmoothingEnabled=false;
 for(const p of item.mechanismParts??[]){const im=images[p.sprite];if(!im?.complete||!im.naturalWidth)continue;ctx.save();ctx.translate(x,y);ctx.transform(...p.matrix);if(p.imageCrop){const c=p.imageCrop;ctx.drawImage(im,c.x*im.naturalWidth,c.y*im.naturalHeight,c.w*im.naturalWidth,c.h*im.naturalHeight,0,0,1,1);}else ctx.drawImage(im,0,0,1,1);ctx.restore();}
 if(hasImage){ctx.drawImage(image,x+v.dx,y+v.dy,v.w,v.h);}
 const marker=item.mechanismRecoveryMarker;if(marker){ctx.strokeStyle='#f7d784';ctx.lineWidth=1/scale;ctx.beginPath();ctx.moveTo(x+marker[0]-.2,y+marker[1]);ctx.lineTo(x+marker[0]+.2,y+marker[1]);ctx.moveTo(x+marker[0],y+marker[1]-.2);ctx.lineTo(x+marker[0],y+marker[1]+.2);ctx.stroke();}
 for(const shape of item.mechanismShapes??[]){if(shape.points.length<2)continue;ctx.strokeStyle=shape.trigger?'#bf9ee570':'#a9d4dc70';ctx.lineWidth=1/scale;ctx.setLineDash([2/scale,3/scale]);ctx.beginPath();if(shape.points.length===2){const [a,b]=shape.points;ctx.moveTo(x+a[0],y+a[1]);ctx.lineTo(x+b[0],y+a[1]);ctx.lineTo(x+b[0],y+b[1]);ctx.lineTo(x+a[0],y+b[1]);}else shape.points.forEach((p,i)=>i?ctx.lineTo(x+p[0],y+p[1]):ctx.moveTo(x+p[0],y+p[1]));ctx.closePath();ctx.stroke();}
 ctx.strokeStyle='#d7bafa';ctx.lineWidth=1.5/scale;ctx.setLineDash([4/scale,3/scale]);ctx.strokeRect(x,y,item.w,item.h);ctx.setLineDash([]);ctx.fillStyle='#e6d5fa';ctx.font=`${10/scale}px sans-serif`;ctx.fillText(mechanismLabel(item),x,y-4/scale);ctx.restore();
}
