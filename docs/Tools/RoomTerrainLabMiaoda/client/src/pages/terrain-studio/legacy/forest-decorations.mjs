let suite;
export function forestDecorationCatalog(){return suite;}
export function installForestDecorations(data,decorations,rules,value){
  if(value.schema!=='windward-forest-decorations/v1'||value.sets.length!==3)throw Error('森林装饰目录版本无效');
  suite=structuredClone(value);decorations.singleTiles??=[];
  for(const set of suite.sets)for(const entry of set.entries){
    entry.tile=data.tiles.length;entry.sprite=data.sprites.length;
    const sprite={id:`${entry.sourceGuid}:${entry.sourceFileID}`,src:entry.image,name:entry.id,w:1,h:1,px:0,py:0};
    const tile={id:`windward.forest-decoration.${entry.id}`,path:entry.unityTile,name:entry.id,sprite:entry.sprite,collider:0};
    data.sprites.push(sprite);data.tiles.push(tile);rules.sprites.push({...sprite});rules.tiles.push({...tile});
    decorations.singleTiles.push(entry.tile);decorations.tileRoles[entry.tile]={order:3};
  }
  return suite;
}
export function forestDecorationMetadata(tile){
  for(const set of suite?.sets??[]){const e=set.entries.find(e=>e.tile===tile);if(e)return{decorationSuite:'forest-decorations',decorationSet:set.id,decorationVariant:e.id,unityDecorationTile:e.unityTile,unityDecorationMaterial:e.unityMaterial,collisionIntent:'none'};}
  return{};
}
export function renderForestDecorations(box,selected,onSelect){
  let set=suite.sets.find(s=>s.id===box.dataset.setId)??suite.sets[0];box.dataset.setId=set.id;
  box.innerHTML=`<div class="forest-decor-tabs" role="group" aria-label="三套森林装饰">${suite.sets.map(s=>`<button type="button" data-decor-set="${s.id}" class="${s.id===set.id?'active':''}" aria-pressed="${s.id===set.id}">${s.label} · ${s.entries.length}</button>`).join('')}</div><p class="help">${set.description}</p><div class="forest-decor-grid">${set.entries.map(e=>`<button type="button" data-forest-decoration="${e.tile}" title="${e.label}" aria-label="${e.label}" aria-pressed="${e.tile===selected}" class="${e.tile===selected?'active':''}"><img src="${e.image}" alt="${e.label}"></button>`).join('')}</div><p class="help">独立装饰，无碰撞。点击选图后在装饰层手动放置，不参与地形连接。</p>`;
  box.querySelectorAll('[data-decor-set]').forEach(b=>b.onclick=()=>{box.dataset.setId=b.dataset.decorSet;renderForestDecorations(box,selected,onSelect);});
  box.querySelectorAll('[data-forest-decoration]').forEach(b=>b.onclick=()=>onSelect(Number(b.dataset.forestDecoration)));
}
