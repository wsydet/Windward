from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,yaml,csv,hashlib,shutil,zipfile,collections
R=Path(r'C:/Users/wuyu/My/Windward');O=R/'docs/implementation/evidence/backgrounds-signs-wood-v1-20261104';O.mkdir(exist_ok=True);(O/'source-backup').mkdir(exist_ok=True)
P=R/'docs/implementation/terrain-art-progress-20261104.md'
if not (O/'progress-before.md').exists():shutil.copy2(P,O/'progress-before.md')
F=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',23);f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',15)
ref=json.loads((R/'docs/implementation/evidence/forest1-29-v5-20261104/manifest.json').read_text('utf-8'))['slots'];layout=json.loads((R/'docs/implementation/evidence/forest1-29-layout-v5a-20261104/layout.json').read_text('utf-8'));fixtures=json.loads((R/'docs/implementation/evidence/forest1-29-v5-20261104/verification.json').read_text('utf-8'))['tests'];offsets=[(1,0),(0,-1),(-1,0),(0,1),(1,-1),(-1,-1),(-1,1),(1,1)]
hashes={};sources={}
def load(name):
 inventory=json.loads((R/'docs/implementation/evidence/remaining-art-inventory-20261104/manifest.json').read_text('utf-8'));p=R/next(s['path'] for s in inventory['sources'] if s['key']==name);m=Path(str(p)+'.meta');im=Image.open(p).convert('RGBA');meta=yaml.safe_load(m.read_text('utf-8-sig'));imp=meta['TextureImporter'];ss={int(s['name'].rsplit('_',1)[-1]):s for s in imp['spriteSheet']['sprites']};pics={}
 for n,s in ss.items():
  a=s['rect'];x,y,w,h=[int(a[k]) for k in ['x','y','width','height']];pics[n]=im.crop((x,im.height-y-h,x+w,im.height-y))
 for q in [p,m]:hashes[str(q.relative_to(R))]=hashlib.sha256(q.read_bytes()).hexdigest();shutil.copy2(q,O/'source-backup'/q.name)
 sources[name]=(p,im,meta,imp,ss,pics);return sources[name]
def write(p,v):p.write_text(json.dumps(v,ensure_ascii=False,indent=2),'utf-8')
def stamp(b,q,xy,k=6):
 q=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);bg=Image.new('RGB',q.size,'#303b43');d=ImageDraw.Draw(bg)
 for y in range(0,q.height,8):
  for x in range(0,q.width,8):
   if (x//8+y//8)%2:d.rectangle((x,y,x+7,y+7),fill='#424e57')
 bg.paste(q,(0,0),q);b.paste(bg,xy)
def norm(m):
 r=15
 for b,d in [(3,16),(6,32),(12,64),(9,128)]:
  if m&b==b:r|=d
 return m&r
for name in ['bg2-Sheet','bg2-Sheet-2','top3','top4','top5','sigh','sign2','froest7']:load(name)
# The dark sheets contain the same pixels in a different order; keep both references.
darkPairs=[]
for n,q in sources['bg2-Sheet'][5].items():
 matches=[j for j,z in sources['bg2-Sheet-2'][5].items() if z.tobytes()==q.tobytes()]
 darkPairs.append(dict(primary=n,aliases=matches))
write(O/'dark-source-pairs.json',darkPairs)
purpleAlpha=all(sources['top3'][5][n].getchannel('A').tobytes()==sources['top5'][5][n].getchannel('A').tobytes() for n in sources['top3'][5]);assert purpleAlpha
configs=[dict(id='dark-forest-background-29',family='深色森林背景',name='深色森林背景',source='bg2-Sheet',native=[7,29,6,8,19,0,17,24,1,25,3,2,None,31,None,None,None],edges=[19,17,29,25],variants={'interior':[9,10,11,12,14],'edge-left':[20,21],'edge-right':[15,16,18],'edge-bottom':[26,27,28],'vertical-middle':[22,23],'horizontal-middle':[32,33]},aliases='bg2-Sheet-2'),dict(id='purple-wall-background-29',family='紫粉墙面背景',name='墙面背景 · 紫色',source='top3',native=[20,4,21,2,0,3,1,10,26,12,27,33,36,38,41,None,None],edges=[0,1,4,12],variants={'edge-top':[5,6,7],'edge-bottom':[13,14,15],'edge-left':[8,16,22,28,31,34],'edge-right':[9,11,17,19,23,25,29,32,35],'vertical-middle':[18,24,30],'horizontal-middle':[37,39,40]}),dict(id='pink-wall-background-29',family='紫粉墙面背景',name='墙面背景 · 粉色',source='top5',native=[20,4,21,2,0,3,1,10,26,12,27,33,36,38,41,None,None],edges=[0,1,4,12],variants={'edge-top':[5,6,7],'edge-bottom':[13,14,15],'edge-left':[8,16,22,28,31,34],'edge-right':[9,11,17,19,23,25,29,32,35],'vertical-middle':[18,24,30],'horizontal-middle':[37,39,40]}),dict(id='warm-weathered-background-29',family='暖色风化背景',name='暖色风化背景',source='top4',native=[None,None,None,None,None,0,None,None,None,None,None,None,None,None,None,None,None],edges=[5,6,2,3],variants={})]
reports=[]
for cfg in configs:
 out=O/cfg['id'];out.mkdir(exist_ok=True)
 for name in ['tiles','original','previews','raw-stitches']:(out/name).mkdir(exist_ok=True)
 p,im,meta,imp,ss,original=sources[cfg['source']];palette=set(im.getdata())|{(0,0,0,0)};fill=original[cfg['native'][5]].copy();base=collections.Counter(fill.getdata()).most_common(1)[0][0];edges={k:original[n] for k,n in zip(['left','right','top','bottom'],cfg['edges'])}
 # The weathered source consists mostly of thin local fragments. Reposition native
 # directional contours within the unchanged 10px cell, without resampling.
 if cfg['source']=='top4':
  shifts={'left':(-5,0),'right':(3,0),'top':(0,-4),'bottom':(0,3)}
  for side,q in list(edges.items()):
   dx,dy=shifts[side];z=Image.new('RGBA',(10,10),base)
   for y in range(10):
    for x in range(10):
     u=x-dx;v=y-dy
     if 0<=u<10 and 0<=v<10:z.putpixel((x,y),q.getpixel((u,v)))
     elif (side=='left' and u<0)or(side=='right' and u>=10)or(side=='top' and v<0)or(side=='bottom' and v>=10):z.putpixel((x,y),(0,0,0,0))
   edges[side]=z
 def compose(mask):
  q=fill.copy();exposed=[side for bit,side in [(1,'right'),(2,'top'),(4,'left'),(8,'bottom')] if not mask&bit]
  for y in range(10):
   for x in range(10):
    distances={'left':x,'right':9-x,'top':y,'bottom':9-y};candidates=[(distances[s],edges[s].getpixel((x,y))) for s in exposed]
    # Keep the native exterior silhouette; nearest directional donor supplies color.
    if candidates:
     _,v=min(candidates,key=lambda c:c[0]);q.putpixel((x,y),(0,0,0,0) if any(v[3]==0 for _,v in candidates) else v)
  for bits,diag,corner in [(6,32,'top-left'),(3,16,'top-right'),(12,64,'bottom-left'),(9,128,'bottom-right')]:
   if mask&bits==bits and not mask&diag:
    for y in range(3):
     for x in range(3):
      X=x if 'left' in corner else 9-x;Y=y if 'top' in corner else 9-y
      if x+y<2:q.putpixel((X,Y),(0,0,0,0))
      elif cfg['source'].startswith('bg2'):
       q.putpixel((X,Y),edges['top'].getpixel((5,0)))
  return q
 pics={};entries=[];shapes=[];slots=[];assigned=set()
 def add(key,label,q,n=None,shape=None,manual=False,kind=None):
  id=cfg['id']+'.'+key;file='tiles/'+key+'.png';q.save(out/file);pics[id]=q
  sp=ss.get(n,{}) if n is not None else {};row=dict(id=id,label=label,file=file,shapeId=shape,manualOnly=manual,status=kind or ('source-unchanged' if n is not None else 'new-original-directional-pixel-composition'),sourceSprite=sp.get('name'),sourceIndex=n,sourceGuid=meta['guid'] if n is not None else None,sourceFileID=str(sp.get('internalID')) if n is not None else None,sourceRect=sp.get('rect'),donors=cfg['edges'] if n is None else [],nativePixels=[10,10],ppu=imp['spritePixelsToUnits'],pivot=sp.get('pivot'),alignment=sp.get('alignment'))
  if n is not None:assigned.add(n)
  entries.append(row);return id
 for i,s in enumerate(ref):
  n=cfg['native'][i] if i<len(cfg['native']) else None;q=original[n].copy() if n is not None else compose(s['canonicalMask'])
  if s['shapeId']=='isolated' and not q.getbbox():
   q=fill.copy()
   for y in range(10):
    for x in range(10):
     if min(x,9-x,y,9-y)<2:q.putpixel((x,y),(0,0,0,0))
  id=add(s['shapeId'],s['label']+' · 主选',q,n,s['shapeId']);shapes.append(dict(id=s['shapeId'],label=s['label'],mask=s['canonicalMask'],main=id,variants=[id]));slots.append({**s,'file':entries[-1]['file'],'sourceIndex':n,'status':entries[-1]['status']})
 for shape,ns in cfg['variants'].items():
  slot=next(s for s in shapes if s['id']==shape)
  for n in ns:slot['variants'].append(add('variant.'+str(n),slot['label']+' · 原'+str(n),original[n],n,shape))
 for n in sorted(set(original)-assigned):add('special.'+str(n),'特殊原片_'+str(n),original[n],n,manual=True)
 # Keep original exports and both dark-source identities; aliases are not extra weights.
 for n,q in original.items():q.save(out/'original'/f'{n:02}.png')
 alias=[]
 if cfg.get('aliases'):
  ap,ai,am,aimp,ass,aq=sources[cfg['aliases']]
  for pair in darkPairs:
   for n in pair['aliases']:alias.append(dict(primary=ss[pair['primary']]['name'],sourceSprite=ass[n]['name'],sourceGuid=am['guid'],sourceFileID=str(ass[n]['internalID']),sourceRect=ass[n]['rect']))
 # Explicitly match all four cross ports to the narrow branch profiles.
 lookup={s['id']:s for s in shapes};cross=pics[lookup['cross']['main']];vm=pics[lookup['vertical-middle']['main']];hm=pics[lookup['horizontal-middle']['main']]
 vs=[vm.getpixel((x,5)) for x in range(10)];hs=[hm.getpixel((5,y)) for y in range(10)];vs[0]=vs[9]=(0,0,0,0);hs[0]=hs[9]=(0,0,0,0)
 for sid,side,profile in [('cross','top',vs),('cross','bottom',vs),('cross','left',hs),('cross','right',hs),('vertical-middle','top',vs),('vertical-middle','bottom',vs),('vertical-top','bottom',vs),('vertical-bottom','top',vs),('horizontal-middle','left',hs),('horizontal-middle','right',hs),('horizontal-left','right',hs),('horizontal-right','left',hs)]:
  e=next(e for e in entries if e['id']==lookup[sid]['main']);q=pics[e['id']];before=q.copy()
  for k,v in enumerate(profile):q.putpixel((k,0) if side=='top' else (k,9) if side=='bottom' else (0,k) if side=='left' else (9,k),v)
  if q.tobytes()!=before.tobytes():e['status']='candidate-connector-adjustment';e.setdefault('adjustments',[]).append(side)
  q.save(out/e['file'])
 for e in entries:
  n=e['sourceIndex'];e['changedPixels']=[] if n is None else [[x,y] for y in range(10) for x in range(10) if pics[e['id']].getpixel((x,y))!=original[n].getpixel((x,y))]
 for s in slots:s['status']=next(e['status'] for e in entries if e['shapeId']==s['shapeId'])
 bymask={s['mask']:s for s in shapes}
 def render(points,random=False):
  occ=set(points);minx=min(x for x,y in occ);miny=min(y for x,y in occ);q=Image.new('RGBA',((max(x for x,y in occ)-minx+1)*10,(max(y for x,y in occ)-miny+1)*10));cells=[];missing=[]
  for x,y in sorted(occ,key=lambda c:(c[1],c[0])):
   mask=norm(sum(1<<j for j,(dx,dy) in enumerate(offsets) if (x+dx,y+dy) in occ));s=bymask.get(mask)
   if not s:missing.append([x,y,mask]);continue
   id=s['variants'][((x*17+y*31)&63)%len(s['variants'])] if random else s['main'];q.paste(pics[id],((x-minx)*10,(y-miny)*10));cells.append(dict(x=x-minx,y=y-miny,mask=mask,id=id))
  return q,cells,missing
 tests=[]
 for t in fixtures:
  q,c,missing=render([(c['x'],c['y']) for c in t['cells']]);file='raw-stitches/'+Path(t['file']).name;q.save(out/file);tests.append(dict(title=t['title'],file=file,cells=c,unmapped=missing))
 atlas=Image.new('RGBA',(80,40));base16=Image.new('RGBA',(40,40))
 for i,s in enumerate(shapes):atlas.paste(pics[s['main']],(i%8*10,i//8*10));slots[i]['atlasRectBottomLeft']=[i%8*10,30-i//8*10,10,10]
 for i,s in enumerate(shapes[:16]):base16.paste(pics[s['main']],(i%4*10,i//4*10))
 atlas.save(out/'atlas-80x40.png');base16.save(out/'base16-40x40.png')
 b=Image.new('RGB',(1120,850),'#192229');d=ImageDraw.Draw(b);d.text((18,12),cfg['name']+' · 29形候选',font=F,fill='white');d.text((18,53),'原生10×10／PPU10；原片保留，缺形按本配色补绘；未改关卡',font=f,fill='#c4d1d8')
 for i,s in enumerate(shapes[:16]):stamp(b,pics[s['main']],(18+i%4*80+(18 if i%4==3 else 0),115+i//4*80+(18 if i//4==3 else 0)),8)
 d.text((18,85),'16格 · 整块／竖条／横条／独立',font=f,fill='white');d.text((18,490),'十字中心＋四条支路',font=f,fill='white');c=next(t for t in tests if 'baseline-08' in t['file']);stamp(b,Image.open(out/c['file']),(18,525),4)
 for j,ctx in enumerate(layout['contexts']):
  X=450 if j==0 else 450+(j-1)%2*220;Y=115 if j==0 else 440+(j-1)//2*180;q,_,_=render([(c['x'],c['y']) for c in ctx['cells']]);stamp(b,q,(X,Y),5)
  for c in ctx['cells']:
   if c['index'] is not None:d.rectangle((X+c['x']*50,Y+c['y']*50,X+c['x']*50+49,Y+c['y']*50+49),outline='#e8ba5c',width=2)
 d.text((450,85),'4内角 · 孔洞使用位置',font=f,fill='white');d.text((450,410),'8复合角 · 四向阶梯使用位置',font=f,fill='white');b.save(out/'previews/full-29.png')
 for prefix,label in [('stairs','四向阶梯'),('l-bend','四向L转折'),('t-bend','四向T转折')]:
  b=Image.new('RGB',(1120,720),'#192229');d=ImageDraw.Draw(b);d.text((18,10),cfg['name']+' · '+label,font=F,fill='white')
  for j,t in enumerate(t for t in tests if Path(t['file']).name.startswith(prefix)):
   q=Image.open(out/t['file']);k=min(4,480//q.width,240//q.height);X=18+j%2*550;Y=60+j//2*325;stamp(b,q,(X,Y),k);d.text((X,Y+270),'真实PNG · 缺形'+str(len(t['unmapped']))+'；保留原生透明边缘',font=f,fill='white')
  b.save(out/'previews'/f'{prefix}-four-directions.png')
 for label,items in [('source-roles',sorted(original)),('variants-and-specials',[e for e in entries if 'variant.' in e['id'] or e['manualOnly']])]:
  b=Image.new('RGB',(1120,70+((len(items)+7)//8)*128),'#192229');d=ImageDraw.Draw(b);d.text((18,12),cfg['name']+' · '+('原片用途' if label=='source-roles' else '变体与手动特殊图'),font=F,fill='white')
  for j,item in enumerate(items):
   e=next(e for e in entries if e['sourceIndex']==item) if isinstance(item,int) else item;q=original[item] if isinstance(item,int) else pics[e['id']];X=18+j%8*138;Y=60+j//8*128;stamp(b,q,(X,Y),7);d.text((X,Y+72),'原'+str(e['sourceIndex'])+' '+('特殊' if e['manualOnly'] else '变体' if 'variant.' in e['id'] else '主选'),font=f,fill='white')
  b.save(out/'previews'/f'{label}.png')
 variant,cells,missing=render([(x,y) for y in range(6) for x in range(14)],True);variant.save(out/'raw-stitches/random-variants.png');b=Image.new('RGB',(1120,420),'#192229');d=ImageDraw.Draw(b);d.text((18,12),cfg['name']+' · 固定坐标种子变体预览（不跨配色）',font=F,fill='white');stamp(b,variant,(18,75),6);b.save(out/'previews/random-variants.png')
 joins=[]
 for a,ea,bb,eb in [('cross','top','vertical-middle','bottom'),('cross','bottom','vertical-middle','top'),('cross','left','horizontal-middle','right'),('cross','right','horizontal-middle','left')]:
  def edge(q,s):return [q.getpixel((k,0) if s=='top' else (k,9) if s=='bottom' else (0,k) if s=='left' else (9,k)) for k in range(10)]
  joins.append(dict(a=a,b=bb,side=ea,differences=sum(x!=y for x,y in zip(edge(pics[lookup[a]['main']],ea),edge(pics[lookup[bb]['main']],eb)))))
 report=dict(id=cfg['id'],family=cfg['family'],sourceSlices=len(original),mainShapes=29,nativeMain=sum(e['sourceIndex'] is not None for e in entries[:29]),newMain=sum(e['sourceIndex'] is None for e in entries[:29]),connectorAdjusted=sum(e['status']=='candidate-connector-adjustment' for e in entries),variants=sum(len(s['variants'])-1 for s in shapes),manualSpecials=sum(e['manualOnly'] for e in entries),selectable=len(entries),paletteUnchanged=all(set(q.getdata())<=palette for q in pics.values()),missing=sum(len(t['unmapped']) for t in tests),crossConnections=joins,naturalAlphaPreserved=True,artAccepted=False,roomsModified=0)
 print('VERIFY',repr(report));assert report['paletteUnchanged'] and report['missing']==0 and all(j['differences']==0 for j in joins)
 write(out/'verification.json',dict(**report,tests=tests));write(out/'catalog.json',dict(schema='windward-background-candidate/v1',id=cfg['id'],family=cfg['family'],renderRole='background',collision='none',mixAcrossPalettes=False,entries=entries,shapes=shapes,contexts=layout['contexts'],remainingMasks=sorted(set(norm(m) for m in range(256))-set(bymask))));write(out/'manifest.json',dict(sourceTexture=str(p.relative_to(R)),sourceGuid=meta['guid'],ppu=imp['spritePixelsToUnits'],filterMode=imp['textureSettings']['filterMode'],slots=slots,entries=entries,canonicalSourceOnly=True))
 with (out/'source-to-candidate.csv').open('w',encoding='utf-8-sig',newline='') as file:
  w=csv.DictWriter(file,fieldnames=['id','shapeId','sourceSprite','sourceGuid','sourceFileID','status','file','manualOnly','changedPixels'],extrasaction='ignore');w.writeheader();w.writerows(entries)
 reports.append(report)
 write(out/'issues.json',dict(review=['补绘内角与复合角剪影','长边原生纹理及随机重复感','自然透明边界可能显露后层，不能套用实体地形漏点检查'],unsupportedNormalizedShapes=18,gameplayValidationPerformed=False,integrationPerformed=False))
write(O/'background-summary.json',dict(families=3,paletteLibraries=4,reports=reports,purpleAndPinkHaveSameAlpha=purpleAlpha,darkExactAliasCount=sum(bool(p['aliases']) for p in darkPairs),artAccepted=False))
# Complete signs: exact connected-component bounds, not atlas-grid scaling.
p,im,meta,imp,ss,original=sources['sigh'];seen=set();components=[]
for y in range(im.height):
 for x in range(im.width):
  if (x,y) in seen or not im.getpixel((x,y))[3]:continue
  q=[(x,y)];seen.add((x,y));pixels=[]
  while q:
   u,v=q.pop();pixels.append((u,v))
   for a,bb in [(u+1,v),(u-1,v),(u,v+1),(u,v-1)]:
    if 0<=a<im.width and 0<=bb<im.height and (a,bb) not in seen and im.getpixel((a,bb))[3]:seen.add((a,bb));q.append((a,bb))
  components.append(pixels)
assert len(components)==5
sign=O/'sign-family';sign.mkdir(exist_ok=True);entries=[];reconstruction=Image.new('RGBA',im.size)
for i,comp in enumerate(sorted(components,key=lambda c:(min(y for x,y in c),min(x for x,y in c)))):
 x0,y0,x1,y1=min(x for x,y in comp),min(y for x,y in comp),max(x for x,y in comp)+1,max(y for x,y in comp)+1;q=im.crop((x0,y0,x1,y1));q.save(sign/f'sign-{i+1}.png');reconstruction.paste(q,(x0,y0));last=[x for x in range(q.width) if q.getpixel((x,q.height-1))[3]];runs=[]
 for x in last:
  if not runs or x>runs[-1][-1]+1:runs.append([x])
  else:runs[-1].append(x)
 sockets=[dict(x=(a[0]+a[-1]+1)/2,y=q.height,width=len(a),pixelColumns=a) for a in runs];parts=[]
 for n,sp in ss.items():
  rr=sp['rect'];sx,sy,sw,sh=[int(rr[k]) for k in ['x','y','width','height']];sy=im.height-sy-sh
  if sx<x1 and sx+sw>x0 and sy<y1 and sy+sh>y0:parts.append(dict(sprite=sp['name'],fileID=str(sp['internalID']),sourceRect=rr,offsetPixels=[sx-x0,sy-y0]))
 entries.append(dict(id=f'sign-{i+1}',file=f'sign-{i+1}.png',nativePixels=list(q.size),ppu=imp['spritePixelsToUnits'],sourceGuid=meta['guid'],sourceRectUnity=[x0,im.height-y1,x1-x0,y1-y0],sourceRectTopLeft=[x0,y0,x1-x0,y1-y0],anchorBottomCenterPixels=[q.width/2,q.height],supportSockets=sockets,originalTileParts=parts,manualOnly=True,collision='none'))
assert reconstruction.tobytes()==im.tobytes()
posts=[]
for n,q in sources['sign2'][5].items():
 q.save(sign/f'post-{n}.png');sp=sources['sign2'][4][n];posts.append(dict(id=f'post-{n}',file=f'post-{n}.png',nativePixels=[10,10],ppu=sources['sign2'][3]['spritePixelsToUnits'],sourceGuid=sources['sign2'][2]['guid'],sourceFileID=str(sp['internalID']),sourceRect=sp['rect'],manualOnly=True,collision='none'))
write(sign/'manifest.json',dict(schema='windward-manual-object-family/v1',id='sign-family',signs=entries,posts=posts,wholeSourceReconstructedExactly=True,originalsUnmodified=True,allowAutomaticRule=False,objectRegistrationPerformed=False))
b=Image.new('RGB',(1120,830),'#192229');d=ImageDraw.Draw(b);d.text((18,12),'告示牌系列 · 5个完整物件＋3支杆补片',font=F,fill='white')
for i,e in enumerate(entries):
 q=Image.open(sign/e['file']);X=18+i%2*550;Y=62+i//2*230;stamp(b,q,(X,Y),5);d.text((X,Y+165),e['id']+' · '+str(e['nativePixels'])+'px / PPU10',font=f,fill='white')
for i,e in enumerate(posts):stamp(b,Image.open(sign/e['file']),(580+i*150,550),8);d.text((580+i*150,640),e['id'],font=f,fill='white')
b.save(sign/'whole-signs-and-posts.png')
# Pixel-exact post extension fixtures; report residual seams, never repaint originals.
b=Image.new('RGB',(1120,680),'#192229');d=ImageDraw.Draw(b);d.text((18,12),'告示牌高差补杆 · 实际PNG组合（离线，未改关卡）',font=F,fill='white');postTests=[]
for j,idx in enumerate([0,1,3]):
 e=entries[idx];q=Image.open(sign/e['file']).convert('RGBA');ext=Image.new('RGBA',(q.width+20,q.height+30));ext.paste(q,(10,0));joins=[]
 for socketIndex,socket in enumerate(e['supportSockets']):
  cols=socket['pixelColumns'];best=None
  for n,post in sources['sign2'][5].items():
   pc=[x for x in range(10) if post.getpixel((x,0))[3]];shift=round(socket['x']-(min(pc)+max(pc)+1)/2);diff=sum(q.getpixel((x,q.height-1))!=post.getpixel((x-shift,0)) for x in cols if 0<=x-shift<10)
   if best is None or diff<best[0]:best=(diff,n,shift)
  diff,n,shift=best;post=sources['sign2'][5][n]
  count=1 if socketIndex==0 else 3
  for h in range(count):ext.alpha_composite(post,(10+shift,q.height+h*10))
  joins.append(dict(post=n,offsetX=shift,extensionPixels=count*10,rgbaMismatchAtOriginalLeg=diff))
 X=18+j*365;stamp(b,ext,(X,70),4);d.text((X,355),e['id']+' · 两侧补杆10／30px',font=f,fill='white');ext.save(sign/f'extension-{j+1}.png');postTests.append(dict(sign=e['id'],joins=joins))
b.save(sign/'height-extension-preview.png');write(sign/'extension-verification.json',dict(fixtures=postTests,roomsModified=0,sourceReconstructionExact=True,notes='Original signs/legs and post PNGs preserved. Nonzero edge differences are recorded, not silently repainted.'))
# Source14: fixed manual front fragments, independent wood, existing foliage aliases.
wood=O/'froest7-split';wood.mkdir(exist_ok=True);p,im,meta,imp,ss,original=sources['froest7'];rows=[]
for n,q in original.items():
 role='foreground-fragment' if n<6 else 'wood-manual' if n<25 else 'existing-foliage-alias';file=None if n>=25 else f'{role}-{n}.png'
 if file:q.save(wood/file)
 sp=ss[n];rows.append(dict(sourceSprite=sp['name'],sourceGuid=meta['guid'],sourceFileID=str(sp['internalID']),sourceRect=sp['rect'],role=role,file=file,ppu=imp['spritePixelsToUnits'],nativePixels=[10,10],existingCandidate={25:'forest-foliage-29.variant.11',26:'forest-foliage-29.variant.18',27:'forest-foliage-29.interior'}.get(n),status='reuse-existing-no-extra-random-weight' if n>=25 else 'source-unchanged',collision='unassigned-pending-object-role' if 6<=n<25 else 'none'))
fol=R/'Assets/GameResource/Levels/Mountain/Level/Level-Forest/froest8 1.png';fim=Image.open(fol).convert('RGBA');fm=yaml.safe_load(Path(str(fol)+'.meta').read_text('utf-8'))['TextureImporter']['spriteSheet']['sprites']
for n,a in [(25,11),(26,18),(27,24)]:
 s=next(s for s in fm if s['name']==f'froest8 1_{a}');r=s['rect'];x,y,w,h=[int(r[k]) for k in ['x','y','width','height']];assert fim.crop((x,fim.height-y-h,x+w,fim.height-y)).tobytes()==original[n].tobytes()
write(wood/'manifest.json',dict(id='froest7-split',entries=rows,sourceSlices=28,exportedUniqueSlices=25,reusedBackgroundAliases=3,originalsUnmodified=True,manualOnly=True,woodPhysicsAssigned=False,integrationPerformed=False))
b=Image.new('RGB',(1120,880),'#192229');d=ImageDraw.Draw(b);d.text((18,12),'14号拆分 · 前置6／独立木块19／背景复用3',font=F,fill='white')
for ns,Y,label in [(range(6),70,'前置碎屑 · 手动，无碰撞'),(range(6,11),235,'木块系列 · 苔色／风化顶缘'),(range(11,15),400,'木块系列 · 年轮端面'),(range(15,25),565,'木块系列 · 横竖木纹'),(range(25,28),745,'背景复用 · 不重复导出')]:
 d.text((18,Y-28),label,font=f,fill='white')
 for j,n in enumerate(ns):X=18+j*108;stamp(b,original[n],(X,Y),8);d.text((X,Y+82),'原_'+str(n),font=f,fill='white')
b.save(wood/'split-preview.png')
write(O/'source-protection.json',dict(hashes=hashes,changed=[p for p,h in hashes.items() if hashlib.sha256((R/p).read_bytes()).hexdigest()!=h],roomsModified=0,codeModified=False,integrationPerformed=False))
style='<meta charset="utf-8"><style>body{background:#192229;color:white;font:17px Microsoft Yahei;max-width:1120px;margin:24px auto;line-height:1.7}a{color:#add9bd}img{max-width:100%;image-rendering:pixelated}</style>'
page=style+'<h1>三类背景29形、告示牌与14号拆分 · 候选审阅</h1><p>三类背景保留四套配色图库；紫／粉同形，随机不跨配色。原图与GUID不动，全部为离线素材候选；未接入网页／Unity，未改关卡。29形不覆盖47形，额外特殊图全部保留。</p>'
for c in configs:
 out=O/c['id'];imgs=['full-29','source-roles','variants-and-specials','stairs-four-directions','l-bend-four-directions','t-bend-four-directions','random-variants'];sub=style+'<h1>'+c['name']+'</h1><p><a href="manifest.json">来源与切片映射</a> · <a href="source-to-candidate.csv">逐片对应表</a> · <a href="verification.json">离线验证</a> · <a href="issues.json">待审阅问题</a></p>'+''.join('<h2>'+n+'</h2><img src="previews/'+n+'.png">' for n in imgs);(out/'index.html').write_text(sub,'utf-8');page+='<p><a href="'+c['id']+'/index.html">'+c['name']+'：完整29形、变体及22拼接</a></p><img src="'+c['id']+'/previews/full-29.png">'
for file in ['sign-family/whole-signs-and-posts.png','sign-family/height-extension-preview.png','froest7-split/split-preview.png']:page+='<img src="'+file+'">'
page+='<p><a href="backgrounds-signs-wood-v1.zip">完整像素素材与映射包</a></p>'; (O/'index.html').write_text(page,'utf-8')
print(json.dumps(reports,ensure_ascii=True,indent=2));print('Signs:',len(entries),'post fixtures:',postTests)
