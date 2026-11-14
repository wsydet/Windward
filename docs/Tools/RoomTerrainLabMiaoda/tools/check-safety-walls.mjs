import assert from 'node:assert/strict';
import fs from 'node:fs';
import {installSafetyLayers,createSafetyWall,paintSafetyWall,validateSafetyWalls,safetyWallPlan,isSafetyWall,SAFETY_LAYER} from '../client/src/pages/terrain-studio/legacy/safety-walls.mjs';
import {blank,materialize,move,erase,validatePatch} from '../client/src/pages/terrain-studio/legacy/core.mjs';
import {sampleTile,sampledBrush} from '../client/src/pages/terrain-studio/legacy/eyedropper.mjs';
import {isEditableItem} from '../client/src/pages/terrain-studio/legacy/layers.mjs';
import {CloudDraft,validateCloudDraft} from '../client/src/pages/terrain-studio/legacy/cloud-drafts.mjs';

const room={id:'safety-test',size:[1,1],frame:[-22,-20,42,24],ports:[{side:'Right',slot:0,count:1,style:'both'}],current:{fingerprint:'test',items:[],layers:[]},original:{items:[]}};
const data=installSafetyLayers({rooms:[room],revision:'test',tiles:[],sprites:[]});
let n=0,p=blank(),history=[],future=[];
const apply=next=>{history.push(structuredClone(p));future=[];p=next;};
apply(paintSafetyWall(room,p,materialize(room,p),0,3,()=>String(++n)));
validatePatch(room,p);assert.equal(p.added.length,1);
const original=structuredClone(p);
p=history.pop();future.push(original);assert.equal(materialize(room,p).length,0);
p=future.pop();assert.deepEqual(p,original);
apply(paintSafetyWall(room,p,materialize(room,p),0,3,()=>String(++n)));assert.equal(p.added.length,1,'repainting cannot duplicate collision');
const item=materialize(room,p).find(isSafetyWall),layers=new Set([SAFETY_LAYER]),hidden=new Set();
assert.equal(sampledBrush(sampleTile([item],{x:.5,y:3.5},layers,hidden),()=>null,[],room.id).kind,'safety-wall');
assert.equal(isEditableItem(item,layers,hidden),true);hidden.add(SAFETY_LAYER);assert.equal(isEditableItem(item,layers,hidden),false);assert.equal(sampleTile([item],{x:.5,y:3.5},layers,hidden),null);
assert.equal(safetyWallPlan(room,[item],'sha').cells.length,1,'hiding cannot delete design');
const erased=erase(p,new Set([item.id]));assert.equal(materialize(room,erased).length,0);
assert.throws(()=>paintSafetyWall(room,p,[item],2,3,()=>String(++n)),/保护带/);
assert.throws(()=>paintSafetyWall(room,p,[item],41,3,()=>String(++n)),/出入口/);
assert.throws(()=>validateSafetyWalls(room,move(p,new Set([item.id]),.25,0)),/无效/);
for(const change of [{terrainType:'unknown'},{terrainTypeVersion:2},{roomId:'other'},{gameVisible:true},{wallActions:true},{terrainGroup:'body'},{w:2}]){const bad=structuredClone(p);Object.assign(bad.added[0],change);assert.throws(()=>validateSafetyWalls(room,bad));}
const duplicate=structuredClone(p);duplicate.added.push({...duplicate.added[0],id:'new:duplicate'});assert.throws(()=>validateSafetyWalls(room,duplicate),/重复/);
assert.doesNotThrow(()=>validateSafetyWalls(room,{changes:{},added:[{id:'new:old-collision',role:'collision',visible:false}]}),'old invisible collisions retain their old interpretation');
const payload={schema:'windward-terrain-draft/v1',revision:'test',reviewStatus:'draft-not-applied-to-unity',rooms:{[room.id]:{roomId:room.id,sourceFingerprint:'test',patch:p,unitySafetyWallPlan:safetyWallPlan(room,[item],'sha')}}};
let saved;
const cloud=new CloudDraft({fetcher:async(url,options)=>{if(options?.body)saved=JSON.parse(options.body).payload;return{ok:true,headers:new Headers({ETag:'1'}),json:async()=>options?.body?{id:'isolated-test'}:saved};}});
await cloud.save(payload,'baseline');const loaded=validateCloudDraft(data,await cloud.load('isolated-test'),validatePatch);assert.deepEqual(loaded.rooms[room.id].patch,p);assert.deepEqual(JSON.parse(JSON.stringify(payload)).rooms[room.id].unitySafetyWallPlan.cells,[[0,3]]);
// Exact two-room candidate generated from current adopted patches. Never edits the baseline.
if(process.argv.includes('--candidate')){
 const read=name=>JSON.parse(fs.readFileSync(new URL('../client/src/pages/terrain-studio/data/'+name,import.meta.url),'utf8'));
 const source=read('rooms.json'),baseline=read('unity-baseline.json'),result={schema:'windward-terrain-draft/v1',revision:source.revision,reviewStatus:'draft-not-applied-to-unity',rooms:{}};
 for(const [name,count] of [['PrologueA',18],['MoveWithCloud',24]]){
  const r=source.rooms.find(r=>r.name===name),row=structuredClone(baseline.rooms[r.id]);
  for(let y=0;y<count;y++)row.patch.added.push(createSafetyWall(r,0,y,`${r.id}:safety-left:${y}`));
  row.unitySafetyWallPlan=safetyWallPlan(r,row.patch.added.filter(isSafetyWall),row.unitySceneSha256Current);result.rooms[r.id]=row;
 }
 const out=new URL('../../../implementation/transparent-safety-wall-20261111/design-candidate.json',import.meta.url);
 fs.writeFileSync(out,JSON.stringify(result,null,2)+'\n');
}
console.log('Safety terrain: paint/erase, isolated history, picker, hide, validation, legacy compatibility, draft transport and JSON roundtrip passed. Cloud transport uses an isolated in-memory fixture; no online write.');
