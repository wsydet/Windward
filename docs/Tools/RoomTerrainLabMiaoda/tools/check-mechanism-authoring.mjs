import assert from 'node:assert/strict';
import fs from 'node:fs';
import {enrichMechanismEditing} from '../client/src/pages/terrain-studio/legacy/mechanisms.mjs';
import {createMushroom, setSecretCoverage, applyMechanismAuthoring,
  validateMechanismAuthoring, mechanismAuthoringPlan} from '../client/src/pages/terrain-studio/legacy/mechanism-authoring.mjs';

const read = name => JSON.parse(fs.readFileSync(new URL('../client/src/pages/terrain-studio/data/' + name,
  import.meta.url), 'utf8'));
const data = enrichMechanismEditing(read('rooms.json'), read('mechanisms.json'));
const room = data.rooms.find(r => r.id === 'wwr-forest-ddcf6fc698203d14');
const mushroom = room.current.items.find(i => i.mechanismBinding?.kind === 'mushroom');
const secret = room.current.items.find(i => i.mechanismBinding?.kind === 'secret-wall');
const patch = setSecretCoverage(room, {changes: {}, added: []}, secret.id,
  {x: secret.x, y: secret.y, w: 13, h: 7});
patch.added.push(createMushroom(mushroom.id, 37, 13, 'candidate-check'));
validateMechanismAuthoring(room, patch);
const materialize = p => applyMechanismAuthoring(room, p,
  room.current.items.map(i => ({...i, x: i.x + (p.changes[i.id]?.dx ?? 0),
    y: i.y + (p.changes[i.id]?.dy ?? 0)})).concat(p.added));
const items = materialize(patch), wall = items.find(i => i.id === secret.id);
assert.equal(wall.mechanismParts.length, 91);
assert.deepEqual(wall.mechanismParts[0].sourceSprite,
  secret.mechanismParts.find(p => p.matrix[4] === 0 && p.matrix[5] === 0).sourceSprite);
assert.deepEqual(items.find(i => i.id === mushroom.id), mushroom);
assert.deepEqual(mechanismAuthoringPlan(room, patch).creates[0].targetWorldPosition, [58, 33, 0]);
assert.deepEqual(materialize(JSON.parse(JSON.stringify(patch))), items);
const moved = structuredClone(patch); moved.changes[secret.id] = {dx: 2, dy: -1};
assert.deepEqual([materialize(moved).find(i => i.id === secret.id).x,
  materialize(moved).find(i => i.id === secret.id).y], [secret.x+2, secret.y-1]);
for (const mutate of [
  p => {p.added[0].mechanismCreation.templateId = 'unknown';},
  p => {p.added[0].mechanismCreation.stableId = mushroom.mechanismBinding.stableId;},
  p => {p.added[0].w = 2;},
  p => {p.added[0].mechanismBinding = {kind: 'mushroom'};},
  p => {p.secretWallEdits[mushroom.id] = p.secretWallEdits[secret.id];},
  p => {p.secretWallEdits[secret.id].w = 2.5;},
]) {
  const bad = structuredClone(patch); mutate(bad);
  assert.throws(() => validateMechanismAuthoring(room, bad));
}
console.log('Mechanism authoring: native coverage, independent creation, world conversion, move, round-trip and 6 rejection checks passed.');

const {installForest29,forest29Catalog} = await import('../client/src/pages/terrain-studio/legacy/forest29.mjs');
const rules=read('terrain-rules.json');installForest29(data,rules,read('forest1-29.json'));
forest29Catalog('forest1-29').category='Terrain';
const camouflage=setSecretCoverage(room,{changes:{},added:[]},secret.id,
  {x:1,y:1,w:9,h:8},'terrain-camouflage','forest1-29');
validateMechanismAuthoring(room,camouflage);
const cover=materialize(camouflage).find(i=>i.id===secret.id);
assert.equal(cover.order,100000);assert.equal(cover.secretCamouflage,true);
assert(cover.mechanismParts.every(p=>p.unityTile && p.terrainGroup==='forest1-29'));
assert.deepEqual(materialize(JSON.parse(JSON.stringify(camouflage))),materialize(camouflage));
const invalid=structuredClone(camouflage);invalid.secretWallEdits[secret.id].group='unknown';
assert.throws(()=>validateMechanismAuthoring(room,invalid));
console.log('Camouflage sorting, native tiles, round-trip and invalid library rejection passed.');

// Empty native walls can use registered camouflage, while native nine-slice still requires source pixels.
const emptyRoom=structuredClone(data.rooms.find(r=>r.name==='MushroomForest')); // Isolated empty-visual fixture, independent of adopted room art.
const emptyWall=emptyRoom.current.items.find(i=>i.mechanismBinding?.kind==='secret-wall');
emptyWall.mechanismParts=[];
assert.equal(emptyWall.mechanismParts.length,0);
assert.throws(()=>setSecretCoverage(emptyRoom,{changes:{},added:[]},emptyWall.id,{x:1,y:0,w:6,h:29}));
const emptyPatch=setSecretCoverage(emptyRoom,{changes:{},added:[]},emptyWall.id,{x:1,y:0,w:6,h:29},'terrain-camouflage','forest1-29');
validateMechanismAuthoring(emptyRoom,emptyPatch);
const emptyCover=applyMechanismAuthoring(emptyRoom,emptyPatch,emptyRoom.current.items).find(i=>i.id===emptyWall.id);
assert.equal(emptyCover.id,emptyWall.id);assert.equal(emptyCover.mechanismBinding.globalObjectId,emptyWall.mechanismBinding.globalObjectId);
assert.equal(emptyCover.order,100000);assert(emptyCover.mechanismParts.length>=6*29);
assert.deepEqual(applyMechanismAuthoring(emptyRoom,JSON.parse(JSON.stringify(emptyPatch)),emptyRoom.current.items),applyMechanismAuthoring(emptyRoom,emptyPatch,emptyRoom.current.items));
console.log('Empty native wall: camouflage, identity, JSON round-trip and nine-slice rejection passed.');
