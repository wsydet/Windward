export const isMechanism=i=>i?.role==='mechanism'&&!!i.mechanismBinding;
export function enrichMechanismEditing(data,catalog){
 if(catalog?.schema!=='windward-mechanism-source/v1')throw Error('机关目录版本不正确');
 for(const binding of catalog.items){
  const room=data.rooms.find(r=>r.id===binding.roomId);if(!room||room.current.fingerprint!==binding.sourceFingerprint)throw Error('机关来源指纹不一致');
  for(const version of ['original','current']){
   const scene=room[version],id='mechanism:'+binding.objectId;
   if(!scene.items.some(i=>i.id===id))scene.items.push({id,layer:'mechanisms',role:'mechanism',tile:-1,sprite:-1,visible:true,order:12,x:binding.x,y:binding.y,w:binding.w,h:binding.h,name:binding.sourceName,mechanismBinding:{...binding,preserveIdentity:true,moveOnly:true,preserveBehavior:true}});
   if(!scene.layers.some(l=>l.id==='mechanisms'))scene.layers.push({id:'mechanisms',name:'原生机关',role:'mechanism',order:12,visible:true});
  }
 }
 return data;
}
export function validateMechanismEdits(room,patch){
 const known=new Map(room.current.items.map(i=>[i.id,i]));
 for(const [id,change]of Object.entries(patch.changes??{}))if(isMechanism(known.get(id))&&change.deleted)throw Error('原生机关只能移动，不能删除');
 if(patch.added?.some(i=>i.role==='mechanism'||i.mechanismBinding))throw Error('原生机关不能复制为新对象');
}
export function drawMechanism(ctx,item,x,y,scale){
 ctx.save();ctx.fillStyle='#b7a1df45';ctx.strokeStyle='#d7bafa';ctx.lineWidth=1.5/scale;ctx.setLineDash([4/scale,3/scale]);ctx.fillRect(x,y,item.w,item.h);ctx.strokeRect(x,y,item.w,item.h);ctx.setLineDash([]);ctx.fillStyle='#e6d5fa';ctx.font=`${10/scale}px sans-serif`;ctx.fillText('消失平台',x,y-4/scale);ctx.restore();
}
