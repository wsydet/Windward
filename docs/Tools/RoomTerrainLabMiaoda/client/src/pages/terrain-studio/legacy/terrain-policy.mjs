// Shared visual-only policy. Coordinates follow the web grid (Y down).
export const TERRAIN_POLICY_VERSION=2;
const offsets=[[1,0],[0,-1],[-1,0],[0,1],[1,-1],[-1,-1],[-1,1],[1,1]];
const sideNames=['right','top','left','bottom'];
export function validateTerrainPolicy(policy){
  if(policy===undefined)return;
  if(!policy||policy.version!==2||!['quiet','textured'].includes(policy.interior))throw Error('主体连接策略无效');
  const c=policy.continuation;
  if(!c||!Array.isArray(c.frame)||c.frame.length!==4||!c.frame.every(Number.isInteger)||c.frame[2]<1||c.frame[3]<1||c.frame.some(v=>Math.abs(v)>10000)||!Array.isArray(c.sides)||new Set(c.sides).size!==c.sides.length||c.sides.some(s=>!sideNames.includes(s)))throw Error('画外延伸设置无效');
}
export function continuationMask(item,continuation){
  if(!continuation)return 0;
  const [x,y,w,h]=continuation.frame,sides=new Set(continuation.sides);
  if(item.x<x||item.y<y||item.x>=x+w||item.y>=y+h)return 0;
  return offsets.reduce((mask,[dx,dy],i)=>{
    const nx=item.x+dx,ny=item.y+dy,required=[];
    if(nx<x)required.push('left');if(nx>=x+w)required.push('right');
    if(ny<y)required.push('top');if(ny>=y+h)required.push('bottom');
    return mask|(required.length&&required.every(s=>sides.has(s))?1<<i:0);
  },0);
}
export function policyTilePath(suite,{manual=false,variant,seed=0,interior='quiet',virtualMask=0}={}){
  const stem=manual?`Manual-${variant}`:`Auto-${String(seed).padStart(2,'0')}-${interior}-V${virtualMask}`;
  return `Assets/Game/Development/Windward/CanonicalArt20261104/ConnectionPolicyV2/${suite}/${stem}.asset`;
}
