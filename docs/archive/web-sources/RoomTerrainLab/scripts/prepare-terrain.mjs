import {cpSync,existsSync,mkdirSync,readFileSync,readdirSync} from 'node:fs';
import path from 'node:path';
const root=process.cwd(),source=path.join(root,'web'),target=path.join(root,'public/studio');
const baseline=JSON.parse(readFileSync(path.join(source,'unity-baseline.json'),'utf8'));
if(baseline.reviewStatus!=='unity-applied-progress'||!baseline.snapshotId||Object.keys(baseline.rooms).length<5)throw Error('Missing adopted Unity baseline');
if(existsSync(path.join(source,'local-progress')))throw Error('Do not publish the private local-progress directory');
mkdirSync(target,{recursive:true});
for(const name of readdirSync(source))cpSync(path.join(source,name),path.join(target,name),{recursive:true});
console.log('Prepared terrain studio and published Unity baseline',baseline.snapshotId);
