import {policyTilePath} from './terrain-policy.mjs';
const suites=new Map();
const ROOT='Assets/Game/Development/Windward/Forest29_20261104/Tiles/';
export function forest29Catalog(group='forest1-29'){return suites.get(group);}
export function hasTerrainSuite(group){return suites.has(group);}
const rootFor=suite=>suite.unityRoot?`${suite.unityRoot}/Tiles/`:ROOT;
export function forest29Hash(value){let h=2166136261;for(let i=0;i<value.length;i++)h=Math.imul(h^value.charCodeAt(i),16777619)>>>0;return h;}
export function forest29Seed(room,x,y){return forest29Hash(`${room}|${x}|${y}`)%64;}
export function canonicalMask(m){let relevant=15;if((m&3)===3)relevant|=16;if((m&6)===6)relevant|=32;if((m&12)===12)relevant|=64;if((m&9)===9)relevant|=128;return m&relevant;}
export function installForest29(data,rules,value){
  if(value.schema!=='windward-forest29/v1'||value.shapes.length!==29)throw Error('瓦片图库版本无效');
  const suite=structuredClone(value),ROOT=rootFor(suite);suites.set(suite.id,suite);
  for(const e of [...suite.entries,{id:'missing-shape',image:suite.missingImage}]){
    e.sprite=data.sprites.length;e.tile=data.tiles.length;
    const sprite={id:`${suite.id}:${e.id}`,name:e.id,src:e.image,w:1,h:1,px:0,py:0};
    const tile={id:`${suite.id}:${e.id}`,name:e.id,path:ROOT+`Manual-${e.id}.asset`,sprite:e.sprite,collider:0};
    data.sprites.push(sprite);data.tiles.push(tile);rules.sprites.push({...sprite});rules.tiles.push({...tile});
    if(e.id==='missing-shape')suite.missing=e;else rules.tileGroups[e.tile]=suite.id;
  }
  rules.groups[suite.id]={label:suite.label,asset:ROOT+'Auto-00.asset',variants:{},table:Array.from({length:256},(_,mask)=>{
    const shape=suite.shapes.find(s=>s.mask===canonicalMask(mask));return suite.entries.find(e=>e.id===shape?.main)?.tile??suite.missing.tile;
  })};
  return suite;
}
export function forest29Manual(tile,group='forest1-29'){
  const suite=forest29Catalog(group);if(!suite)throw Error('未知瓦片套件');const ROOT=rootFor(suite);
  const e=suite.entries.find(e=>e.tile===tile);if(!e)throw Error('请选择瓦片图库中的图形或变体');
  return{tile:e.tile,sprite:e.sprite,terrainGroup:suite.id,terrainSuite:suite.id,terrainShape:e.shapeId,terrainVariant:e.id,terrainTile:tile,terrainFill:'manual',terrainUnsupportedMask:undefined,unityRuleAsset:ROOT+`Manual-${e.id}.asset`};
}
export function forest29Result(mask,seed=0,group='forest1-29',policy={version:2,interior:'quiet',virtualMask:0}){
  const suite=forest29Catalog(group);if(!suite)throw Error('未知瓦片套件');const ROOT=rootFor(suite);
  if(!Number.isInteger(seed)||seed<0||seed>=64)throw Error('套件变体种子无效');
  const modern=suite.category==='Terrain'&&policy.version===2;
  const virtualMask=modern?(policy.virtualMask??0):0;
  const shape=suite.shapes.find(s=>s.mask===canonicalMask(mask|virtualMask));
  const id=modern&&shape?.mask===255&&policy.interior!=='textured'?shape.main:shape?.variants[forest29Hash(`${suite.id}|${seed}|${shape.mask}`)%shape.variants.length];
  const e=suite.entries.find(e=>e.id===id)??suite.missing;
  return{tile:e.tile,sprite:e.sprite,terrainGroup:suite.id,terrainSuite:suite.id,terrainShape:shape?.id??'',terrainVariant:id??'',terrainMask:mask,terrainUnsupportedMask:shape?undefined:canonicalMask(mask|virtualMask),...(modern?{terrainPolicyVersion:2,terrainInteriorMode:policy.interior??'quiet',terrainContinuationMask:virtualMask}:{}),unityRuleAsset:modern?policyTilePath(group,{seed,interior:policy.interior??'quiet',virtualMask}):ROOT+`Auto-${String(seed).padStart(2,'0')}.asset`};
}
export function renderForest29(box,data,selected,onSelect,group='forest1-29'){
  const suite=forest29Catalog(group);
  const button=(id,extra='')=>{const e=suite.entries.find(e=>e.id===id);return `<button type="button" data-forest-tile="${e.tile}" title="${e.label} · ${id}" aria-label="${e.label} · ${id}" ${extra}><img src="${e.image}" alt="${e.label}"></button>`;};
  const main=id=>suite.shapes.find(s=>s.id===id).main;
  const selectedEntry=suite.entries.find(e=>e.tile===selected);
  const current=suite.shapes.find(s=>s.variants.some(id=>suite.entries.find(e=>e.id===id)?.tile===selected));
  box.innerHTML=`<div class="rule-board-title">${suite.label.replace('（新版）','')}连接图形</div><div class="rule-nine">${suite.shapes.slice(0,16).map(s=>button(s.main)).join('')}</div><div class="rule-cross"><span>十字中心</span>${button(suite.shapes[16].main)}</div><p class="help">12种转角：点击黄色转角，灰色地块辅助辨认位置。</p><div class="forest-contexts">${suite.contexts.map((context,n)=>{const width=Math.max(...context.cells.map(c=>c.x))+1;return `<div class="forest-context" style="grid-template-columns:repeat(${width},32px)" aria-label="${n===0?'四个内角':'转折'+n}">${context.cells.map(c=>c.index?button(main(c.shapeId),`class="forest-target" style="grid-column:${c.x+1};grid-row:${c.y+1}"`):`<img class="forest-helper" src="${suite.entries.find(e=>e.id===main(c.shapeId)).image}" alt="辅助拼接" style="grid-column:${c.x+1};grid-row:${c.y+1}">`).join('')}</div>`;}).join('')}</div><div class="rule-board-title">${current?.label??'所选形状'} · 主选与变体</div><div class="forest-variants">${current?current.variants.map(id=>button(id)).join(''):'点击上方形状查看变体'}</div><details ${selectedEntry?.manualOnly?'open':''}><summary>额外特殊瓦片 · 仅手动指定</summary><div class="forest-variants">${suite.entries.filter(e=>e.manualOnly).map(e=>button(e.id)).join('')}</div></details><p class="help">主体自动跨材质连接，内部默认主图；纹理变体可选。手动固定所选图形；红叉表示尚未覆盖的连接形状，请手动调整。</p>`;
  box.querySelectorAll('[data-forest-tile]').forEach(b=>{b.classList.toggle('active',Number(b.dataset.forestTile)===selected);b.setAttribute('aria-pressed',String(Number(b.dataset.forestTile)===selected));b.onclick=()=>onSelect(Number(b.dataset.forestTile));});
}
