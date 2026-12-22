// Node 16+. Narrow reader for Windpath's text-serialized scenes, never writes Assets.
import {readFileSync, readdirSync, mkdirSync, writeFileSync} from 'node:fs'
import {fileURLToPath} from 'node:url'
import {resolve} from 'node:path'
import assert from 'node:assert/strict'

const app = fileURLToPath(new URL('../', import.meta.url))
const root = resolve(app,'../../..')
const base = 'Assets/Game/Development/Windward/LevelAuthoring/Windpath'
const read = path => readFileSync(resolve(root,path),'utf8').replace(/\r/g,'')
const field = (s,k) => new RegExp('^ *'+k+': *(.*)$','m').exec(s)?.[1]
const numbers = s => [...s.matchAll(/\b[xyzw]: ([^,}]+)/g)].map(m=>Number(m[1]))
const vec = (s,k) => numbers(field(s,k))
const ref = (s,k) => field(s,k).match(/fileID: (-?\d+)/)[1]
const decode = s => s.startsWith('"') ? JSON.parse(s.replace(/\\x/g,'\\u00')) : s
const round = n => +n.toFixed(5)
const graph = read(base+'/Prologue/Graph.asset')
const definitions = new Map()
for(const theme of ['Prologue','Forest','Summit']){
  for(const entry of readdirSync(resolve(root,base,theme),{withFileTypes:true})){
    if(!entry.isDirectory() || !/^[PFS][\dA-E]+$/.test(entry.name)) continue
    const path = base+'/'+theme+'/'+entry.name+'/Room.asset'
    definitions.set(field(read(path+'.meta'),'guid'),{theme,path})
  }
}

function scene(room,src){
  const entities = new Map(), transforms = new Map()
  for(const [,type,id,s] of src.matchAll(/^--- !u!(\d+) &(\d+)\n([^]*?)(?=^--- |(?![^]))/gm)){
    if(!['1','4','60','61','114'].includes(type)) continue
    const key = type==='1' ? id : ref(s,'m_GameObject')
    if(!entities.has(key)) entities.set(key,{boxes:[],scripts:[],data:{}})
    const go = entities.get(key)
    if(type==='1') go.name=decode(field(s,'m_Name'))
    if(type==='4'){
      transforms.set(id,s)
      go.transform=id
    }
    if(type==='114'){
      go.scripts.push(field(s,'m_EditorClassIdentifier').split('.').pop())
      for(const k of ['_checkpointId','_pickupId','_sourceId','_direction','_up']){
        const value=field(s,k)
        if(value) go.data[k.slice(1)]=decode(value)
      }
      if(field(s,'_recoveryPosition')){
        const [u,v]=vec(s,'_recoveryPosition')
        go.data.recovery=[round(u-room.x),round(-v-room.y)]
      }
    }
    if(type==='60'||type==='61') go.boxes.push({id,s,type})
  }
  function project(id,x,y){
    if(id==='0') return [round(x-room.x),round(-y-room.y)]
    const t=transforms.get(id)
    const [sx,sy]=vec(t,'m_LocalScale'), [px,py]=vec(t,'m_LocalPosition')
    const [qx,qy,z,w]=vec(t,'m_LocalRotation')
    assert(!qx && !qy)
    const a=1-2*z*z, b=2*w*z
    return project(ref(t,'m_Father'),px+a*x*sx-b*y*sy,py+b*x*sx+a*y*sy)
  }
  for(const {name,boxes,transform,scripts,data} of entities.values()){
    if(name==='RoomCameraBoundary') continue
    const tag=scripts.join(' ')
    const parts=[]
    for(const {id,s,type} of boxes){
      const [ox,oy]=vec(s,'m_Offset')
      let vertices
      if(type==='60'){
        vertices=[...s.split('m_Paths:')[1].matchAll(/\{x: [^}]+\}/g)].map(m=>numbers(m[0]))
      }else{
        const [w,h]=vec(s,'m_Size')
        vertices=[[-w/2,-h/2],[w/2,-h/2],[w/2,h/2],[-w/2,h/2]]
      }
      const pts=vertices.map(([u,v])=>project(transform,ox+u,oy+v))
      const xs=pts.map(p=>p[0]), ys=pts.map(p=>p[1])
      const x=Math.min(...xs), y=Math.min(...ys)
      const w=round(Math.max(...xs)-x), h=round(Math.max(...ys)-y)
      assert(w>0 && h>0,name)
      if(name.startsWith('__RoomPortal_')){
        const [,side,index]=name.split('Portal_')[1].match(/^(\w+)_(\d+)$/)
        const port=room.ports.find(p=>p.id===side+'/'+index)
        assert(port,name)
        Object.assign(port,{x:side==='Left'?0:side==='Right'?room.w-1:x,
          y:side==='Bottom'?room.h-2:side==='Top'?0:y,w,h:side==='Bottom'?2:h})
        continue
      }
      const kind=/ProtectionPiece/.test(tag)?'wall':
        /Checkpoint/.test(tag)?'checkpoint':/Pickup/.test(tag)?'pickup':
        /ContactTrap/.test(tag)?'hazard':
        /Mushroom|Dandelion|CarrierMotion|TranslationSupport|WindField|Current|Skiff|UnlockZone|FerryLimit/.test(tag)
        ||field(s,'m_IsTrigger')==='1'?'mechanism':
        field(s,'m_UsedByEffector')==='1'?'platform':'solid'
      const obj={id,kind,name,x,y,w,h}
      if(scripts.length) obj.scripts=scripts
      if(Object.keys(data).length) obj.source=data
      if(kind==='wall') obj.locked=true
      if(field(s,'m_Enabled')==='0') obj.disabled=true
      if(type==='60'||new Set(xs).size>2)
        obj.points=pts.map(([u,v])=>[round((u-x)/w),round((v-y)/h)])
      obj.gameObject=ref(s,'m_GameObject')
      parts.push(obj)
    }
    if(parts.length>1 && /Skiff|Dandelion/.test(tag)){
      const x=Math.min(...parts.map(o=>o.x)), y=Math.min(...parts.map(o=>o.y))
      const w=round(Math.max(...parts.map(o=>o.x+o.w))-x)
      const h=round(Math.max(...parts.map(o=>o.y+o.h))-y)
      room.objects.push({...parts[0],x,y,w,h,parts:parts.map(o=>({
        id:o.id,x:round((o.x-x)/w),y:round((o.y-y)/h),w:round(o.w/w),h:round(o.h/h)
      }))})
    }else room.objects.push(...parts)
  }
}

// Local centres from WindpathSummit.Ridge.cs and .Crest.cs. Rings use marker bounds.
function runtime(room){
  const rings={S4:[[18,13],[29,12]],S6:[[21,9],[24,19],[43,9],[42,16],[65,9],[60,13]],S8:[[22,16]]}
  for(const [u,v] of rings[room.code]||[])
    room.objects.push({id:'ring-'+u,kind:'mechanism',name:'补翼环',runtime:true,x:u-2,y:room.h-v-2,w:4,h:4})
  // WindpathCanopy serialized radii and Recharge transforms. Crest uses
  // visible Current / Cornice / Rock sprite footprints, not player test bounds.
  const regions={
    F8:[['Recharge','补翼环',62,13,6,6]],
    F9:[['Recharge','补翼环',12.65,8.65,4.7,4.7],['Rotor','叶轮',18,13.5,2,2]],
    S7:[['Current','上升风带',11,2,22,18],['Cornice','顶刺',20,16.5,5,6.5,'hazard'],
        ['Rock','左雪脊',15,2,2,6,'hazard'],['Rock','右雪脊',29,2,2,7,'hazard']],
    S8:[['Hub','叶轮',3,5,2,2],['Current','上升风井',24,18,9,17],['Cornice','顶刺',24,36,9,2,'hazard']]
  }
  for(const [sourceName,name,x,bottom,w,h,kind='mechanism'] of regions[room.code]||[])
    room.objects.push({id:sourceName+x,sourceName,name,kind,x,y:round(room.h-bottom-h),w,h,runtime:true})
  const guides={S1:[[13,6],[27,10]],S2:[[12,6]],S5:[[12,5.5],[26,8],[30,13]],S7:[[14,11],[23.7,8]]}
  for(const [u,v] of guides[room.code]||[])
    room.objects.push({id:'guide-'+u,kind:'guide',name:'方向提示',runtime:true,x:u-1,y:room.h-v-.5,w:2,h:1})
  if(room.code==='S10'){
    room.objects.push({id:'summit',kind:'mechanism',name:'峰旗判定',runtime:true,x:23.5,y:12,w:1,h:12})
    room.objects.push({id:'exit',kind:'mechanism',name:'登顶出口',runtime:true,x:39,y:0,w:3,h:24})
  }
  if(room.code==='S8')
    room.objects.push({id:'jet',kind:'mechanism',name:'喷口风区',runtime:true,x:8,y:room.h-14,w:19,h:10})
}

const rooms=graph.split('  - room: ').slice(1).map(node=>{
  const guid=node.match(/guid: (\w+)/)[1]
  const {theme,path}=definitions.get(guid)
  const s=read(path)
  const [code,name]=decode(field(s,'_authoringTitle')).split(' ')
  const [x,bottom]=vec(node,'authoredWorldOrigin')
  const w=+field(s,'width'), h=+field(s,'height')
  const y=-bottom-h
  const room={id:field(s,'_roomId'),code,name,theme,x,y,w,h,guid,sceneGuid:field(s,'_contentSceneGuid'),ports:[],objects:[]}
  for(const p of s.split('  - side: ').slice(1)){
    if(field(p,'enabled')!=='1') continue
    const side=['Top','Bottom','Left','Right'][parseInt(p)]
    const slot=+field(p,'slot')
    const [u,v]=vec(p,'spawn')
    room.ports.push({id:side+'/'+slot,side:side.toLowerCase(),slot,passage:+field(p,'passage'),spawn:[round(u-x),round(-v-y)]})
  }
  const [u,v]=vec(s,'_defaultSpawn')
  room.objects.push({id:'spawn',name:'默认出生',kind:'spawn',x:round(u-x-.4),y:round(-v-y-.4),w:.8,h:.8})
  const content=path.replace('Room.asset','Content.unity')
  assert.equal(field(read(content+'.meta'),'guid'),room.sceneGuid)
  scene(room,read(content))
  runtime(room)
  assert(room.ports.every(p=>p.w>0),code)
  assert.equal(new Set(room.objects.map(o=>o.id)).size,room.objects.length)
  for(const o of room.objects) assert(o.x>=0 && o.y>=0 && o.x+o.w<=w && o.y+o.h<=h,code+' '+o.id)
  const labels={Shelf:'踏板',Rest:'存点',Current:'风场',Skiff:'渡舟',Mantis:'移动载具',flower:'蒲公英',
    'Ramp collider':'斜坡',Slope:'斜坡',Wall:'墙面',Rise:'高台',Bank:'岸台',Return:'回程台',East:'东岸',
    West:'西岸',Entry:'入口台',Landing:'落脚台',Bridge:'桥面',Rung:'阶梯',Step:'台阶',Gate:'闸门',
    Hatch:'顶口挡板',HatchStep:'出口踏板',Kick:'蹬墙面',Dash:'冲刺解锁',Glide:'滑翔解锁',Outlet:'出风口',
    Snowdrift:'雪堆',up:'竖弹菇',side:'斜弹菇',Cap:'弹菇',FlagRelay:'旗帜解锁',Bed:'底台'}
  const counts=new Map()
  for(const o of room.objects){
    if(o.runtime || o.kind==='spawn') continue
    o.sourceName=o.name
    const label=o.kind==='pickup'?'贴纸 '+o.source.pickupId:
      o.kind==='wall'?'保护墙':o.scripts?.includes('EntityTranslationSupport2D')&&code==='S3'?'移动云台':
      labels[o.name]||o.name
    const index=(counts.get(label)||0)+1
    counts.set(label,index)
    o.name=label+(index>1?' '+index:'')
  }
  return room
})
const edges=graph.split('  - fromRoom: ').slice(1).map(s=>{
  assert.equal(field(s,'bidirectional'),'1')
  return {a:s.split('\n')[0],ap:field(s,'fromPort'),b:field(s,'toRoom'),bp:field(s,'toPort')}
})
assert.equal(new Set(rooms.map(r=>r.id)).size,29)
assert.equal(edges.length,28)
const free=new Set(rooms.flatMap(r=>r.ports.map(p=>r.id+p.id)))
for(const {a,ap,b,bp} of edges){
  const anchor=(id,pid)=>{
    const r=rooms.find(r=>r.id===id)
    const p=r.ports.find(p=>p.id===pid)
    return [r.x+(p.side==='left'?0:p.side==='right'?r.w:p.x+p.w/2),
      r.y+(p.side==='top'?0:p.side==='bottom'?r.h:p.y+p.h/2)]
  }
  assert.deepEqual(anchor(a,ap),anchor(b,bp))
  assert(free.delete(a+ap)&&free.delete(b+bp))
}
assert.equal(free.size,0)
const route={schema:'windpath-web/v1',graphId:field(graph,'graphId'),rooms,edges}
const output=resolve(app,'client/src/pages/terrain-studio/windpath')
mkdirSync(output,{recursive:true})
writeFileSync(resolve(output,'route.json'),JSON.stringify(route,null,2)+'\n')
console.log(rooms.length,edges.length,rooms.flatMap(r=>r.objects).length)

