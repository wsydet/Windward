import fs from 'node:fs';
import {installForest29, forest29Result, forest29Seed} from '../../../../docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/forest29.mjs';
const {libraries} = JSON.parse(fs.readFileSync('Assets/Game/Development/Windward/CanonicalArt20261104/catalog.json'));
const requests = JSON.parse(fs.readFileSync(0,'utf8'));
const groups = new Set(requests.map(q => q.group));
for (const lib of libraries.filter(s => groups.has(s.id))) {
  installForest29({sprites:[],tiles:[]},{sprites:[],tiles:[],tileGroups:{},groups:{}},lib);
}
const result=requests.map(q=>{
  const seed=forest29Seed('wwr-forest-27d45be2ec25626f',...q.cell.slice(0,2));
  const pick=forest29Result(q.mask,seed,q.group,{version:2,interior:'quiet',virtualMask:q.virtual});
  return [q.id,pick];
});
process.stdout.write(JSON.stringify(Object.fromEntries(result)));
