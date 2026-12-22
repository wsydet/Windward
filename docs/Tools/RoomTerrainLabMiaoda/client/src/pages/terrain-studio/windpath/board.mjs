export function mountBoard(host, api) {
  const opposite = {left:'right', right:'left', top:'bottom', bottom:'top'}
  const sideName = {left:'左', right:'右', top:'上', bottom:'下'}
  const horizontal = p => p.side === 'top' || p.side === 'bottom'
  const length = p => horizontal(p) ? p.w : p.h
  const label = (r,p) => r.code + ' ' + sideName[p.side] + '槽' + p.slot
  const room = (g,id) => g.rooms.find(r => r.id === id)
  const port = (r,id) => r.ports.find(p => p.id === id)
  const connection = (g,r,p) => g.edges.find(e =>
    e.a === r.id && e.ap === p.id || e.b === r.id && e.bp === p.id)

  function component(g,id) {
    const ids = new Set([id])
    for (const key of ids) for (const e of g.edges) {
      if (key === e.a) ids.add(e.b)
      if (key === e.b) ids.add(e.a)
    }
    return ids
  }

  // Use the frame seam, independent of the two protection strips' depths.
  function anchor(r,p) {
    return horizontal(p)
      ? [r.x+p.x+p.w/2, r.y+(p.side==='bottom'?r.h:0)]
      : [r.x+(p.side==='right'?r.w:0), r.y+p.y+p.h/2]
  }

  function problem(g,a,p,b,q) {
    if (a === b || opposite[p.side] !== q.side) return '请选择另一房间的相对边'
    if (connection(g,a,p) || connection(g,b,q)) return '接口已占用，请先拆开'
    if (length(p) !== length(q)) return '开口跨度不同'
    if (a.w===42 && b.w===42 && a.h===24 && b.h===24) {
      if (p.slot !== q.slot) return '单格房槽号不同'
      if (horizontal(p) ? a.x!==b.x : a.y!==b.y) return '单格房须整边对齐'
    }
    const [x,y] = anchor(a,p), [u,v] = anchor(b,q)
    if (x!==u || y!==v) return '开口未对齐'
  }

  function intersects(a,b) {
    return a.x<b.x+b.w && a.x+a.w>b.x && a.y<b.y+b.h && a.y+a.h>b.y
  }

  function tab(r,p) {
    const [x,y]=anchor(r,p)
    if(horizontal(p)) return {x:p.side==='top'?x-p.w/2:x,y:p.side==='top'?y-2:y,w:p.w/2,h:2}
    return {x:p.side==='left'?x-2:x,y:p.side==='left'?y:y-p.h/2,w:2,h:p.h/2}
  }

  function tabCollision(a,b) {
    return a.ports.some(p=>{
      const t=tab(a,p)
      if(b.ports.some(q=>intersects(t,tab(b,q)))) return true
      if(!intersects(t,b)) return false
      const [x,y]=anchor(a,p)
      return !b.ports.some(q=>{
        const [u,v]=anchor(b,q)
        return opposite[p.side]===q.side && x===u && y===v && length(p)===length(q)
      })
    })
  }

  function overlap(a,b) {
    if(a.x>b.x+b.w+4 || b.x>a.x+a.w+4 || a.y>b.y+b.h+4 || b.y>a.y+a.h+4) return false
    return intersects(a,b) || tabCollision(a,b) || tabCollision(b,a)
  }

  function preview(g,id,dx,dy,pair=null,cut=null) {
    const ids = component(g,id)
    const next = {...g,edges:g.edges.slice(),rooms:g.rooms.map(r =>
      ids.has(r.id) ? {...r,x:r.x+dx,y:r.y+dy} : r)}
    const plan = {g,next,ids,dx,dy,pair,cut}
    if (cut) {
      next.edges.splice(g.edges.indexOf(cut),1)
      plan.text = '拆开 ' + edgeLabel(g,cut) + '，位置不变'
      return plan
    }
    if (pair) {
      const a=room(next,pair.a), b=room(next,pair.b)
      plan.error=problem(next,a,port(a,pair.ap),b,port(b,pair.bp))
      next.edges.push(pair)
    }
    for (const a of next.rooms) if (ids.has(a.id)) {
      for (const b of next.rooms) if (!ids.has(b.id) && overlap(a,b)) {
        plan.error ||= a.code+' 与 '+b.code+' 重叠'
      }
    }
    plan.text=(pair?'接通 '+edgeLabel(g,pair)+' · ':'')+
      ids.size+' 房平移 ('+dx+', '+dy+')'
    return plan
  }

  function edgeLabel(g,e) {
    const a=room(g,e.a), b=room(g,e.b)
    return label(a,port(a,e.ap))+' ↔ '+label(b,port(b,e.bp))
  }

  function align(g,id,a,p,b,q) {
    const [x,y]=anchor(a,p), [u,v]=anchor(b,q)
    const plan=preview(g,id,u-x,v-y,{a:a.id,ap:p.id,b:b.id,bp:q.id})
    if (plan.ids.has(b.id) && (x!==u || y!==v)) plan.error='回环闭合会破坏原有连接'
    return plan
  }

  const ratio=23.625/24
  function dragPlan(g,id,ids,dx,dy,z) {
    let nearest, best=Math.min(20, z*6)
    for (const a of g.rooms) if (ids.has(a.id)) for (const p of a.ports) {
      if (connection(g,a,p)) continue
      const [x,y]=anchor(a,p)
      for (const b of g.rooms) if (!ids.has(b.id)) for (const q of b.ports) {
        if (q.side!==opposite[p.side]) continue
        const [u,v]=anchor(b,q)
        const d=z*Math.hypot(u-x-dx,(v-y-dy)*ratio)
        if (d<best) {
          nearest=align(g,id,a,p,b,q)
          best=d
        }
      }
    }
    return nearest || preview(g,id,Math.round(dx),Math.round(dy))
  }

  // Also used by the draft importer after checking the immutable room catalog.
  if (host === null) {
    const g=api.getRoute(), checked={...g,edges:[]}
    for(const e of g.edges) {
      const a=room(g,e?.a), b=room(g,e?.b)
      const p=a && port(a,e.ap), q=b && port(b,e.bp)
      if(!p || !q) return '连接引用了未知房间或接口'
      const error=problem(checked,a,p,b,q)
      if(error) return edgeLabel(g,e)+' · '+error
      checked.edges.push(e)
    }
    for(const a of g.rooms) for(const b of g.rooms) {
      if(a!==b && overlap(a,b))
        return a.code+' 与 '+b.code+' 重叠'
    }
    return null
  }

  const root=document.createElement('div')
  root.className='wp-board'
  root.innerHTML=`
    <div class="wb-bar">
      <button>全图</button><button>定位选房</button>
      <button aria-label="缩小">−</button><output></output><button aria-label="放大">＋</button>
      <button>显示连线</button>
      <span>滚轮缩放 · 拖空白平移 · 拖房移动整组 · 双击编辑</span>
    </div>
    <canvas aria-label="风径积木板"></canvas>
    <aside></aside>
    <div class="wb-bar"><strong aria-live="polite"></strong><button>取消</button><button>确认</button></div>`
  host.append(root)
  const canvas=root.querySelector('canvas'), c=canvas.getContext('2d')
  const panel=root.querySelector('aside'), status=root.querySelector('strong')
  const [all,focus,minus,plus,lines,cancel,ok]=root.querySelectorAll('button')
  const graph=()=>api.getRoute(), selected=()=>room(graph(),api.getId())
  let W,H,z=1,X=0,Y=0,links=false,drag,plan,lastId=api.getId()
  const theme={Prologue:'#ecc579',Forest:'#60dfcf',Summit:'#a7b6ff'}
  const inks={solid:'#a0b8c8',platform:'#c7e7ed',mechanism:'#f7c970',hazard:'#ff767e',
    spawn:'#70efa1',checkpoint:'#f5ffff',pickup:'#f8a6f6'}
  const sx=x=>X+x*z, sy=y=>Y+y*z*ratio
  const center=r=>[sx(r.x+r.w/2),sy(r.y+r.h/2)]

  // Traverse clockwise. The two halves of a bidirectional mouth dovetail.
  function outline(r) {
    const path=new Path2D()
    path.moveTo(sx(r.x),sy(r.y))
    for (const side of ['top','right','bottom','left']) {
      const h=side==='top'||side==='bottom'
      const dir=side==='top'||side==='right'?1:-1
      const fixed=h?sy(r.y+(dir<0?r.h:0)):sx(r.x+(dir>0?r.w:0))
      function point(t,d) {
        if (h) path.lineTo(sx(r.x+t),fixed-d*z*ratio)
        else path.lineTo(fixed+d*z,sy(r.y+t))
      }
      const start=p=>h?p.x:p.y
      for (const p of r.ports.filter(p=>p.side===side).sort((a,b)=>dir*(start(a)-start(b)))) {
        const l=start(p), m=l+length(p)/2, u=l+length(p)
        const a=dir>0?l:u, b=dir>0?u:l
        point(a,0); point(a,2); point(m,2); point(m,-2); point(b,-2); point(b,0)
      }
      point(dir>0?(h?r.w:r.h):0,0)
    }
    path.closePath()
    return path
  }

  function tile(g,r,ghost) {
    const path=outline(r), [x,y]=center(r), w=z*r.w, h=z*ratio*r.h
    const tint=theme[r.theme], active=r.id===api.getId()
    c.save()
    c.clip(path)
    c.fillStyle='#14212c'
    c.fill(path)
    c.fillStyle=tint+(active?'48':'1c')
    c.fill(path)
    if (w>=74) {
      for (const o of r.objects) if (inks[o.kind]) {
        c.fillStyle=inks[o.kind]+'af'
        c.fillRect(sx(r.x+o.x),sy(r.y+o.y),Math.max(1,o.w*z),Math.max(1,o.h*z*ratio))
      }
      c.strokeStyle='#d3f3ff45'
      c.lineWidth=1
      c.strokeRect(sx(r.x+1),sy(r.y+1),(r.w-2)*z,(r.h-3)*z*ratio)
    }
    const size=Math.min(16,w*.24,h*.44)
    c.font='bold '+size+'px sans-serif'
    c.textAlign='center'
    c.textBaseline='middle'
    const name=w>=150 && h>60?r.code+'  '+r.name:r.code
    const tw=Math.min(w*.78,c.measureText(name).width)+6
    c.fillStyle='#09111de6'
    c.fillRect(x-tw/2,y-size*.72,tw,size*1.44)
    c.fillStyle=active?'white':tint
    c.fillText(name,x,y,w*.78)
    c.restore()
    c.lineWidth=active||ghost?2.5:1
    c.strokeStyle=ghost?(plan.error?'#ff797d':'#60dfcf'):active?'white':tint
    c.stroke(path)
    for (const p of r.ports) {
      const [u,v]=anchor(r,p)
      const used=connection(g,r,p)
      c.fillStyle=used?'#60dfcf':'#f7c970'
      if (!used || w>120) {
        const s=Math.min(16,z*4)
        c.fillRect(sx(u)-s/2,sy(v)-s/2,s,s)
        if (s>=10) {
          c.fillStyle='#09111d'
          c.font='bold '+s*.87+'px sans-serif'
          c.fillText(horizontal(p)?'↕':'↔',sx(u),sy(v))
        }
      }
    }
  }

  function draw() {
    const g=graph()
    c.clearRect(0,0,W,H)
    c.textAlign='center'
    c.textBaseline='middle'
    c.fillStyle='#304352'
    const step=z<1.5?42:8
    for(let x=X%(step*z); x<W; x+=step*z)
      for(let y=Y%(step*z*ratio); y<H; y+=step*z*ratio) c.fillRect(x,y,1.5,1.5)
    const visible=r=>sx(r.x+r.w+2)>=0 && sx(r.x-2)<=W && sy(r.y+r.h+2)>=0 && sy(r.y-2)<=H
    for(const r of g.rooms) if(visible(r)) {
      c.globalAlpha=plan && !plan.cut && plan.ids.has(r.id)?.28:1
      tile(g,r,false)
    }
    c.globalAlpha=1
    if(plan && !plan.cut) for(const r of plan.next.rooms)
      if(plan.ids.has(r.id) && visible(r)) tile(plan.next,r,true)
    const shown=plan?.next || g
    for(const e of g.edges.concat(plan?.pair || [])) {
      const special=e===plan?.pair || e===plan?.cut
      if(!links && !special) continue
      const a=room(shown,e.a), b=room(shown,e.b)
      const [x,y]=anchor(a,port(a,e.ap))
      c.beginPath()
      c.moveTo(...center(a))
      c.lineTo(sx(x),sy(y))
      c.lineTo(...center(b))
      c.strokeStyle=special?(plan.error||plan.cut?'#ff797d':'#f7c970'):'#e2eef499'
      c.lineWidth=special?3:1.5
      c.setLineDash([5,4])
      c.stroke()
      c.setLineDash([])
    }
    root.querySelector('output').textContent=Math.round(z/5*100)+'%'
    status.textContent=plan?(plan.error || plan.text):'选房后在右侧拆开连接，拖动金色空口靠近相对口，或从列表选口拼接。'
    status.style.color=plan?.error?'#ff8989':plan?'#f7c970':''
    ok.disabled=!plan || !!plan.error || !!drag
    ok.textContent=plan?.cut?'确认拆开':plan?.pair?'确认拼接':'确认移动'
    cancel.disabled=!plan
  }

  function fit(rooms) {
    const x=Math.min(...rooms.map(r=>r.x)), y=Math.min(...rooms.map(r=>r.y))
    const w=Math.max(...rooms.map(r=>r.x+r.w))-x
    const h=Math.max(...rooms.map(r=>r.y+r.h))-y
    z=Math.min(10,Math.max(1,W-52)/w,Math.max(1,H-52)/(h*ratio))
    X=(W-w*z)/2-x*z
    Y=(H-h*z*ratio)/2-y*z*ratio
    draw()
  }

  function sidebar() {
    const g=graph(), r=selected()
    panel.replaceChildren()
    function add(tag,text) {
      const el=document.createElement(tag)
      el.textContent=text
      panel.append(el)
      return el
    }
    add('small',g.rooms.length+' 房  /  '+g.edges.length+' 条连接')
    add('h3',r.code+' · '+r.name).style.color=theme[r.theme]
    add('div',r.w+' × '+r.h+'　坐标 '+r.x+', '+r.y)
    add('button','编辑房间 ↗').onclick=()=>api.open(r.id)
    add('h4','双向接口 · 槽号从 0 起')
    for(const p of r.ports) {
      const e=connection(g,r,p)
      if(e) {
        const b=room(g,e.a===r.id?e.b:e.a)
        const q=port(b,e.a===r.id?e.bp:e.ap)
        add('button',sideName[p.side]+p.slot+' ↔ '+label(b,q)+'　拆开').onclick=()=>{
          plan=preview(g,r.id,0,0,null,e)
          draw()
        }
      } else {
        add('div',label(r,p)+' · 空闲').style.color='#f7c970'
        const select=add('select','')
        select.setAttribute('aria-label',label(r,p)+' 选择相对口')
        const options=[]
        for(const b of g.rooms) if(b!==r) for(const q of b.ports)
          if(opposite[p.side]===q.side && !connection(g,b,q)) {
            options.push([b,q])
            select.add(new Option(label(b,q)))
          }
        if(!options.length) add('small','请先拆出相对边的接口')
        select.hidden=!options.length
        const btn=add('button','预览拼接')
        btn.hidden=!options.length
        select.onchange=()=>{plan=null; draw()}
        btn.onclick=()=>{
          const [b,q]=options[select.selectedIndex]
          plan=align(g,r.id,r,p,b,q)
          if(plan.error) draw()
          else fit([room(plan.next,r.id),b])
        }
      }
    }
    add('h4','拖动将移动 '+component(g,r.id).size+' 间相连房')
    add('small','要单独移动一间房，请先逐条拆开其连接。拆开保留原位置。')
  }

  function zoom(k,x=W/2,y=H/2) {
    if(drag) return
    const next=Math.max(.08,Math.min(24,z*k))
    X=x+(X-x)*next/z
    Y=y+(Y-y)*next/z
    z=next
    draw()
  }
  all.onclick=()=>fit(graph().rooms)
  focus.onclick=()=>fit([selected()])
  minus.onclick=()=>zoom(.8)
  plus.onclick=()=>zoom(1.25)
  lines.onclick=()=>{links=!links; lines.textContent=links?'隐藏连线':'显示连线'; draw()}
  cancel.onclick=()=>{drag=plan=null; draw()}
  ok.onclick=()=>{
    if(!plan || plan.error || drag) return
    const {g,dx,dy,pair,cut}=plan
    if(g!==graph()) {api.toast('草稿已改变，请重新预览'); refresh(); return}
    const checked=preview(g,api.getId(),dx,dy,pair,cut)
    if(checked.error) {plan=checked; draw(); return}
    if(api.commit(JSON.parse(JSON.stringify(checked.next)),checked.text)) refresh()
  }
  function hit(e) {
    return graph().rooms.find(r=>c.isPointInPath(outline(r),e.offsetX*devicePixelRatio,e.offsetY*devicePixelRatio))
  }
  canvas.onwheel=e=>{e.preventDefault(); zoom(Math.exp(-e.deltaY*.0015),e.offsetX,e.offsetY)}
  canvas.ondblclick=e=>{const r=hit(e); if(r) api.open(r.id)}
  canvas.onpointerdown=e=>{
    if(drag || e.button!==0 && e.button!==1) return
    const r=e.button===0 && hit(e)
    if(r) {
      plan=null
      lastId=r.id
      api.select(r.id)
      sidebar()
    }
    drag={x:e.offsetX,y:e.offsetY,X,Y,r,ids:r && component(graph(),r.id),pointer:e.pointerId}
    canvas.setPointerCapture(e.pointerId)
    draw()
  }
  canvas.onpointermove=e=>{
    if(!drag || drag.pointer!==e.pointerId) return
    const dx=e.offsetX-drag.x, dy=e.offsetY-drag.y
    if(!drag.r) {X=drag.X+dx; Y=drag.Y+dy}
    else plan=Math.hypot(dx,dy)<4?null:dragPlan(graph(),drag.r.id,drag.ids,dx/z,dy/z/ratio,z)
    draw()
  }
  canvas.onpointerup=e=>{
    if(drag?.pointer!==e.pointerId) return
    canvas.onpointermove(e)
    drag=null
    draw()
  }
  canvas.onlostpointercapture=e=>{if(drag?.pointer===e.pointerId) cancel.onclick()}
  const escape=e=>{if(e.key==='Escape') cancel.onclick()}
  window.addEventListener('keydown',escape)
  function refresh() {
    drag=plan=null
    sidebar()
    if(lastId!==api.getId()) fit([selected()])
    else draw()
    lastId=api.getId()
  }
  function resize() {
    const initial=!W || !H
    W=canvas.clientWidth
    H=canvas.clientHeight
    canvas.width=W*devicePixelRatio
    canvas.height=H*devicePixelRatio
    c.scale(devicePixelRatio,devicePixelRatio)
    if(initial) fit(graph().rooms)
    else draw()
  }
  const observer=new ResizeObserver(resize)
  observer.observe(canvas)
  sidebar()
  resize()
  return {refresh,destroy(){
    observer.disconnect()
    window.removeEventListener('keydown',escape)
    root.remove()
  }}
}
