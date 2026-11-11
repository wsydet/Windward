import fs from 'node:fs';
import {data} from '../two-room-edit-20261105/bootstrap.mjs';
import {forest29Result,forest29Seed,forest29Catalog} from '../../docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/forest29.mjs';
const E='docs/implementation/evidence/between-wall-dandelion-preview-20261107/';
const cells=JSON.parse(fs.readFileSync(E+'source-cells.json','utf8'));
const key=(x,y)=>`${x.toFixed(5)},${y.toFixed(5)}`, offsets=[[1,0],[0,1],[-1,0],[0,-1],[1,1],[-1,1],[-1,-1],[1,-1]];
const results=[];
for(const[map,defaultGroup]of[['Ground','forest1-29'],['Secret','forest1-29'],['Background2','forest-foliage-29'],['Background1','dark-forest-background-29']]){
 const body=['Ground','Secret'].includes(map);
 const list=cells.filter(c=>c.map===map&&c.sourceTexture!=='forest10.png'),occupied=new Map(cells.filter(c=>body?['Ground','Secret'].includes(c.map)&&c.sourceTexture!=='forest10.png':c.map===map&&c.sourceTexture!=='forest10.png').map(c=>[key(c.x,c.y),c]));
 for(const c of list){
  const group=c.sourceTexture==='froest6 1.png'?'forest-rock-29':defaultGroup;
  const raw=offsets.reduce((v,[dx,dy],n)=>v|(occupied.has(key(c.x+dx,c.y+dy))?1<<n:0),0);
  const virtual=body?offsets.reduce((v,[dx,dy],n)=>v|((c.x+dx<243||c.x+dx>=283||c.y+dy<113.75||c.y+dy>=136.75)?1<<n:0),0):0;
  const seed=forest29Seed('wwr-forest-76b24395fccdde01',c.cell[0],c.cell[1]);
  const pick=forest29Result(raw,seed,group,{version:2,interior:'quiet',virtualMask:virtual});
  const lib=forest29Catalog(group);let id=pick.terrainVariant;
  if(!body&&pick.terrainMask===255)id=lib.shapes.find(s=>s.mask===255).main;
  const match=c.exact.find(e=>e.group===group&&lib.shapes.find(s=>s.id===pick.terrainShape)?.variants.includes(e.entry));
  if(match&&body&&c.sourceTexture==='forest9.png')id=match.entry;
  const manual=id&&id!==pick.terrainVariant;
  results.push({id:c.id,map,group,rawMask:raw,virtualMask:virtual,mask:raw|virtual,seed,entry:id,unsupported:pick.terrainUnsupportedMask??null,shape:pick.terrainShape,selectionMode:manual?'manual-variant':'automatic',unityRuleAsset:manual?`${lib.unityRoot}/Tiles/Manual-${id}.asset`:pick.unityRuleAsset,terrainPolicyVersion:body?2:null,interior:'quiet',continuationMask:virtual,hiddenWallSharesBodyNeighborhood:body});
 }
}
fs.writeFileSync(E+'rule-selection.json',JSON.stringify(results,null,2));
console.log({rules:results.length,unsupported:results.filter(r=>r.unsupported!==null).length});
