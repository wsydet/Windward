// Review only. Work on copies of the adopted Unity snapshot, never the editable patch.
const rooms = [
 ['04','d9dd906c0be05107','双云换乘','上云保持原位','上云右移 1 格','下云和速度保持不变，缩短从右墙回跳的距离。'],
 ['05','926e0f0c9931741e','蘑菇弹射','原刺柱高度','刺柱与尖刺下移 1 格','保留蘑菇、云和上方平台，给较低位置的弹射留出余量。'],
 ['06','b2b87e53eee85c50','连续刺柱','第二柱与右岸','第二柱降低 1 格 · 右岸左伸 2 格','第一柱和消失平台不动。右岸保留原高度，岸边木板跟随移动。'],
 ['07','b331ec1fdb078ccf','追赶移动云','行程约 16 格','行程约 18 格','按每秒 4 格估算，多约 0.5 秒。横线标示云心轨迹，圆点为行程末端。'],
 ['08','b1897687dc8b0c8f','竖井接缝','原四格单向木台','四格木台下移 0.75 格','上方为 09，下方为 08。虚线是房间边界。台面距接缝 0.25 格，保留向上穿过和主动下落。'],
 ['10','2b668dc9eac49684','峰顶结算','仅右端出口结算','旗台主触发 · 右端备用','沿用峰顶旗帜的 3 × 2 区域，先到任一处只结算一次。色块为触发范围示意。']
];
const id = suffix => 'wwr-summit-' + suffix;
const cloud = o => o.mechanismBinding?.kind === 'carrier';
const copy = (o,x,y=0) => ({...o,x:o.x+x,y:o.y+y});
const previous={"new:unity-batch:59a841a57e28cbf66901da95":[13,10],"new:unity-batch:517a694c671919b8e7d0fc2c":[14,10],"new:unity-batch:ea1d1fc7be9f9d7908cdd01a":[13,14],"new:unity-batch:6ac658eb87d3a53ee9bd893a":[14,14],"new:unity-batch:8715b375184ebf1bb028be52":[13,13],"new:unity-batch:27fb9315bf8b4933440ba345":[14,13],"new:unity-batch:79258cef14989d958e8f51c4":[13,12],"new:unity-batch:3a74adca4c44ee98a1c61a02":[14,12],"new:unity-batch:e41b0684f575a6d132a67f3a":[13,11],"new:unity-batch:12ad53d9c92fd69ca11461ca":[14,11],"new:unity-batch:be9c376bd69b27fd41a78b31":[13,14],"new:unity-batch:3f8e1678fc2a0c2feff047d0":[14,14],"new:unity-batch:d42285565c429890f36e7134":[13,13],"new:unity-batch:2f0b773c73dd7d7e1a07dea9":[14,13],"new:unity-batch:9cc6972da8bc93b321e24480":[13,12],"new:unity-batch:9d5700fac8768fa68d577a29":[14,12],"new:unity-batch:4e82f8fe36d88ddc0cda1387":[13,11],"new:unity-batch:1bfba0f106483a8f9994d273":[14,11],"new:unity-batch:d4a5b8fb48e4863b648aaddb":[28.30000000000001,11.299999999999997],"new:unity-batch:7814a802932ab2d848a0767f":[34.699982000000006,7.600000000000001],"new:unity-batch:c5bcb25e636e908dc8ef1a95":[35.099999999999994,7.600000000000001],"new:unity-batch:cc9d9037691b2afc049b89db":[34.099999999999994,7.200000000000003],"new:unity-batch:ec57d32048bb630925d42c49":[35.699982000000006,7.100000000000001],"new:unity-batch:5053e493bb572432844bbb98":[27.5,12],"new:unity-batch:2fb015a02cdb211fc6aa29d3":[26.199982000000006,13],"new:unity-batch:10ead100d29ad9cf9418fc14":[34.5,12],"new:unity-batch:5acaaf1970e4ab273b0cc166":[35.199982000000006,13],"new:unity-batch:7cd1846860631afb547c6607":[27.099999999999994,12],"new:unity-batch:f281c9f4a7259c11125a1dbd":[34.099999999999994,12],"new:unity-batch:fb110cf58d852dac15462e9d":[33,11.200000000000003],"new:unity-batch:282986234bf1c482833efa14":[37.599999999999994,7.899999999999999],"new:unity-batch:9b81948cb6ed033fc6ffde8d":[34,10],"new:unity-batch:5605dbe82240fadaf2753957":[34.5,7.799999999999997],"new:unity-batch:b0d567eb5b25438c6df430f1":[34.099999999999994,7.799999999999997],"new:unity-batch:acd0e41041db208900cde2f7":[34,9],"new:unity-batch:42acbf2ba1a8edb5286615c9":[36.5,8],"new:unity-batch:2b50e3da67893c130011c1e1":[26,8],"new:unity-batch:9ed0a5c0b1fcc4dc73dcdbaa":[27,8],"new:unity-batch:a969c32434dc6fcd1f8969c0":[34.900000000000006,7.699996900000002],"new:unity-batch:4778634fa0722cd61760c496":[34,8],"new:unity-batch:3302c232b68b49af3b2c16a5":[35,8],"new:unity-batch:5e253de2233726dd71c1048a":[34.30000000000001,7.700000000000003],"new:unity-batch:6e15877ede242271e483753b":[35,7.699996900000002],"new:unity-batch:4706e69bbba7eb5bafd405fe":[26,12],"new:unity-batch:00014624771f999f0d76b67d":[35,12],"new:unity-batch:1ca961254d31583b176086e8":null,"new:unity-batch:c29a30b76566ee6f099f01c0":null,"new:unity-batch:53e6ee8471926a07dfafb0f5":[26,11],"new:unity-batch:ade9390f190e5abc961f7ff5":[27,11],"new:unity-batch:1897ee7bbd96d8cc6543a767":[34,11],"new:unity-batch:ac32079e21c61765795d28b4":[35,11],"new:unity-batch:0c1b772708782389e02c7d49":null,"new:unity-batch:03f428a493c0e4a59b4d3da5":null,"new:unity-batch:c3b9de24779e3da63771bc23":[26,10],"new:unity-batch:0161ee5a28ed64e1a33f5771":[27,10],"new:unity-batch:51a5e064234f704a669fdd3b":[34,10],"new:unity-batch:6b5d8a8892b720968bd282df":[35,10],"new:unity-batch:d44f4215924612f6472d2f6d":null,"new:unity-batch:a60bb859fa9c5637b6a35762":null,"new:unity-batch:96d00f999b322489c7287708":[26,9],"new:unity-batch:a6c11f7bb20b85828ff6813d":[27,9],"new:unity-batch:39e59d85475fd54d51711ef7":[34,9],"new:unity-batch:9de1981ebedad60666d578a9":[35,9],"new:unity-batch:430ad114939e9109a5665261":null,"new:unity-batch:ba24b07e5184f45dd76f1de3":null,"new:unity-batch:84ab8dae4ddb66437870e90f":[34,8],"new:unity-batch:17139b3609153e8868603b95":[35,8],"new:unity-batch:2a6acd6a865bf12e72b1eb17":null,"new:unity-batch:5bc2232b0e35128f17002032":null,"new:unity-batch:8c37cb42e958ca9c6a13067c":[33,8],"new:unity-batch:11298aef357f79a97093046e":[26,12],"new:unity-batch:de10b7c9f491530fee2d5e9b":[35,12],"new:unity-batch:6db6bdca99ca6fabab5e5308":null,"new:unity-batch:a9bface32ceef73ee4897133":null,"new:unity-batch:2ad236ef11597a77e8a04a0f":[26,11],"new:unity-batch:57927929ca610e64cc4e5561":[27,11],"new:unity-batch:2c494e78226b76a074110137":[34,11],"new:unity-batch:6564e177b10babd1e4838ab0":[35,11],"new:unity-batch:2d8cd40dca9333fd7c972875":null,"new:unity-batch:faaf998329e6b2def6d429c3":null,"new:unity-batch:08181f940c240bac418a4d29":[26,10],"new:unity-batch:88c897f002e22887eea1aa7d":[27,10],"new:unity-batch:b5f1a185e5d12ba70f070e38":[34,10],"new:unity-batch:e2b563d22228ccaa4f05db9a":[35,10],"new:unity-batch:0eaf5445519ae43fe7ef505c":null,"new:unity-batch:9e31c911ab3ba2688e163037":null,"new:unity-batch:811765faede0d4553c2f9285":[26,9],"new:unity-batch:65968a5da56670f5d4767f48":[27,9],"new:unity-batch:2b53bf22b6a562799fa5f38d":[34,9],"new:unity-batch:f8cfdf8cd9f44aaf62637b0b":[35,9],"new:unity-batch:5ecce4f5e3b72a4ba94eb034":null,"new:unity-batch:d052623dad4466f8f264a1d5":null,"new:unity-batch:981c02214e22c36b0b3111f0":[34,8],"new:unity-batch:fced9c04778a65c21138612d":[35,8],"new:unity-batch:d5d0a4268bfe365e7b62e9a8":null,"new:unity-batch:e652a77587094f2683515440":null,"new:unity-batch:1ebeed2a6c572b37d4c9af54":null,"new:unity-batch:3a55d783761b69dd5ce5e905":null};

function original(key,source){
 return source.flatMap(o=>{
  if(key==='08'&&o.oneWay&&o.y===-.25)return [copy(o,0,-.75)];
  if(key==='04'&&cloud(o)&&o.y<16)return [copy(o,-1)];
  if(!Object.hasOwn(previous,o.id))return [o];
  const pos=previous[o.id];
  if(!pos)return [];
  const [x,y]=pos;
  return [{...o,x,y:key==='08'?y-24:y}];
 });
}
export function installSummitReview(read,paint,images){
 const query=new URL(location.href).searchParams.get('summitReview');
 const button=document.createElement('button');
 button.textContent='山顶优化对照';
 document.querySelector('#room-comparison').after(button);
 const panel=document.createElement('dialog');
 panel.id='summit-review';
 panel.innerHTML=`<style>
 #summit-review{box-sizing:border-box;color:#e6f3ed;background:#101d1b;width:96vw;max-width:1920px;height:auto;max-height:94vh;padding:clamp(12px,2vw,32px);border:1px solid #39584e;border-radius:14px;overflow:auto;font:15px/1.6 system-ui}
 #summit-review::backdrop{background:#020b0bdb}
 #summit-review header,#summit-review nav,#summit-review section{display:flex;flex-wrap:wrap;gap:10px;align-items:center}
 #summit-review header{justify-content:space-between;font-size:19px}
 #summit-review button{padding:7px 12px;color:#d9ece4;border:1px solid #37554c;border-radius:6px;background:#1b302c;cursor:pointer;font:14px system-ui}
 #summit-review button[aria-pressed=true],#summit-review button:hover{background:#9ee7c9;color:#102921}
 #summit-review nav{margin:18px 0}
 #summit-review section{gap:16px}
 #summit-review figure{flex:1 1 460px;margin:0;min-width:0;color:#ffcd86}
 #summit-review figure+figure{color:#8af5cf}
 #summit-review canvas{width:100%;display:block;border:1px solid #364841;margin:8px 0;box-sizing:border-box;image-rendering:pixelated}
 #summit-review p{margin:8px 0;color:#c6d6d0}
 #summit-review small{color:#95afa6}
 </style><header><strong>山顶 · 通关优化对照（已采用）</strong><button type="button">返回工作台 ×</button></header>
 <nav></nav><section><figure><figcaption></figcaption><canvas></canvas></figure><figure><figcaption></figcaption><canvas></canvas></figure></section>
 <p></p><label><input type="checkbox" checked> 标注改动</label>　<small>已写回 Unity · 只读对照 · 行程与触发为示意</small>`;
 document.body.append(panel);
 const nav=panel.querySelector('nav');
 const marks=panel.querySelector('input');
 let active=rooms.find(a=>a[0]===query)||rooms[0];
 function redraw(){
  const [key,suffix,,before,after,note]=active;
  panel.querySelector('p').textContent=note;
  for(const tab of nav.children)tab.setAttribute('aria-pressed',String(tab.dataset.key===key));
  let base=read(id(suffix));
  if(key==='08')base=base.concat(read(id('acaa5d947858add3')).map(o=>copy(o,32,-24)));
  panel.querySelectorAll('figure').forEach((fig,i)=>{
   fig.querySelector('figcaption').textContent=i?'当前 Unity　'+after:'优化前　'+before;
   const canvas=fig.querySelector('canvas');
   canvas.width=1344;canvas.height=768;
   const c=canvas.getContext('2d');
   c.imageSmoothingEnabled=false;
   c.fillStyle='#483d45';c.fillRect(0,0,1344,768);
   if(key==='08')c.setTransform(84,0,0,84,-84*26,84*4);
   else c.scale(32,32);
   const list=i?base:original(key,base);
   for(const item of [...list].sort((a,b)=>a.order-b.order)){
    if(!item.visible||item.role==='protection')continue;
    c.save();paint(c,item);c.restore();
   }
   if(!marks.checked)return;
   const color=i?'#83ffce':'#ffd08a';
   c.strokeStyle=color;c.fillStyle=color;c.lineWidth=.09;
   const box=(x,y,w,h)=>{c.strokeRect(x,y,w,h);c.save();c.globalAlpha=.12;c.fillRect(x,y,w,h);c.restore();};
   if(key==='04')for(const o of list.filter(cloud))if(o.y<16)box(o.x,o.y,o.w,o.h);
   if(key==='05')box(12.8,9.8+i,2.4,5.4);
   if(key==='06'){box(25.8,7.8+i,2.4,5.4);box(32.9-2*i,7.6,3.3+2*i,4.6);}
   if(key==='07'){
    const end=26.5+i*2;
    c.beginPath();c.moveTo(10.5,16);c.lineTo(end,16);c.stroke();
    c.beginPath();c.arc(end,16,.24,0,Math.PI*2);c.fill();
   }
   if(key==='08'){
    c.lineWidth=.045;box(35,-1+.75*i,4,.3);
    c.setLineDash([.18,.12]);c.beginPath();c.moveTo(26,0);c.lineTo(42,0);c.stroke();
   }
   if(key==='10'){if(i)box(23.5,10,3,2);box(39.65,6.67,1,15.5);}
  });
 }
 for(const row of rooms){
  const tab=document.createElement('button');tab.dataset.key=row[0];tab.textContent=row[0]+'  '+row[2];
  tab.onclick=()=>{active=row;redraw();};nav.append(tab);
 }
 marks.onchange=redraw;
 panel.querySelector('header button').onclick=()=>panel.close();
 panel.addEventListener('keydown',e=>e.stopPropagation());
 button.onclick=()=>{panel.showModal();redraw();};
 if(query && rooms.some(a=>a[0]===query))button.click();
 let frame;
 const late=()=>{if(panel.open){cancelAnimationFrame(frame);frame=requestAnimationFrame(redraw);}};
 for(const im of images)if(!im.complete)im.addEventListener('load',late,{once:true});
}
