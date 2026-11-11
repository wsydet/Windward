(function(root){
  'use strict';
  const EPS=1e-7;
  const rect=(x,y,w,h)=>({x,y,w,h});
  function intersection(a,b){const x=Math.max(a.x,b.x),y=Math.max(a.y,b.y),w=Math.min(a.x+a.w,b.x+b.w)-x,h=Math.min(a.y+a.h,b.y+b.h)-y;return w>EPS&&h>EPS?rect(x,y,w,h):null;}
  const core=r=>rect(r.x+r.l,r.y+r.t,r.w-r.l-r.r,r.h-r.t-r.b);
  const view=r=>rect(r.x+r.vx,r.y+r.vy,r.vw,r.vh);
  const contains=(r,x,y)=>x>=r.x-EPS&&x<=r.x+r.w+EPS&&y>=r.y-EPS&&y<=r.y+r.h+EPS;
  const snap=(n,s)=>s>0?Math.round(n/s)*s:n;
  const fmt=n=>Math.abs(n)<EPS?'0':String(Number(n.toFixed(4)));
  function partitions(a,b){const i=intersection(a,b);if(!i)return[];const ca=core(a),cb=core(b),xs=[i.x,i.x+i.w],ys=[i.y,i.y+i.h];for(const c of[ca,cb]){for(const x of[c.x,c.x+c.w])if(x>i.x+EPS&&x<i.x+i.w-EPS)xs.push(x);for(const y of[c.y,c.y+c.h])if(y>i.y+EPS&&y<i.y+i.h-EPS)ys.push(y);}xs.sort((a,b)=>a-b);ys.sort((a,b)=>a-b);const result=[];for(let x=0;x<xs.length-1;x++)for(let y=0;y<ys.length-1;y++){const r=rect(xs[x],ys[y],xs[x+1]-xs[x],ys[y+1]-ys[y]);if(r.w<EPS||r.h<EPS)continue;const n=Number(contains(ca,r.x+r.w/2,r.y+r.h/2))+Number(contains(cb,r.x+r.w/2,r.y+r.h/2));result.push({...r,kind:n===2?'core':n===1?'one':'both'});}return result;}
  function relation(a,b){const i=intersection(a,b);if(i){const parts=partitions(a,b),areas={core:0,one:0,both:0};for(const p of parts)areas[p.kind]+=p.w*p.h;return{type:'overlap',rect:i,areas,parts};}const xo=Math.min(a.x+a.w,b.x+b.w)-Math.max(a.x,b.x),yo=Math.min(a.y+a.h,b.y+b.h)-Math.max(a.y,b.y);if((Math.abs(xo)<EPS&&yo>EPS)||(Math.abs(yo)<EPS&&xo>EPS))return{type:'touch'};return{type:'separate'};}
  const api={EPS,rect,intersection,core,view,contains,snap,fmt,partitions,relation};if(typeof module!=='undefined'&&module.exports)module.exports=api;root.RoomGeometry=api;
})(globalThis);
