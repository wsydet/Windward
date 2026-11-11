import {continuationMask,validateTerrainPolicy,policyTilePath} from './terrain-policy.mjs';
import {forest29Manual,forest29Result,forest29Seed,hasTerrainSuite,forest29Catalog} from './forest29.mjs';
let catalog;
export function configureTerrainRules(value){if(value?.schema!=='windward-terrain-rules/v1')throw Error('规则目录版本无效');catalog=value;}
export function terrainBinding(room){return catalog?.rooms[room.id]}
export function terrainMaterials(){return Object.fromEntries(Object.entries(catalog?.groups??{}).filter(([id])=>hasTerrainSuite(id)))}
export function terrainTileGroup(tile){return catalog?.tileGroups[tile]??null;}
export function terrainTiles(group){if(!catalog?.groups[group])throw Error('未知规则材质');return Object.entries(catalog.tileGroups).filter(([tile,id])=>id===group&&catalog.tiles[tile]?.sprite>=0).map(([tile])=>Number(tile)).sort((a,b)=>a-b);}
export function manualRuleResult(group,tile,version=2){if(hasTerrainSuite(group)){const r=forest29Manual(tile,group);return version===2&&forest29Catalog(group)?.category==='Terrain'?{...r,terrainPolicyVersion:2,unityRuleAsset:policyTilePath(group,{manual:true,variant:r.terrainVariant})}:r;}if(!Number.isInteger(tile)||!terrainTiles(group).includes(tile))throw Error('请从当前规则材质中选择瓦片');return{tile,sprite:catalog.tiles[tile].sprite,terrainGroup:group,terrainTile:tile,terrainFill:'manual',ruleSourceTile:tile,unityRuleAsset:catalog.groups[group].asset.replace('.asset',`-Manual-${tile}.asset`)};}
const offsets=[[1,0],[0,-1],[-1,0],[0,1],[1,-1],[-1,-1],[-1,1],[1,1]];
export function neighborMask(item,occupied){return offsets.reduce((m,[x,y],n)=>m|(occupied.has(`${item.x+x},${item.y+y}`)?1<<n:0),0)}
export function ruleResult(group,mask,sourceTile=-1){if(hasTerrainSuite(group))return forest29Result(mask,0,group);let g=catalog.groups[group];if(!g)throw Error('未知规则材质');let variant=g.variants[sourceTile],tile=variant?.preserveMasks.includes(mask)?Number(sourceTile):g.table[mask];return {tile,sprite:catalog.tiles[tile].sprite,unityRuleAsset:variant?.asset??g.asset,terrainGroup:group,terrainMask:mask}}
export function interiorRuleResult(group){if(hasTerrainSuite(group)){const r=forest29Result(255,0,group);return {...forest29Manual(r.tile,group),terrainFill:'manual',...(r.terrainPolicyVersion===2?{terrainPolicyVersion:2,unityRuleAsset:policyTilePath(group,{manual:true,variant:r.terrainVariant})}:{})};}let g=catalog.groups[group];if(!g)throw Error('未知规则材质');let tile=g.table[255];return{tile,sprite:catalog.tiles[tile].sprite,unityRuleAsset:g.asset.replace('.asset','-Interior.asset'),terrainGroup:group,terrainMask:255,terrainFill:'interior'}}
export function applyTerrainRules(room,patch,items){
  const b=terrainBinding(room);if(!b)return items;
  validateTerrainPolicy(patch.terrainPolicy);
  const affected=new Set(patch.terrainRuleCells??[]),body=items.filter(i=>i.layer===b.bodyLayer&&i.w===1&&i.h===1);
  const continuous=new Set(body.filter(i=>i.role==='terrain'||i.visualRole==='Terrain').map(i=>`${i.x},${i.y}`));
  const occupiedFor=group=>new Set(body.filter(i=>hasTerrainSuite(group)?(i.terrainGroup??catalog.tileGroups[i.tile])===group:!!(i.terrainGroup??catalog.tileGroups[i.tile])).map(i=>`${i.x},${i.y}`));
  return items.map(i=>{
    if(i.layer!==b.bodyLayer||i.w!==1||i.h!==1)return i;
    const group=i.terrainGroup??catalog.tileGroups[i.tile];if(!group)return i;let result;
    if(hasTerrainSuite(group)){
      const version=patch.terrainPolicy?.version??i.terrainPolicyVersion??1;
      const modern=version===2&&forest29Catalog(group)?.category==='Terrain';
      const seed=i.terrainSeed??forest29Seed(room.id,i.x,i.y);
      const interior=patch.terrainPolicy?.interior??i.terrainInteriorMode??'quiet';
      const virtualMask=patch.terrainPolicy?continuationMask(i,patch.terrainPolicy.continuation):i.terrainContinuationMask??0;
      result=i.terrainFill==='manual'?manualRuleResult(group,i.terrainTile,version):forest29Result(neighborMask(i,modern?continuous:occupiedFor(group)),seed,group,{version,interior,virtualMask});
      if(modern)Object.assign(result,{terrainPolicyVersion:2,terrainInteriorMode:interior,terrainContinuationMask:virtualMask});
      result.terrainSeed=seed;
      if(b.unityAlignment)result.unityRuleAsset=result.unityRuleAsset.replace('.asset',`-Aligned-${b.bodyLayer}.asset`);
      return {...i,...result};
    }
    if(i.terrainFill==='manual')result=manualRuleResult(group,i.terrainTile,1);
    else{
      if(!affected.has(`${i.x},${i.y}`))return i;
      result=i.terrainFill==='interior'?interiorRuleResult(group):ruleResult(group,neighborMask(i,occupiedFor(group)),i.ruleSourceTile??i.tile);
      if(i.terrainFill!=='interior'&&b.preserveMasksByTile?.[i.ruleSourceTile??i.tile]?.includes(result.terrainMask)){
        const source=i.ruleSourceTile??i.tile;result={...result,tile:source,sprite:catalog.tiles[source].sprite};
      }
    }
    if(b.unityAlignment)result.unityRuleAsset=result.unityRuleAsset.replace('.asset',`-Aligned-${b.bodyLayer}.asset`);
    return {...i,...result,ruleSourceTile:i.terrainFill==='manual'?i.terrainTile:i.ruleSourceTile??i.tile};
  });
}
export function markTerrainCells(patch,positions){let keys=new Set(patch.terrainRuleCells??[]);for(let p of positions)for(let x=-1;x<=1;x++)for(let y=-1;y<=1;y++)keys.add(`${p.x+x},${p.y+y}`);patch.terrainRuleCells=[...keys];}
export function trackTerrainChanges(room,patch,before,after){let b=terrainBinding(room);if(!b)return;let old=new Map(before.filter(i=>i.layer===b.bodyLayer).map(i=>[i.id,i])),now=new Map(after.filter(i=>i.layer===b.bodyLayer).map(i=>[i.id,i]));let changed=[];for(let [id,i]of old){let n=now.get(id);if(!n||n.x!==i.x||n.y!==i.y){changed.push(i);if(n)changed.push(n)}}for(let [id,i]of now)if(!old.has(id))changed.push(i);markTerrainCells(patch,changed);}
export function validateTerrainPatch(p){validateTerrainPolicy(p.terrainPolicy);for(const i of p.added??[]){if(i.terrainPolicyVersion!==undefined&&i.terrainPolicyVersion!==2)throw Error('主体策略版本无效');if(i.terrainInteriorMode!==undefined&&!['quiet','textured'].includes(i.terrainInteriorMode))throw Error('内部变体设置无效');if(i.terrainContinuationMask!==undefined&&(!Number.isInteger(i.terrainContinuationMask)||i.terrainContinuationMask<0||i.terrainContinuationMask>255))throw Error('画外延伸掩码无效');}for(const i of p.added??[])if(i.terrainFill==='manual')manualRuleResult(i.terrainGroup,i.terrainTile);if(p.terrainRuleCells!==undefined&&(!Array.isArray(p.terrainRuleCells)||p.terrainRuleCells.length>100000||p.terrainRuleCells.some(k=>typeof k!=='string'||!/^[-\d.]+,[-\d.]+$/.test(k))))throw Error('规则地形区域无效');}
