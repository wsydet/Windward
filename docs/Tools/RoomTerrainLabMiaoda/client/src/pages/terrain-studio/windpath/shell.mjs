// Fixed authoring data is compared independently of JSON property order.
function same(a,b) {
  if (a===b) return true
  return a && b && typeof a==='object' && typeof b==='object' &&
    Array.isArray(a)===Array.isArray(b) && Object.keys(a).length===Object.keys(b).length &&
    Object.keys(a).every(k=>Object.prototype.hasOwnProperty.call(b,k) && same(a[k],b[k]))
}

export function validate(route,base,board) {
  function check(ok,msg) { if (!ok) throw Error(msg) }
  const {rooms,edges,...identity}=route
  const {rooms:original,edges:unused,...expected}=base
  check(same(identity,expected) && Array.isArray(rooms) && rooms.length===29 &&
    new Set(rooms.map(r=>r.id)).size===29,'请选择风径新路线的 29 房间 JSON')
  check(Array.isArray(edges) && edges.length<=original.reduce((n,r)=>n+r.ports.length,0)/2,'连接数量异常')
  for (const edge of edges) check(same(Object.keys(edge).sort(),['a','ap','b','bp']),'连接格式错误')
  const kinds='solid platform mechanism hazard spawn checkpoint pickup decoration guide wall'.split(' ')
  for (const {x,y,objects,...fixed} of rooms) {
    const ref=original.find(r=>r.id===fixed.id)
    check(ref,'未知房间')
    const {x:rx,y:ry,objects:old,...fields}=ref
    check(same(fixed,fields),ref.code+' 房间信息或接口已改变')
    check([x,y].every(v=>Number.isInteger(v) && Math.abs(v)<=100000),ref.code+' 房间坐标无效')
    check(Array.isArray(objects) && objects.length<=2000,ref.code+' 对象列表异常')
    const seen=new Set()
    for (const obj of objects) {
      const {id,kind,name,x,y,w,h,...extra}=obj
      const prev=old.find(o=>o.id===id)
      check(!seen.has(id) && (prev || typeof id==='string' && /^web-[1-9]\d*$/.test(id)),ref.code+' 对象编号无效或重复')
      seen.add(id)
      check(kinds.includes(kind) && typeof name==='string' && name.trim() && name.length<=256 && !/[<>]/.test(name),ref.code+' 对象类型或名称无效')
      if (prev?.locked || prev?.kind==='wall') check(same(obj,prev),ref.code+' 保护对象已改变')
      else check(kind!=='wall' && (prev ? same(obj,{...prev,x,y,w,h,name}) : !Object.keys(extra).length),ref.code+' 对象来源无效')
      check([x,y,w,h].every(Number.isFinite) && w>0 && h>0,ref.code+' 对象尺寸无效')
      if (prev && x===prev.x && y===prev.y && w===prev.w && h===prev.h) continue
      check(x>=0 && y>=0 && x+w<=ref.w+1e-6 && y+h<=ref.h+1e-6,ref.code+' 对象越界')
      check(!ref.ports.some(p=>x<p.x+p.w && p.x<x+w && y<p.y+p.h && p.y<y+h),ref.code+' 对象遮挡接口')
    }
    check(old.every(o=>!o.locked && o.kind!=='wall' || seen.has(o.id)),ref.code+' 缺少保护对象')
  }
  const error=board(null,{getRoute:()=>route})
  check(!error,error)
}

export function start(base,board,room) {
  const $=id=>document.getElementById(id)
  let current=base,saved=base,id=base.rooms[0].id,view,mode,timer
  const past=[],future=[]
  for (const [theme,label] of Object.entries({Prologue:'序章',Forest:'森林',Summit:'山顶'})) {
    const group=document.createElement('optgroup')
    group.label=label
    for (const r of base.rooms.filter(r=>r.theme===theme)) group.append(new Option(r.code+' · '+r.name,r.id))
    $('rooms').append(group)
  }
  function toast(message) {
    clearTimeout(timer)
    $('notice').textContent=message
    timer=setTimeout(()=>$('notice').textContent='',4200)
  }
  function update() {
    $('rooms').value=id
    $('undo').disabled=!past.length
    $('redo').disabled=!future.length
    const reached=new Set([id])
    for (const key of reached) for (const {a,b} of current.edges) {
      if (a===key) reached.add(b)
      if (b===key) reached.add(a)
    }
    $('links').textContent=current.edges.length+' 条连接 · '+(reached.size===29?'全线连通':'当前连通 '+reached.size+'/29')
    $('state').textContent=current!==saved?'已修改 · 未导出':current===base?'原始副本':'已导出或导入'
    $('state').className=current!==saved?'dirty':''
  }
  function commit(next,label) {
    try {
      validate(next,base,board)
      if (new Blob([JSON.stringify(next)]).size>8000000) throw Error('路线超过 8 MB')
    }
    catch(e) { toast(e.message); return false }
    past.push({route:current,label})
    if (past.length>100) past.shift()
    future.length=0
    current=next
    update()
    toast(label)
    return true
  }
  function history(from,to,verb) {
    if (!from.length) return
    const {route,label}=from.pop()
    to.push({route:current,label})
    current=route
    update()
    view.refresh()
    toast(verb+label)
  }
  const api={getRoute:()=>current,getId:()=>id,commit,toast,
    select(key){ id=key; update() },
    open(key){ api.select(key); show('room') }}
  function show(key) {
    view?.destroy()
    mode=key
    for (const k of ['board','room']) $(k).setAttribute('aria-pressed',String(k===mode))
    view=(key==='board'?board:room)($('host'),api)
  }
  $('rooms').onchange=e=>{api.select(e.target.value); view.refresh()}
  $('board').onclick=()=>show('board')
  $('room').onclick=()=>show('room')
  $('undo').onclick=()=>history(past,future,'撤销 · ')
  $('redo').onclick=()=>history(future,past,'重做 · ')
  $('help').onclick=()=>$('guide').showModal()
  $('import').onclick=()=>$('file').click()
  $('file').onchange=async e=>{
    const file=e.target.files[0]
    e.target.value=''
    if (!file) return
    try {
      if (file.size>8000000) throw Error('文件超过 8 MB')
      const next=JSON.parse((await file.text()).replace(/^\uFEFF/,''))
      if (commit(next,'导入路线')) {
        saved=current
        update()
        show(mode)
      }
    } catch { toast('无法读取文件，请检查 JSON 格式和大小（最多 8 MB）') }
  }
  $('export').onclick=()=>{
    const link=document.createElement('a')
    link.download='Windpath-'+Date.now()+'.json'
    link.href=URL.createObjectURL(new Blob([JSON.stringify(current)],{type:'application/json'}))
    link.click()
    setTimeout(()=>URL.revokeObjectURL(link.href),30000)
    saved=current
    update()
    toast('已请求下载，请确认 JSON 已保存')
  }
  window.addEventListener('keydown',e=>{
    if ($('guide').open) return
    if (e.key==='Escape' && window!==window.parent) e.preventDefault()
    if (e.target.matches?.('input,textarea,[contenteditable]') || !(e.ctrlKey||e.metaKey)) return
    const key=e.key.toLowerCase()
    if (key!=='z' && key!=='y') return
    e.preventDefault()
    $(key==='y'||e.shiftKey?'redo':'undo').click()
  })
  window.addEventListener('beforeunload',e=>{
    if (current!==saved) { e.preventDefault(); e.returnValue='' }
  })
  update()
  show('board')
}
