import {installForest29,forest29Catalog,forest29Result,forest29Manual,forest29Seed,renderForest29} from './forest29.mjs';

const OWNER='windward-canonical-art';
const rank={Backdrop:-400,Background:-300,Terrain:0,TerrainDecor:100,WorldObjects:200,Actors:300,ForegroundOcclusion:400,WorldHints:500};
let catalog,bindings;const manuals=new Map();
export const ownsCanonical=i=>i?.decorationSuite===OWNER;
export function canonicalCatalog(){return catalog;}
export function installCanonicalArt(data,rules,value){
  if(value.schema!=='windward-canonical-art/v1')throw Error('新版图集目录版本无效');catalog=structuredClone(value);bindings=rules.rooms;manuals.clear();
  for(const library of catalog.libraries){
    let existing=forest29Catalog(library.id);
    if(existing){for(const e of library.entries){const old=existing.entries.find(x=>x.id===e.id);if(!old)throw Error('旧版新版图库身份不一致');Object.assign(old,e);data.sprites[old.sprite].src=e.image;rules.sprites[old.sprite].src=e.image;}Object.assign(existing,{category:library.category});}
    else existing=installForest29(data,library.category==='Terrain'?rules:{tiles:rules.tiles,sprites:rules.sprites,groups:{},tileGroups:{}},library);
  }
  for(const group of catalog.manualGroups)for(const e of group.entries){e.sprite=data.sprites.length;e.tile=data.tiles.length;const slice=catalog.sprites.find(s=>s.name===e.targetSprite);const w=slice.rectBottomLeft[2]/10,h=slice.rectBottomLeft[3]/10;data.sprites.push({id:e.targetSprite,name:e.id,src:e.image,w,h,px:0,py:0});rules.sprites.push({...data.sprites[e.sprite]});data.tiles.push({id:OWNER+':'+group.id+':'+e.id,name:e.id,path:e.unityTile,sprite:e.sprite,collider:0});rules.tiles.push({...data.tiles[e.tile]});manuals.set(e.tile,{...e,w,h});}
  for(const room of data.rooms)for(const version of ['original','current'])for(const g of [...catalog.libraries.filter(l=>l.category!=='Terrain'),...catalog.manualGroups]){
    const roles=g.shapes?[g.category]:[...new Set(g.entries.flatMap(e=>e.allowedVisualRoles))];
    for(const role of roles){const id=`canonical:${g.id}:${role}`;if(!room[version].layers.some(l=>l.id===id))room[version].layers.push({id,name:g.label+' · '+role,role:'decoration',order:rank[role],decorationRenderRole:role==='Background'?'background':'foreground',visualRole:role,sortingLayer:'WW_'+role,virtualEditorLayer:true});}
  }
  return catalog;
}
export function canonicalLayer(room,brush){if(brush.role==='Terrain'){const layer=room.current.layers.find(l=>l.id===bindings?.[room.id]?.bodyLayer);if(!layer)throw Error('本房缺少主体与碰撞绑定');return layer;}const native=room.current.layers.find(l=>l.visualRole===brush.role&&l.unityCanonicalGroups?.includes(brush.group));if(native)return native;const id=`canonical:${brush.group}:${brush.role}`;const layer=room.current.layers.find(l=>l.id===id);if(!layer)throw Error('请选择新版图库及其允许的视觉层');return layer;}
function result(brush,mask,seed){const library=catalog.libraries.find(g=>g.id===brush.group);if(library){const r=brush.fill==='manual'?forest29Manual(brush.tile,brush.group):forest29Result(mask,seed,brush.group);return {tile:r.tile,sprite:r.sprite,decorationVariant:r.terrainVariant,decorationShape:r.terrainShape,decorationUnsupportedMask:r.terrainUnsupportedMask,unityDecorationTile:r.unityRuleAsset};}const e=manuals.get(brush.tile);if(!e||!catalog.manualGroups.find(g=>g.id===brush.group)?.entries.some(v=>v.tile===brush.tile)||!e.allowedVisualRoles.includes(brush.role))throw Error('手动素材或视觉层不属于当前图库');return {tile:e.tile,sprite:e.sprite,decorationVariant:e.id,unityDecorationTile:e.unityTile,unityDecorationMaterial:e.unityMaterial,unityAtlas:e.unitySprite,unitySpriteKey:e.targetSprite,spritePivotNormalized:e.pivotNormalized,spritePixelsPerUnit:10,w:e.w,h:e.h};}
const offsets=[[1,0],[0,-1],[-1,0],[0,1],[1,-1],[-1,-1],[-1,1],[1,1]];
export function applyCanonical(room,items){if(!catalog)return items;const occupied=new Set(items.filter(ownsCanonical).map(i=>`${i.layer}|${i.decorationRuleGroup}|${i.x},${i.y}`));return items.map(i=>{if(!ownsCanonical(i))return i;const brush={group:i.decorationRuleGroup,role:i.visualRole,fill:i.decorationFill,tile:i.decorationTile};const mask=offsets.reduce((m,[dx,dy],n)=>m|(occupied.has(`${i.layer}|${i.decorationRuleGroup}|${i.x+dx},${i.y+dy}`)?1<<n:0),0);return {...i,...result(brush,mask,i.decorationSeed),order:canonicalLayer(room,brush).order};});}
export function fillCanonical(room,patch,items,rect,brush,newId,erase=false){if(![rect.x,rect.y,rect.w,rect.h].every(Number.isInteger)||rect.w<1||rect.h<1||rect.w*rect.h>5000)throw Error('每次限5000个原生格');const layer=canonicalLayer(room,brush);const hit=i=>!i.derivedPort&&(i.layer===layer.id||brush.role==='Terrain'&&i.layer===bindings[room.id].collisionLayer)&&i.x<rect.x+rect.w&&i.x+i.w>rect.x&&i.y<rect.y+rect.h&&i.y+i.h>rect.y;const ids=new Set(items.filter(hit).map(i=>i.id));const p=structuredClone(patch);p.added=p.added.filter(i=>!ids.has(i.id));for(const id of ids)if(!id.startsWith('new:'))p.changes[id]={...p.changes[id],deleted:true};if(!erase)for(let y=rect.y;y<rect.y+rect.h;y++)for(let x=rect.x;x<rect.x+rect.w;x++){const seed=forest29Seed(room.id,x,y);const r=result(brush,0,seed);p.added.push({id:'new:'+newId(),x,y,w:r.w??1,h:r.h??1,layer:layer.id,role:brush.role==='Terrain'?'terrain':'decoration',visible:true,order:layer.order,collisionIntent:brush.role==='Terrain'?'solid-review-required':'none',decorationBodyLayer:brush.role==='Terrain'?layer.id:undefined,decorationSuite:OWNER,decorationRuleGroup:brush.group,decorationFill:brush.fill??'manual',decorationTile:brush.tile,decorationSeed:seed,visualRole:brush.role,sortingLayer:'WW_'+brush.role,decorationRenderRole:brush.role==='Background'?'background':'foreground',...r});if(brush.role==='Terrain'){if((r.w??1)!==1||(r.h??1)!==1)throw Error('主体特殊片须为原生1格');const b=bindings[room.id];p.added.push({id:'new:'+newId(),layer:b.collisionLayer,role:'collision',visible:false,order:1,tile:b.collisionTile,sprite:-1,x,y,w:1,h:1,bodyCollision:true});}if(r.w&&rect.w*rect.h>1)throw Error('整体物件请逐个放置');}return p;}
export function validateCanonical(room,p){for(const i of p.added??[]){if(!ownsCanonical(i))continue;const b={group:i.decorationRuleGroup,role:i.visualRole,fill:i.decorationFill,tile:i.decorationTile};if(i.role!==(b.role==='Terrain'?'terrain':'decoration')||i.collisionIntent!==(b.role==='Terrain'?'solid-review-required':'none')||i.terrainGroup!==undefined||i.layer!==canonicalLayer(room,b).id||!['auto','manual'].includes(b.fill)||!Number.isInteger(i.decorationSeed)||i.decorationSeed<0||i.decorationSeed>63)throw Error('新版装饰身份、图层或碰撞声明无效');const lib=catalog.libraries.find(g=>g.id===b.group);if(lib&&(lib.category==='Terrain'||lib.category!==b.role))throw Error('规则图库不能写入其他视觉层');const r=result(b,0,i.decorationSeed);if(i.w!==(r.w??1)||i.h!==(r.h??1))throw Error('必须保持素材原生尺寸');}}
export function canonicalGroupsForLayer(layer) {
  if (!catalog) return [];
  const roles = {body:['Terrain'], background:['Background','Backdrop'],
    decoration:['TerrainDecor','WorldObjects'], occlusion:['ForegroundOcclusion']}[layer] ?? [];
  return [...catalog.libraries.filter(g => g.category !== 'Terrain' && roles.includes(g.category)),
    ...catalog.manualGroups.map(g => ({...g,
      entries:g.entries.filter(e => e.allowedVisualRoles.some(role => roles.includes(role)))}))
      .filter(g => g.entries.length)];
}

export function renderCanonical(box, selected, onChoose, layer = 'background') {
  const groups = canonicalGroupsForLayer(layer);
  if (!groups.length) { box.innerHTML = ''; return; }
  const old = box.dataset.group;
  let chosen = groups.find(g => g.id === old) ?? groups[0];
  const rules = groups.filter(g => g.shapes), manual = groups.filter(g => !g.shapes);
  const preview = g => Array.from({length:9}, (_, i) => {
    const x=i%3,y=Math.floor(i/3);
    const mask=offsets.reduce((m,[dx,dy],n)=>m|((x+dx>=0&&x+dx<3&&y+dy>=0&&y+dy<3)?1<<n:0),0);
    const result=forest29Result(mask,0,g.id),entry=forest29Catalog(g.id).entries.find(e=>e.tile===result.tile);
    return `<img src="${entry.image}" alt="">`;
  }).join('');
  box.innerHTML = (rules.length ? '<div class="palette-kicker">规则材质 · 自动连接</div><div class="context-materials">'
    + rules.map(g=>`<button class="material-card" data-library="${g.id}"><span class="material-mosaic">${preview(g)}</span><span>${g.label}</span><small>自动拼接</small></button>`).join('')+'</div>' : '')
    + (manual.length ? `<label class="field-label">${layer==='body'?'主体特殊片 · 手动指定':'独立物件 / 手动装饰'}<select data-canonical-group aria-label="当前图层的物件系列"><option value="">选择物件系列…</option>${manual.map(g=>`<option value="${g.id}">${g.label} · ${g.entries.length}</option>`).join('')}</select></label>` : '')
    + '<div data-canonical-content></div>';
  function draw() {
    box.dataset.group=chosen.id;
    box.querySelectorAll('[data-library]').forEach(b=>b.classList.toggle('active',b.dataset.library===chosen.id));
    const select=box.querySelector('select');if(select)select.value=chosen.shapes?'':chosen.id;
    const content=box.querySelector('[data-canonical-content]'),g=chosen;
    if(g.shapes) {
      content.innerHTML=`<p class="active-material">当前：${g.label}</p><div class="palette-brushes"><button data-auto>规则笔刷</button><button data-fill>规则框填</button></div><details class="canonical-details" ${box.dataset.detailOpen==='true'?'open':''}><summary>细节微调 · 29形 / 变体 / 特殊片</summary><div data-board></div></details>`;
      content.querySelector('[data-auto]').onclick=()=>onChoose({canonical:true,group:g.id,role:g.category,fill:'auto'});
      content.querySelector('[data-fill]').onclick=()=>onChoose({canonical:true,group:g.id,role:g.category,fill:'auto',tool:'fill'});
      const details=content.querySelector('details');
      details.ontoggle=()=>{if(details.isConnected)box.dataset.detailOpen=String(details.open);};
      renderForest29(content.querySelector('[data-board]'),null,selected,
        tile=>onChoose({canonical:true,group:g.id,role:g.category,fill:'manual',tile}),g.id);
    } else {
      content.innerHTML=`<div class="forest-decor-grid">${g.entries.map(e=>`<button type="button" class="${selected===e.tile?'active':''}" data-tile="${e.tile}" title="${e.label}"><img src="${e.image}" alt="${e.label}"></button>`).join('')}</div>`;
      content.querySelectorAll('[data-tile]').forEach(b=>b.onclick=()=>{
        const e=g.entries.find(e=>e.tile===Number(b.dataset.tile));
        const roles={body:['Terrain'],background:['Background','Backdrop'],decoration:['TerrainDecor','WorldObjects'],occlusion:['ForegroundOcclusion']}[layer];
        const role=roles.includes(e.visualRole)?e.visualRole:e.allowedVisualRoles.find(r=>roles.includes(r));
        onChoose({canonical:true,group:g.id,role,fill:'manual',tile:e.tile});
      });
    }
  }
  box.querySelectorAll('[data-library]').forEach(b=>b.onclick=()=>{
    chosen=groups.find(g=>g.id===b.dataset.library);draw();
    onChoose({canonical:true,group:chosen.id,role:chosen.category,fill:'auto'});
  });
  const select=box.querySelector('select');if(select)select.onchange=()=>{
    const group=groups.find(g=>g.id===select.value);if(group){chosen=group;draw();}
  };
  draw();
}
