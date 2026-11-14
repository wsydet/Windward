let catalog={tiles:[],rooms:{}},tiles=new Set();
export function configureHazards(value){if(value.schema!=='windward-hazard-source/v1')throw Error('危险地形目录版本无效');catalog=value;tiles=new Set(value.tiles);}
export const isHazardTile=tile=>tiles.has(tile);
export const hazardTiles=()=>[...tiles];
export const hazardBinding=room=>catalog.rooms[room.id];
export function enrichHazards(data){for(let room of data.rooms){let b=hazardBinding(room);if(!b)continue;if(b.sourceFingerprint!==room.current.fingerprint)throw Error('危险地形来源指纹不一致：'+room.name);for(let version of ['original','current']){let scene=room[version],layer=scene.layers.find(l=>l.id===b.layer);if(!layer)throw Error('缺少原生荆棘图层');layer.sourceOrder=b.sourceOrder;layer.order=b.displayOrder;layer.role='hazard';for(let i of scene.items)if(isHazardTile(i.tile)){Object.assign(i,normalizeHazards(room,[i])[0]);}}}return data;}
export function normalizeHazards(room,items){
 const b=hazardBinding(room);
 return items.map(i=>{
  if(!isHazardTile(i.tile))return i;
  if(!b)return {...i,role:'hazard',order:6,collisionIntent:'native-hazard-review-required',
   hazardBinding:{unbound:true,reviewRequired:true}};
  // Adopted Unity maps may deliberately place buried thorns behind the body.
  const savedLayer=i.unityTilemapId&&room.current.layers.find(l=>l.id===(i.unityLayerId??i.unityTilemapId)&&l.role==='hazard');
  const savedBinding=savedLayer&&i.hazardBinding?.sourceFingerprint===b.sourceFingerprint&&
   i.hazardBinding.regionObjectIds?.length&&
   i.hazardBinding.regionObjectIds.every(id=>b.regions.some(r=>r.objectId===id));
  return {...i,layer:savedLayer?.id??b.layer,role:'hazard',order:savedLayer?.order??b.displayOrder,
   collisionIntent:'native-hazard-review-required',hazardBinding:savedBinding?i.hazardBinding:{
    sourceLayer:b.layer,sourceFingerprint:b.sourceFingerprint,regionObjectIds:b.regions.map(r=>r.objectId),
    preserveDamage:true,preserveCollider:true,reviewRequired:true}};
 });
}
export function createHazard(room,tile,x,y,sourceTiles,newId){let b=hazardBinding(room);if(!b)throw Error('本房尚未登记荆棘碰撞与伤害，不能按普通装饰放置');if(!isHazardTile(tile))throw Error('不是荆棘素材');return normalizeHazards(room,[{id:'new:'+newId(),tile,sprite:sourceTiles[tile].sprite,x,y,w:1,h:1,visible:true}])[0];}
export function validateHazards(room,patch){for(let i of patch.added??[]){if(i.role==='hazard'&&!isHazardTile(i.tile))throw Error('未知危险地形素材');if(i.role==='hazard'&&isHazardTile(i.tile)&&!hazardBinding(room))throw Error('本房缺少危险地形原生绑定');}}

export function registerSavedHazardTiles(indices){for(const index of indices)tiles.add(index);}
