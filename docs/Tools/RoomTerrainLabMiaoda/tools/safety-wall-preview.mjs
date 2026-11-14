// Ephemeral local QA shell. Uses the real editor modules with isolated draft transport;
// does not contact Miaoda, read browser storage, or impersonate production asset validation.
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import ts from 'typescript';
const root=path.resolve('client/src/pages/terrain-studio'),drafts=new Map();
const platform=`let files={};export async function prepareAssets(){for(const n of ${JSON.stringify(fs.readdirSync('client/src/pages/terrain-studio/data').filter(n=>n.endsWith('.json')))})files[n]=await(await fetch('/data/'+n)).json()}export function platformJson(n){return structuredClone(files[n])}export async function platformFetch(url,init={}){return fetch(url,init)}export function draftUrl(id){return location.origin+'/?draft='+id+location.hash}export function logError(e){console.error(e)}`;
const server=http.createServer(async(req,res)=>{
 try{
  const url=new URL(req.url,'http://127.0.0.1');let name=decodeURIComponent(url.pathname);
  if(name.startsWith('/api/drafts')){
   let id=name.split('/')[3];if(req.method==='POST'||req.method==='PUT'){let body='';for await(const chunk of req)body+=chunk;const value=JSON.parse(body);id??=crypto.randomUUID();drafts.set(id,value);res.writeHead(200,{'Content-Type':'application/json',ETag:'1'});res.end(JSON.stringify({id}));return;}
   res.writeHead(drafts.has(id)?200:404,{'Content-Type':'application/json',ETag:'1'});res.end(JSON.stringify(drafts.get(id)??{error:'not found'}));return;
  }
  if(name==='/'){res.setHeader('Content-Type','text/html; charset=utf-8');res.end('<!doctype html><meta charset="utf-8"><title>Safety wall local QA</title><link rel="stylesheet" href="/legacy/style.css"><link rel="stylesheet" href="/workbench.css"><div class="terrain-studio">'+fs.readFileSync(path.join(root,'studio.html'),'utf8')+'</div><script type="module" src="/legacy/app.js"></script>');return;}
  if(name==='/platform'){res.setHeader('Content-Type','text/javascript');res.end(platform);return;}
  if(['/unity-blueprint','/workbench-layout'].includes(name)){res.setHeader('Content-Type','text/javascript');res.end(ts.transpileModule(fs.readFileSync(path.join(root,name+'.ts'),'utf8'),{compilerOptions:{module:ts.ModuleKind.ESNext,target:ts.ScriptTarget.ES2022}}).outputText);return;}
  const file=path.resolve(root,'.'+name);if(!file.startsWith(root+path.sep)||!fs.existsSync(file)){res.writeHead(404);res.end();return;}
  res.setHeader('Content-Type',file.endsWith('.json')?'application/json':file.endsWith('.css')?'text/css':file.endsWith('.mjs')||file.endsWith('.js')?'text/javascript':'application/octet-stream');fs.createReadStream(file).pipe(res);
 }catch(e){res.writeHead(500);res.end(String(e));}
});
server.listen(8911,'127.0.0.1',()=>console.log('Isolated editor QA: http://127.0.0.1:8911'));
