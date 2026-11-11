import {registerSavedHazardTiles} from './hazards.mjs';

// Append by stable asset identity after the existing catalogs. Numeric draft indices stay intact.
export function installSavedUnityAssets(data,payload){
 const sprites=new Map((data.sprites??[]).map((s,i)=>[s.id,i]));
 for(const source of payload.unitySprites??[]){if(!sprites.has(source.id)){sprites.set(source.id,data.sprites.length);data.sprites.push(structuredClone(source));}}
 const tiles=new Map((data.tiles??[]).map((t,i)=>[t.id,i]));const hazards=[];
 for(const source of payload.unityTiles??[]){if(!sprites.has(source.unitySpriteId))throw Error('Unity切片缺少原生素材');if(!tiles.has(source.id)){tiles.set(source.id,data.tiles.length);data.tiles.push({...structuredClone(source),sprite:sprites.get(source.unitySpriteId)});}if(source.hazard)hazards.push(tiles.get(source.id));}
 registerSavedHazardTiles(hazards);
 for(const row of Object.values(payload.rooms??{})){
  if(row.unityRoom&&!data.rooms.some(r=>r.id===row.roomId))data.rooms.push(structuredClone(row.unityRoom));
  for(const item of row.patch?.added??[]){if(item.unitySpriteId){if(!sprites.has(item.unitySpriteId))throw Error('Unity地块素材不完整');item.sprite=sprites.get(item.unitySpriteId);}if(item.unityTileId){if(!tiles.has(item.unityTileId))throw Error('Unity地块引用不完整');item.tile=tiles.get(item.unityTileId);}}
 }
 return data;
}

export function drawSavedUnityImage(ctx,item,image,x,y){
 ctx.save();ctx.translate(x,y);if(item.nativeWorldClip){ctx.beginPath();ctx.rect(0,0,item.w,item.h);ctx.clip();}ctx.transform(...item.nativeDrawMatrix);ctx.globalAlpha*=item.nativeTint?.[3]??1;
 const c=item.nativeImageCrop??{x:0,y:0,w:1,h:1};ctx.drawImage(image,c.x*image.naturalWidth,c.y*image.naturalHeight,c.w*image.naturalWidth,c.h*image.naturalHeight,0,0,1,1);
 ctx.restore();
}

export function resolveSavedUnityPatch(data,patch){
 const result=structuredClone(patch),sprites=new Map((data.sprites??[]).map((s,i)=>[s.id,i])),tiles=new Map((data.tiles??[]).map((t,i)=>[t.id,i]));
 for(const item of result.added??[]){if(item.unitySpriteId&&sprites.has(item.unitySpriteId))item.sprite=sprites.get(item.unitySpriteId);if(item.unityTileId&&tiles.has(item.unityTileId))item.tile=tiles.get(item.unityTileId);}
 return result;
}
