const MAX_BYTES=16*1024*1024;
const validId=id=>/^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/.test(id);
const reply=(value,status=200,extra={})=>new Response(JSON.stringify(value),{status,headers:{'Content-Type':'application/json; charset=utf-8','Cache-Control':'no-store',...extra}});
export async function draftApi(request,bucket){
  const url=new URL(request.url),parts=url.pathname.split('/').filter(Boolean),id=parts[2];
  if(parts.length>3||id&&!validId(id))return reply({error:'草稿链接无效'},400);
  if(!bucket)return reply({error:'云端存储尚未连接，请先导出JSON保留编辑'},503);
  if(request.method==='GET'&&id){
    const object=await bucket.get('terrain-drafts/'+id);
    return object?new Response(await object.text(),{headers:{'Content-Type':'application/json; charset=utf-8','Cache-Control':'no-store',ETag:object.httpEtag}}):reply({error:'没有找到这份草稿'},404);
  }
  if(!['POST','PUT'].includes(request.method)||request.method==='POST'&&id||request.method==='PUT'&&!id)return reply({error:'不支持此操作'},405,{Allow:'GET, POST, PUT'});
  if(request.headers.get('Origin')!==url.origin)return reply({error:'请从本站保存草稿'},403);
  if(!request.headers.get('Content-Type')?.startsWith('application/json'))return reply({error:'需要JSON数据'},415);
  if(Number(request.headers.get('Content-Length'))>MAX_BYTES)return reply({error:'草稿超过16MB，请导出JSON'},413);
  let raw='',size=0;
  const decoder=new TextDecoder(),reader=request.body?.getReader();
  if(!reader)return reply({error:'缺少草稿'},400);
  for(;;){const {value,done}=await reader.read();if(done)break;size+=value.byteLength;if(size>MAX_BYTES){await reader.cancel();return reply({error:'草稿超过16MB，请导出JSON'},413)}raw+=decoder.decode(value,{stream:true})}raw+=decoder.decode();
  let input;try{input=JSON.parse(raw)}catch{return reply({error:'JSON格式错误'},400)}
  const payload=input?.payload;
  if(payload?.schema!=='windward-terrain-draft/v1'||typeof payload.revision!=='string'||!payload.rooms||Array.isArray(payload.rooms)||typeof payload.rooms!=='object'||Object.keys(payload.rooms).length>100||payload.reviewStatus!=='draft-not-applied-to-unity')return reply({error:'不是可保存的关卡草稿'},400);
  const key=id||crypto.randomUUID(),etag=request.headers.get('If-Match');
  if(id&&!etag)return reply({error:'缺少草稿版本，请重新打开草稿链接'},428);
  const document={id:key,updatedAt:new Date().toISOString(),baseSnapshot:input.baseSnapshot??null,payload};
  const conditions=new Headers(id?{'If-Match':etag}:{'If-None-Match':'*'});
  const saved=await bucket.put('terrain-drafts/'+key,JSON.stringify(document),{httpMetadata:{contentType:'application/json'},onlyIf:conditions});
  if(!saved)return reply({error:'这份草稿已在其他页面更新。请先导出当前JSON，再重新打开链接，或另存新草稿。'},412);
  return reply({id:key,updatedAt:document.updatedAt},id?200:201,{ETag:saved.httpEtag});
}
