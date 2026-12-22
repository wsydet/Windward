export function mountRoom(host, api) {
  const kinds = {
    solid: ['地形','#85b7cd',5,2,''], platform: ['单向台','#73e2b1',4,.5,'↑'],
    mechanism: ['机关','#ffb966',2,2,'⚙'], hazard: ['危险区','#ff818b',3,1,'▲'],
    spawn: ['出生点','#84ebf9',1,2,'⚑'], checkpoint: ['存档点','#bda3ff',1,2,'⚐'],
    pickup: ['收集物','#ffe06f',1,1,'◆'], decoration: ['装饰','#9ec19a',2,2,'✦'],
    wall: ['边墙','#536e81'], guide: ['引导','#d9dae5',1,1,'?']
  }
  function el(parent, tag, cls='', text='') {
    const node = document.createElement(tag)
    node.className = cls
    node.textContent = text
    parent.append(node)
    return node
  }
  function button(parent, text, action) {
    const b = el(parent,'button','',text)
    b.type = 'button'
    b.onclick = action
    return b
  }
  const root = el(host,'div','wp-room')
  const bar = el(root,'div','wr-bar')
  const title = el(bar,'strong')
  const grid = button(bar,'网格 ✓',()=>{
    world.classList.toggle('wr-plain')
    grid.textContent = world.classList.contains('wr-plain') ? '网格' : '网格 ✓'
  })
  const snap = el(bar,'select')
  snap.title = '移动与缩放步长'
  for (const s of [.25,.125,.5,1]) el(snap,'option','','吸附 '+s+' 格').value = s
  button(bar,'−',()=>zoom(.8))
  const percent = el(bar,'span')
  button(bar,'＋',()=>zoom(1.25))
  button(bar,'适配',fit)
  const stage = el(root,'div','wr-stage')
  stage.tabIndex = 0
  const world = el(stage,'div','wr-world')
  const status = el(root,'div','wr-status')
  const side = el(root,'div','wr-side')
  el(side,'strong','','添加对象')
  const palette = el(side,'div','wr-palette')
  for (const [kind,[name,color]] of Object.entries(kinds)) {
    if (kind === 'wall') continue
    button(palette,'＋ '+name,()=>add(kind)).style.color = color
  }
  const list = el(side,'select')
  list.title = '选择房内对象（含重叠对象）'
  list.onchange = ()=>{
    selected = list.value || null
    const o = current()
    if (o) {
      cx = o.x+o.w/2
      cy = o.y+o.h/2
    }
    render()
    stage.focus()
  }
  const inspector = el(side,'div','wr-inspector')
  let room, selected, drag, scale, cx, cy, factor
  const current = ()=>room.objects.find(o=>o.id===selected)
  const fixed = o=>o.locked || o.kind==='wall'
  const round = n=>Math.round(n*1e6)/1e6
  const step = n=>round(Math.round(n/+snap.value)*+snap.value)
  const clamp = (v,max)=>Math.max(0,Math.min(v,max))

  function fit() {
    factor = 1
    cx = room.w/2
    cy = room.h/2
    position()
  }
  function position() {
    scale = Math.max(.1,Math.min((stage.clientWidth-44)/room.w,(stage.clientHeight-44)/room.h))*factor
    cx = clamp(cx,room.w)
    cy = clamp(cy,room.h)
    Object.assign(world.style,{
      width: room.w*scale+'px',height:room.h*scale+'px',
      left:stage.clientWidth/2-cx*scale+'px',top:stage.clientHeight/2-cy*scale+'px',
      fontSize:scale+'px'
    })
    percent.textContent = Math.round(factor*100)+'%'
  }
  function zoom(ratio,x=0,y=0) {
    if (drag) return
    const old = scale
    factor = Math.max(.5,Math.min(8,factor*ratio))
    position()
    cx += x/old-x/scale
    cy += y/old-y/scale
    position()
  }
  stage.onwheel = e=>{
    e.preventDefault()
    const rect = stage.getBoundingClientRect()
    zoom(e.deltaY<0?1.2:1/1.2,e.clientX-rect.left-rect.width/2,e.clientY-rect.top-rect.height/2)
  }
  function box(node,o) {
    Object.assign(node.style,{left:o.x+'em',top:o.y+'em',width:o.w+'em',height:o.h+'em'})
  }
  function describe(o) {
    return kinds[o.kind][0]+' · '+o.name+(fixed(o)?'（锁定）':'')
  }
  function draw() {
    world.replaceChildren()
    for (const o of room.objects) {
      const active = o.id===selected
      const area = ['mechanism','hazard','decoration'].includes(o.kind) && o.w*o.h>=24 && !o.parts?.length
      const node = el(world,'div','wr-item wr-'+o.kind+(active?' wr-active':'')+(area?' wr-area':''))
      box(node,o)
      node.dataset.id = o.id
      node.title = describe(o)
      node.style.color = kinds[o.kind][1]
      node.style.cursor = fixed(o)?'default':'move'
      const shape = el(node,'div','wr-shape')
      if (Array.isArray(o.points) && o.points.length>=3) {
        shape.style.clipPath = 'polygon('+o.points.map(p=>Number(p[0])*100+'% '+Number(p[1])*100+'%').join(',')+')'
        node.style.pointerEvents = 'none'
        shape.style.pointerEvents = 'auto'
      }
      if (Array.isArray(o.parts)) {
        for (const part of o.parts) {
          if (!part || ![part.x,part.y,part.w,part.h].every(Number.isFinite)) continue
          const child = el(node,'div','wr-part')
          Object.assign(child.style,{
            left:part.x*100+'%',top:part.y*100+'%',
            width:part.w*100+'%',height:part.h*100+'%'
          })
        }
      }
      el(node,'span','',kinds[o.kind][4])
      if (active && !fixed(o)) el(node,'i','wr-handle').title = '拖动调整宽高'
    }
    for (const p of room.ports) {
      const node = el(world,'div','wr-port')
      box(node,p)
      node.title = '接口 · '+p.id
    }
    status.textContent = '拖动对象移动 · 拖右下角改尺寸 · 滚轮缩放 · 中键平移 · 金色虚线为接口'
  }
  function render() {
    position()
    draw()
    list.replaceChildren()
    el(list,'option','','房内对象（'+room.objects.length+'）').value = ''
    for (const o of room.objects) el(list,'option','',describe(o)).value = o.id
    list.value = selected ?? ''
    inspector.replaceChildren()
    const o = current()
    if (!o) {
      el(inspector,'p','','点选画布对象或从上方列表选择。新增对象会放在视野中心。')
      return
    }
    const locked = fixed(o)
    const name = el(inspector,'input')
    name.title = '对象名称'
    name.value = o.name
    name.disabled = locked
    name.onchange = ()=>{
      if (name.value.trim()) save({...o,name:name.value.trim()},'重命名')
      else name.value = o.name
    }
    const fields = el(inspector,'div','wr-fields')
    for (const [key,label] of Object.entries({x:'X',y:'Y',w:'宽',h:'高'})) {
      const input = el(el(fields,'label','',label),'input')
      input.type = 'number'
      input.step = 'any'
      input.value = o[key]
      input.disabled = locked
      input.onchange = ()=>save({...o,[key]:input.valueAsNumber},'调整'+label)
    }
    inspector.onkeydown = e=>{
      if (e.key==='Enter' && e.target.tagName==='INPUT') e.target.blur()
    }
    if (!locked) button(inspector,'删除对象',remove).className = 'wr-delete'
    el(inspector,'p','',locked?'保护对象，只读查看。':'左上原点 · X 向右，Y 向下。方向键微调，Esc 取消拖动。')
  }
  function refresh() {
    drag = null
    const next = api.getRoute().rooms.find(r=>r.id===api.getId())
    const changed = room?.id!==next.id
    room = next
    if (changed) fit()
    if (changed || !current()) selected = null
    title.textContent = room.code+'  '+room.name+'  ·  '+room.w+' × '+room.h
    title.title = title.textContent
    render()
  }
  function issue(o) {
    if (![o.x,o.y,o.w,o.h].every(Number.isFinite) || o.w<=0 || o.h<=0) return '请输入有效坐标和正数宽高'
    if (room.ports.some(p=>o.x<p.x+p.w && p.x<o.x+o.w && o.y<p.y+p.h && p.y<o.y+o.h)) return '不能覆盖房间接口'
    if (o.x<0 || o.y<0 || o.x+o.w>room.w+1e-6 || o.y+o.h>room.h+1e-6) return '对象超出房间边界'
    return ''
  }
  function save(o,action) {
    const old = current()
    if (old && fixed(old)) return
    const changed = o && (!old || ['x','y','w','h'].some(k=>o[k]!==old[k]))
    const error = changed && issue(o)
    if (error) {
      api.toast(error)
      render()
      return
    }
    const route = JSON.parse(JSON.stringify(api.getRoute()))
    const objects = route.rooms.find(r=>r.id===room.id).objects
    if (old) objects.splice(objects.findIndex(v=>v.id===old.id),1,...(o?[o]:[]))
    else objects.push(o)
    if (api.commit(route,room.code+' · '+action)) selected = o?.id ?? null
    refresh()
  }
  function add(kind) {
    const [name,,w,h] = kinds[kind]
    let i = room.objects.length+1
    while (room.objects.some(o=>o.id==='web-'+i)) i++
    selected = null
    save({id:'web-'+i,kind,name,x:clamp(step(cx-w/2),room.w-w),y:clamp(step(cy-h/2),room.h-h),w,h},'添加'+name)
    stage.focus()
  }
  function remove() {
    const o = current()
    if (o && !fixed(o) && window.confirm('删除「'+o.name+'」？')) save(null,'删除对象')
  }
  stage.onpointerdown = e=>{
    if (drag || e.button>1) return
    e.preventDefault()
    stage.focus()
    const id = e.target.closest('.wr-item')?.dataset.id
    if (e.button===0) {
      selected = id ?? null
      render()
    }
    const o = e.button===0 && current()
    if (o && fixed(o)) return
    stage.setPointerCapture(e.pointerId)
    drag = {pointer:e.pointerId,x:e.clientX,y:e.clientY,cx,cy,o,resize:e.target.classList.contains('wr-handle')}
  }
  stage.onpointermove = e=>{
    if (drag?.pointer!==e.pointerId) return
    const dx = (e.clientX-drag.x)/scale, dy = (e.clientY-drag.y)/scale
    const {o,resize} = drag
    if (!o) {
      cx = drag.cx-dx
      cy = drag.cy-dy
      position()
      return
    }
    const a = resize?'w':'x', b = resize?'h':'y'
    const next = {...o,[a]:round(o[a]+step(dx)),[b]:round(o[b]+step(dy))}
    drag.next = next
    const node = world.querySelector('.wr-active')
    const error = issue(next)
    box(node,{...next,w:Math.max(.01,next.w),h:Math.max(.01,next.h)})
    node.classList.toggle('wr-invalid',!!error)
    status.textContent = error || 'X '+next.x+'   Y '+next.y+'   ·   '+next.w+' × '+next.h+'   ·   松开应用，Esc 取消'
  }
  stage.onpointerup = e=>{
    if (drag?.pointer!==e.pointerId) return
    const {o,next,resize} = drag
    drag = null
    if (next && ['x','y','w','h'].some(k=>next[k]!==o[k])) save(next,resize?'调整尺寸':'移动对象')
    else draw()
  }
  stage.onlostpointercapture = ()=>{ if (drag) refresh() }
  stage.onkeydown = e=>{
    if (e.key==='Escape') {
      if (!drag) selected = null
      refresh()
      return
    }
    const o = current()
    if (drag || !o || fixed(o)) return
    if (e.key==='Delete') remove()
    const delta = {ArrowLeft:[-1,0],ArrowRight:[1,0],ArrowUp:[0,-1],ArrowDown:[0,1]}[e.key]
    if (delta) {
      e.preventDefault()
      save({...o,x:round(o.x+delta[0]*snap.value),y:round(o.y+delta[1]*snap.value)},'微调位置')
    }
  }
  refresh()
  const observer = new ResizeObserver(position)
  observer.observe(stage)
  return {refresh,destroy(){ observer.disconnect(); root.remove() }}
}
