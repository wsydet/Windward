import fs from 'node:fs';
import {data} from '../two-room-edit-20261105/bootstrap.mjs';
import {forest29Result,forest29Seed} from '../../docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/forest29.mjs';
const E='docs/implementation/evidence/rest-top-exit-r2-20261106/';
const cells=JSON.parse(fs.readFileSync(E+'joint-body-cells.json','utf8'));
const key=(x,y)=>`${x},${y}`,occ=new Set(cells.map(c=>key(c.x,c.y))),dirs=[[1,0],[0,1],[-1,0],[0,-1],[1,1],[-1,1],[-1,-1],[1,-1]];
const rows=cells.filter(c=>c.select).map(c=>{const mask=dirs.reduce((m,[x,y],i)=>m|(occ.has(key(c.x+x,c.y+y))?1<<i:0),0);const p=forest29Result(mask,forest29Seed(c.room,c.x,c.y),'forest1-29',{version:2,interior:'quiet'});return {...c,mask,entry:p.terrainVariant,unsupported:p.terrainUnsupportedMask??null};});
fs.writeFileSync(E+'joint-rule-selection.json',JSON.stringify(rows,null,2));console.log({cells:rows.length,unsupported:rows.filter(x=>x.unsupported!==null)});
