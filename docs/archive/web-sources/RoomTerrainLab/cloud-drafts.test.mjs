import test from 'node:test';
import assert from 'node:assert/strict';
import {draftApi} from './worker/draft-api.mjs';
import {CloudDraft,validateCloudDraft} from './web/cloud-drafts.mjs';
class Bucket {
  rows=new Map(); serial=0;
  async get(key){return this.rows.get(key)??null}
  async put(key,text,options){
    const old=this.rows.get(key),match=options.onlyIf.get('If-Match');
    if(match&&old?.httpEtag!==match||options.onlyIf.get('If-None-Match')==='*'&&old)return null;
    const row={httpEtag:'"'+(++this.serial)+'"',text:async()=>text};this.rows.set(key,row);return row;
  }
}
const payload=()=>({schema:'windward-terrain-draft/v1',revision:'test',rooms:{r:{roomId:'r',sourceFingerprint:'source',patch:{changes:{},added:[],notes:'draft'}}},reviewStatus:'draft-not-applied-to-unity'});
function setup(){const bucket=new Bucket();return {bucket,fetcher:(path,init={})=>draftApi(new Request('https://studio.example'+path,{...init,headers:{Origin:'https://studio.example',...init.headers}}),bucket)}}
test('cloud draft survives a new client and preserves data; unrelated visitors have independent IDs',async()=>{
 const {fetcher,bucket}=setup(),a=new CloudDraft({fetcher}),p=payload();await a.save(p,'unity-1');const b=new CloudDraft({fetcher});assert.deepEqual((await b.load(a.id)).payload,p);assert.equal(b.etag,a.etag);
 const c=new CloudDraft({fetcher});await c.save(payload(),'unity-1');assert.notEqual(c.id,a.id);assert.equal(bucket.rows.size,2);
});
test('concurrent saves cannot silently overwrite; conflict can be saved as a new draft',async()=>{
 const {fetcher}=setup(),a=new CloudDraft({fetcher}),b=new CloudDraft({fetcher});await a.save(payload(),'unity-1');await b.load(a.id);
 const p=payload();p.rooms.r.patch.notes='newer';await a.save(p,'unity-1');await assert.rejects(b.save(payload(),'unity-1'),/其他页面更新/);
 assert.equal(b.conflict,true);assert.equal((await new CloudDraft({fetcher}).load(a.id)).payload.rooms.r.patch.notes,'newer');await b.save(payload(),'unity-1',{asNew:true});assert.notEqual(b.id,a.id);
});
test('no baseline mutation/list endpoint, malformed IDs, origin and applied data rejected',async()=>{
 const {bucket}=setup();const request=(path,method='GET',body,origin='https://studio.example')=>draftApi(new Request('https://studio.example'+path,{method,headers:{Origin:origin,'Content-Type':'application/json'},...(body?{body:JSON.stringify(body)}:{})}),bucket);
 assert.equal((await request('/api/drafts')).status,405);assert.equal((await request('/api/drafts/not-a-valid-id')).status,400);
 assert.equal((await request('/api/drafts','POST',{payload:payload()},'https://other.example')).status,403);
 const p=payload();p.reviewStatus='unity-applied-progress';assert.equal((await request('/api/drafts','POST',{payload:p})).status,400);assert.equal(bucket.rows.size,0);
});
test('cloud load validates frozen source identity before applying any room',()=>{
 const data={revision:'test',rooms:[{id:'r',current:{fingerprint:'source'}}]},p=payload();assert.deepEqual(validateCloudDraft(data,p,(_,x)=>x),p);p.rooms.r.sourceFingerprint='wrong';assert.throws(()=>validateCloudDraft(data,p,(_,x)=>x),/来源不匹配/);
});
