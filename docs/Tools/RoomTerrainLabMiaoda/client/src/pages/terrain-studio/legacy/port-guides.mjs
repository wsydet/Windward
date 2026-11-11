import {portGroups,portRect,safetyGuideRects} from './editing.mjs';

// Canvas guides only: no generated terrain, collision, or draft mutation.
export function drawPortGuides(ctx,room,patch,scale){
  ctx.save();
  ctx.fillStyle='#b8cfbe12';ctx.strokeStyle='#a4c5b0b0';ctx.lineWidth=1/scale;ctx.setLineDash([4/scale,3/scale]);
  ctx.beginPath();
  for(const r of safetyGuideRects(room,patch))ctx.rect(r.x,r.y,r.w,r.h);
  ctx.fill();ctx.stroke();
  ctx.setLineDash([]);ctx.lineWidth=1.7/scale;ctx.font=`${11/scale}px sans-serif`;ctx.textBaseline='middle';
  for(const port of portGroups(room,patch).filter(p=>p.style!=='closed')){
    const r=portRect(room,port),style=port.style??'both';
    const color=style==='entrance'?'#8cd7ed':style==='exit'?'#efc77f':'#b8e6a0';
    ctx.strokeStyle=color;ctx.fillStyle=color+'18';ctx.fillRect(r.x,r.y,r.w,r.h);ctx.strokeRect(r.x,r.y,r.w,r.h);
    ctx.fillStyle=color;const label=`${{entrance:'入口',exit:'出口',both:'双向'}[style]} · ${port.side}/${port.slot}${port.count>1?' · '+port.count+'槽':''}`;
    let x=r.x+r.w/2,y=r.y+r.h/2;ctx.textAlign='center';
    if(port.side==='Left'){x=r.x+r.w+5/scale;ctx.textAlign='left';}
    else if(port.side==='Right'){x=r.x-5/scale;ctx.textAlign='right';}
    else if(port.side==='Top')y=r.y+r.h+9/scale;
    else y=r.y-9/scale;
    ctx.fillText(label,x,y);
  }
  ctx.restore();
}
