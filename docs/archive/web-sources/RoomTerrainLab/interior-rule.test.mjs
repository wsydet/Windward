import test from 'node:test';import assert from 'node:assert/strict';import fs from 'node:fs';
import{configureTerrainRules,interiorRuleResult}from'./web/terrain-rules.mjs?v=interior-20261103-r1';
import{blank,materialize,configureTerrainRules as configureCore}from'./web/core.mjs';
import{fillRuleTerrain}from'./web/terrain-placement.mjs';
const data=JSON.parse(fs.readFileSync(new URL('./web/rooms.json',import.meta.url))),catalog=JSON.parse(fs.readFileSync(new URL('./web/terrain-rules.json',import.meta.url)));
configureTerrainRules(catalog);configureCore(catalog);const room=data.rooms.find(r=>r.name==='FirstStep'),binding=catalog.rooms[room.id];
test('explicit interior survives isolated and corner neighborhoods and JSON roundtrip',()=>{
 let p=fillRuleTerrain(room,blank(),materialize(room,blank()),{x:100,y:100,w:2,h:2},binding.group,data.tiles,()=>crypto.randomUUID(),'interior');
 const output=materialize(room,JSON.parse(JSON.stringify(p))),body=output.filter(i=>i.layer===binding.bodyLayer&&i.x>=100&&i.y>=100);
 assert.equal(body.length,4);assert.ok(body.every(i=>i.tile===catalog.groups[binding.group].table[255]&&i.terrainFill==='interior'&&i.unityRuleAsset.endsWith('-Interior-Aligned-'+binding.bodyLayer+'.asset')));
 assert.equal(output.filter(i=>i.layer===binding.collisionLayer&&i.x>=100&&i.y>=100).length,4);
 assert.deepEqual(output.filter(i=>i.x<100||i.y<100),materialize(room,blank()).filter(i=>i.x<100||i.y<100));
});
test('interior uses each material existing full center sprite, with no art synthesis',()=>{
 for(const [group,g]of Object.entries(catalog.groups)){let fill=interiorRuleResult(group);assert.equal(fill.tile,g.table[255]);assert.equal(fill.sprite,catalog.tiles[fill.tile].sprite);assert.equal(fill.terrainFill,'interior')}
});
