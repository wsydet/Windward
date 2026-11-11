import fs from'node:fs';
import{calibrateRoom,rawItems}from'./dist/calibration.mjs';
import{blank,validatePatch}from'./dist/core.mjs';
const data=JSON.parse(fs.readFileSync(new URL('./dist/rooms.json',import.meta.url)));
const user=process.argv[2]?JSON.parse(fs.readFileSync(process.argv[2],'utf8')):null;
const rows=data.rooms.map(r=>{
 const previous=user?.rooms[r.id]?.patch??blank(),next=calibrateRoom(r,previous);validatePatch(r,next);
 const eligible=a=>a.filter(i=>['terrain','collision','decoration'].includes(i.role));
 const off=a=>eligible(a).filter(i=>Math.abs(i.x-Math.round(i.x))>1e-7||Math.abs(i.y-Math.round(i.y))>1e-7).length;
 const before=rawItems(r,previous),after=rawItems(r,next);
 for(let i of before){let n=after.find(v=>v.id===i.id);if(!n||i.w!==n.w||i.h!==n.h||i.sprite!==n.sprite||i.role!==n.role)throw Error('Content changed '+i.id);if(i.role==='reference'&&(i.x!==n.x||i.y!==n.y))throw Error('Reference moved')}
 if(JSON.stringify(next)!==JSON.stringify(calibrateRoom(r,next)))throw Error('Calibration not idempotent');
 if(JSON.stringify(previous.portEdits)!==JSON.stringify(next.portEdits))throw Error('Port edits changed');
 return{name:r.name,id:r.id,beforeOffGrid:off(before),afterOffGrid:off(after),...next.contentGridAudit};
});
const first=data.rooms.find(r=>r.name==='PrologueA');let aligned=user&&structuredClone(user);
if(aligned)for(let [id,row]of Object.entries(aligned.rooms)){let r=data.rooms.find(v=>v.id===id);row.patch=calibrateRoom(r,row.patch)}
let summary={rooms:rows.length,affected:rows.filter(r=>r.beforeOffGrid).length,remainingOffGrid:rows.reduce((n,r)=>n+r.afterOffGrid,0),rows};
if(aligned){let p=aligned.rooms[first.id].patch,old=user.rooms[first.id].patch;
 let copied=old.added.filter(i=>i.role==='terrain'&&i.x===1&&i.y>=19&&i.y<=22);
 if(copied.length!==4)throw Error('Expected user left column');
 for(let i of copied){let n=p.added.find(v=>v.id===i.id);if(JSON.stringify(i)!==JSON.stringify(n))throw Error('User integer column moved')}
 summary.firstRoom={copiedColumnUnchanged:copied.map(i=>({id:i.id,x:i.x,y:i.y})),portsPreserved:p.portEdits,deletedIdsPreserved:Object.keys(old.changes).filter(id=>old.changes[id].deleted).every(id=>p.changes[id]?.deleted),newItemIdsPreserved:old.added.every(i=>p.added.some(v=>v.id===i.id))};
 aligned.gridAlignmentNote='Integer grid calibration; source identities, layout edits and port overrides preserved; not applied to Unity';
}
if(process.argv[3]){fs.mkdirSync(process.argv[3],{recursive:true});fs.writeFileSync(process.argv[3]+'/audit.json',JSON.stringify(summary,null,2));if(aligned)fs.writeFileSync(process.argv[3]+'/PrologueA-aligned-draft.json',JSON.stringify(aligned,null,2))}
console.log(JSON.stringify({rooms:summary.rooms,affected:summary.affected,remainingOffGrid:summary.remainingOffGrid,first:summary.rows[0],column:summary.firstRoom?.copiedColumnUnchanged},null,2));
