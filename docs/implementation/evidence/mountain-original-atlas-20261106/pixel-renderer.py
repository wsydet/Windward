from pathlib import Path
from PIL import Image,ImageChops
import json,numpy as np
R=Path.cwd();cache={};S=30
def render(d,frame):
 fx,fy,fw,fh=frame;out=Image.new('RGBA',(fw*S,fh*S),(25,31,37,255));layers=[]
 for m in d['maps']:
  if m['active'] and m['enabled']:
   layers += [(m.get('layerValue',0),m['order'],v) for v in m['cells']]
 for v in d['sprites']:
  if v['active'] and v['enabled']:layers.append((v.get('layerValue',0),v['order'],v))
 for _,__,v in sorted(layers,key=lambda z:z[:2]):
  p=v.get('texture');uv=v.get('uv');vs=v.get('vertices')
  if not p or not uv or len(vs)!=len(uv) or 'Secret/tempTile' in p:continue
  if p not in cache:cache[p]=Image.open(R/p).convert('RGBA')
  tex=cache[p];xs=[(q[0]-fx)*S for q in vs];ys=[(fy+fh-q[1])*S for q in vs];bx=int(np.floor(min(xs)+1e-4));by=int(np.floor(min(ys)+1e-4));bw=int(np.ceil(max(xs)-1e-4))-bx;bh=int(np.ceil(max(ys)-1e-4))-by
  if bw<1 or bh<1 or bx+bw<=0 or by+bh<=0 or bx>=out.width or by>=out.height:continue
  ux=round(min(q[0] for q in uv)*tex.width);uy=round((1-max(q[1] for q in uv))*tex.height);ux1=round(max(q[0] for q in uv)*tex.width);uy1=round((1-min(q[1] for q in uv))*tex.height)
  src=tex.crop((ux,uy,ux1,uy1));points=np.array([[x-bx,y-by,1] for x,y in zip(xs,ys)]);dest=np.array([[u*tex.width-ux,(1-vv)*tex.height-uy] for u,vv in uv]);coeff=np.linalg.lstsq(points,dest,rcond=None)[0].T
  im=src.transform((bw,bh),Image.Transform.AFFINE,tuple(coeff.flatten()),Image.Resampling.NEAREST)
  color=v.get('color',[1,1,1,1])
  if any(abs(c-1)>.001 for c in color):
   im=Image.merge('RGBA',[im.getchannel(i).point(lambda x,c=color[i]:round(x*c)) for i in range(4)])
  out.alpha_composite(im,(bx,by))
 return out.convert('RGB')

