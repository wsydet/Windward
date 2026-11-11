import {resolveSavedUnityPatch} from './saved-unity.mjs';
export function validateCloudDraft(data,payload,validate){
  if(payload?.schema!=='windward-terrain-draft/v1'||payload.revision!==data.revision||payload.reviewStatus!=='draft-not-applied-to-unity'||!payload.rooms)throw Error('云端草稿格式不匹配');
  let result=structuredClone(payload);
  for(let [id,row]of Object.entries(result.rooms)){
    let source=data.rooms.find(r=>r.id===id);
    if(!source||row.roomId!==id||row.sourceFingerprint!==source.current.fingerprint)throw Error('云端草稿来源不匹配：'+(row.name??id));
    row.patch=validate(source,resolveSavedUnityPatch(data,row.patch));
  }
  return result;
}
export class CloudDraft {
  constructor({fetcher=fetch,onState=()=>{}}={}){this.fetcher=fetcher;this.onState=onState;this.id=null;this.etag=null;this.busy=false;this.conflict=false}
  async load(id){let response=await this.fetcher('/api/drafts/'+encodeURIComponent(id),{cache:'no-store'});let body=await response.json();if(!response.ok)throw Error(body.error||'读取草稿失败');this.id=id;this.etag=response.headers.get('ETag');return body}
  async save(payload,baseSnapshot,{asNew=false}={}){
    if(this.busy)throw Error('云端正在保存，请稍后再试');
    if(this.conflict&&!asNew)throw Error('草稿已被其他页面更新，请另存新草稿或导出JSON');
    this.busy=true;this.onState('saving');
    try{
      let id=asNew?null:this.id;
      let response=await this.fetcher('/api/drafts'+(id?'/'+id:''),{method:id?'PUT':'POST',headers:{'Content-Type':'application/json',...(id?{'If-Match':this.etag}:{})},body:JSON.stringify({payload,baseSnapshot})});
      let body=await response.json();if(!response.ok){if(response.status===412)this.conflict=true;throw Error(body.error||'云端保存失败')}
      this.id=body.id;this.etag=response.headers.get('ETag');this.conflict=false;this.onState('saved');return body;
    }catch(e){this.onState('error',e.message);throw e}finally{this.busy=false}
  }
}
