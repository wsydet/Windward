from pathlib import Path
import json, yaml, csv, hashlib, shutil, zipfile
from PIL import Image, ImageDraw, ImageFont
R=Path.cwd(); O=R/'docs/implementation/evidence/foliage-layered-v1-20261104';O.mkdir(exist_ok=True)
(O/'source-backup').mkdir(exist_ok=True)
for p in [R/'Assets/GameResource/Levels/Mountain/Level/Level-Forest/froest8 1.png',R/'Assets/GameResource/Levels/Mountain/Tile/froest8.png',R/'Assets/GameResource/Levels/Mountain/Tile/top6.png']:
 for q in [p,Path(str(p)+'.meta')]:shutil.copy2(q,O/'source-backup'/q.name)
if not (O/'progress-before.md').exists():shutil.copy2(R/'.utmp/foliage-layered-20261104/progress-before.md',O/'progress-before.md')
def load_source(name):
 S=R/name;M=Path(str(S)+'.meta');source=Image.open(S).convert('RGBA');meta=yaml.safe_load(M.read_text('utf-8-sig'));imp=meta['TextureImporter'];ss={int(t['name'].split('_')[-1]):t for t in imp['spriteSheet']['sprites']};original={}
 for n,t in ss.items():
  r=t['rect'];x,y,w,h=[int(r[k]) for k in ['x','y','width','height']];original[n]=source.crop((x,source.height-y-h,x+w,source.height-y))
 return S,M,source,meta,imp,ss,original
ref=json.loads((R/'docs/implementation/evidence/forest1-29-v5-20261104/manifest.json').read_text('utf-8'))['slots'];layout=json.loads((R/'docs/implementation/evidence/forest1-29-layout-v5a-20261104/layout.json').read_text('utf-8'));fixtures=json.loads((R/'docs/implementation/evidence/forest1-29-v5-20261104/verification.json').read_text('utf-8'))['tests']
configs=[dict(id='forest-foliage-29',name='森林枝叶背景',texture='Assets/GameResource/Levels/Mountain/Level/Level-Forest/froest8 1.png',root='Foliage29_20261104',native=[0,1,2,None,6,24,5,None,12,13,14,None,None,None,None,None,None,3,4,9,10],extra=[17,19,21,26],variants={'interior':[7,11,18],'edge-top':[23],'edge-bottom':[15,22],'edge-left':[20],'edge-right':[8,25],'inner-bottom-right':[16]},base=(26,54,29,255))]
F=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',23); f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',15);tiny=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',12)
def stamp(b,q,xy,k):
 q=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);bg=Image.new('RGB',q.size,'#303941');d=ImageDraw.Draw(bg)
 for y in range(0,q.height,8):
  for x in range(0,q.width,8):
   if (x//8+y//8)%2:d.rectangle((x,y,x+7,y+7),fill='#434c56')
 bg.paste(q,(0,0),q);b.paste(bg,xy)
offsets=[(1,0),(0,-1),(-1,0),(0,1),(1,-1),(-1,-1),(-1,1),(1,1)]
def norm(m):
 r=15
 for b,d in [(3,16),(6,32),(12,64),(9,128)]:
  if m&b==b:r|=d
 return m&r
reports=[];allassigned=[]
for cfg in configs:
 S,M,source,meta,imp,ss,original=load_source(cfg['texture'])
 out=O/cfg['id'];out.mkdir(exist_ok=True)
 for p in ['tiles','original','previews','raw-stitches']:(out/p).mkdir(exist_ok=True)
 assigned=[n for n in cfg['native'] if n is not None]+cfg['extra']+sum(cfg['variants'].values(),[]);assert len(assigned)==len(set(assigned)) and sorted(assigned)==sorted(ss);allassigned+=assigned
 for n in assigned:original[n].save(out/'original'/f'{n:02}.png')
 pics={};slots=[];entries=[];shapes=[];rows=[];unity='Assets/Game/Development/Windward/'+cfg['root'];prefix=cfg['id'].replace('-','')
 def candidate(n):return original[n].copy()
 # Original directional silhouettes, joined by two-pixel native-color stems.
 base=cfg['base'];transparent=(0,0,0,0);generated={}
 vm=original[6].copy();hm=original[1].copy()
 for y in range(10):
  for x in range(10):
   vm.putpixel((x,y),original[6 if x<5 else 5].getpixel((x,y)))
   hm.putpixel((x,y),original[1 if y<5 else 13].getpixel((x,y)))
   if x in [4,5]:vm.putpixel((x,y),base)
   if y in [4,5]:hm.putpixel((x,y),base)
 vs=[vm.getpixel((x,5)) for x in range(10)];hs=[hm.getpixel((5,y)) for y in range(10)];vs[0]=vs[9]=transparent;hs[0]=hs[9]=transparent
 for k in range(10):vm.putpixel((k,0),vs[k]);vm.putpixel((k,9),vs[k]);hm.putpixel((0,k),hs[k]);hm.putpixel((9,k),hs[k])
 generated[7]=vm;generated[13]=hm
 for idx,mid,cap,side in [(3,vm,1,'top'),(11,vm,13,'bottom'),(12,hm,6,'left'),(14,hm,5,'right')]:
  q=mid.copy()
  for y in range(10):
   for x in range(10):
    use=(side=='top' and y<4) or(side=='bottom' and y>=6)or(side=='left' and x<4)or(side=='right' and x>=6)
    if use:q.putpixel((x,y),original[cap].getpixel((x,y)))
  # Retain the matched stem only at the connected boundary.
  for k in range(10):
   pos=(k,9) if side=='top' else (k,0) if side=='bottom' else (9,k) if side=='left' else (0,k)
   q.putpixel(pos,vs[k] if side in ['top','bottom'] else hs[k])
  generated[idx]=q
 isolated=generated[3].copy()
 for y in range(6,10):
  for x in range(10):isolated.putpixel((x,y),generated[11].getpixel((x,y)))
 for y in range(4,6):
  for x in range(4,6):isolated.putpixel((x,y),base)
 generated[15]=isolated
 cross=original[24].copy()
 for y in range(10):
  for x in range(10):
   n=3 if y<5 and x<5 else 4 if y<5 else 9 if x<5 else 10;cross.putpixel((x,y),original[n].getpixel((x,y)))
 for k in range(10):cross.putpixel((k,0),vs[k]);cross.putpixel((k,9),vs[k]);cross.putpixel((0,k),hs[k]);cross.putpixel((9,k),hs[k])
 for y in range(4,6):
  for x in range(4,6):cross.putpixel((x,y),base)
 generated[16]=cross
 def add(key,label,q,shape='',n=None,manual=False,status='source-unchanged',donors=None):
  variant=cfg['id']+'.'+key;file='tiles/'+key+'.png';q.save(out/file);pics[variant]=q
  entries.append(dict(id=variant,label=label,shapeId=shape,manualOnly=manual,image=prefix+'/'+variant+'.png',unitySprite=unity+'/Sprites/'+variant+'.png'))
  row=dict(id=variant,shapeId=shape,label=label,sourceSprite=ss[n]['name'] if n is not None else '',sourceGuid=meta['guid'] if n is not None else '',sourceFileID=str(ss[n]['internalID']) if n is not None else '',status=status,donors=donors or [],file=file)
  if n is not None:row['changedPixels']=[[x,y] for y in range(10) for x in range(10) if q.getpixel((x,y))!=original[n].getpixel((x,y))]
  rows.append(row);return variant
 for i,s in enumerate(ref):
  n=cfg['native'][i] if i<len(cfg['native']) else None;donors=[]
  if n is not None:q=candidate(n);status='source-unchanged'
  elif i in generated:
   q=generated[i].copy();donors=[6,5,1,13] if i!=16 else [3,4,9,10,6,5,1,13];status='new-native-pixel-composition'
  else:
   side=s['openSide']; corner=s['emptyDiagonal'];e=cfg['native'][{'top':1,'bottom':9,'left':4,'right':6}[side]];ncorner=cfg['native'][{'top-left':17,'top-right':18,'bottom-left':19,'bottom-right':20}[corner]];donors=[e,ncorner];q=candidate(e);donor=candidate(ncorner)
   for y in range(10):
    for x in range(10):
     protected=(side=='top' and y<2) or (side=='bottom' and y>=8) or (side=='left' and x<2) or (side=='right' and x>=8);a=q.getpixel((x,y));b=donor.getpixel((x,y))
     if not protected and b[3]==0:q.putpixel((x,y),(0,0,0,0))
     elif not protected and a[3]==255 and b[3]==255 and sum(b[:3])>sum(a[:3]):q.putpixel((x,y),b)
   status='new-native-pixel-composition'
  key=s['shapeId'];v=add(key,s['label']+' · 主选',q,key,n,False,status,donors);slot=dict(shapeId=key,label=s['label'],canonicalMask=s['canonicalMask'],file=rows[-1]['file'],status=status,sourceSprite=rows[-1]['sourceSprite'],donors=donors);slots.append(slot)
  shapes.append(dict(id=key,label=s['label'],mask=s['canonicalMask'],main=v,variants=[v]))
 for key,ns in cfg['variants'].items():
  shape=next(s for s in shapes if s['id']==key)
  for n in ns:shape['variants'].append(add('variant.'+str(n),shape['label']+' · 原片_'+str(n),original[n],key,n))
 for n in cfg['extra']:add('special.'+str(n),'局部枝叶片段 · 原片_'+str(n),original[n],n=n,manual=True)
 bymask={s['mask']:s for s in shapes}
 def render(points):
  occupied=set(points);minx=min(x for x,y in occupied);miny=min(y for x,y in occupied);q=Image.new('RGBA',((max(x for x,y in occupied)-minx+1)*10,(max(y for x,y in occupied)-miny+1)*10));cells=[];missing=[]
  for x,y in sorted(occupied,key=lambda p:(p[1],p[0])):
   raw=sum(1<<i for i,(dx,dy) in enumerate(offsets) if (x+dx,y+dy) in occupied);m=norm(raw);s=bymask.get(m)
   if s:q.paste(pics[s['main']],((x-minx)*10,(y-miny)*10));cells.append(dict(x=x-minx,y=y-miny,mask=m,shapeId=s['id']))
   else:missing.append([x,y,m])
  leaks=[]
  def occ(x,y):return (x//10+minx,y//10+miny) in occupied
  for y in range(q.height):
   for x in range(q.width):
    if occ(x,y) and q.getpixel((x,y))[3]==0 and all(occ(x+dx,y+dy) for dx,dy in offsets[:4]):leaks.append([x,y])
  return q,cells,missing,leaks
 tests=[]
 for t in fixtures:
  q,c,missing,leaks=render([(c['x'],c['y']) for c in t['cells']]);file='raw-stitches/'+Path(t['file']).name;q.save(out/file);tests.append(dict(title=t['title'],file=file,cells=c,unmapped=missing,interiorAlphaLeaks=leaks))
 board=Image.new('RGB',(1120,850),'#1b2228');d=ImageDraw.Draw(board);d.text((18,14),cfg['name']+' · 29种候选 v1',font=F,fill='white');d.text((18,50),'真实10×10切片；金框表示新增内角／复合角的实际使用位置',font=f,fill='#c4cbd2')
 for i,s in enumerate(shapes[:16]):stamp(board,pics[s['main']],(18+i%4*80+(18 if i%4==3 else 0),115+i//4*80+(18 if i//4==3 else 0)),8)
 d.text((18,84),'基础16格 · 整块 / 竖条 / 横条 / 独立',font=f,fill='white');d.text((18,490),'第17块 · 十字中心接四条支路',font=f,fill='white');cross=next(t for t in tests if 'baseline-08' in t['file']);stamp(board,Image.open(out/cross['file']),(18,525),4)
 for j,ctx in enumerate(layout['contexts']):
  X=450 if j==0 else 450+(j-1)%2*220;Y=115 if j==0 else 440+(j-1)//2*180;q,*_=render([(c['x'],c['y']) for c in ctx['cells']]);stamp(board,q,(X,Y),5)
  for c in ctx['cells']:
   if c['index'] is not None:d.rectangle((X+c['x']*50,Y+c['y']*50,X+c['x']*50+49,Y+c['y']*50+49),outline='#e8ba5c',width=2)
 d.text((450,84),'4内角 · 带孔地形',font=f,fill='white');d.text((450,410),'8复合角 · 四向阶梯',font=f,fill='white');d.text((18,817),'独立候选素材；未改原贴图、正式关卡或冻结网页基准。',font=f,fill='#c4cbd2');board.save(out/'previews/full-29-use-index.png')
 for prefix,title in [('stairs','四向阶梯'),('l-bend','四向L转折'),('t-bend','四向T转折')]:
  b=Image.new('RGB',(1120,720),'#1b2228');d=ImageDraw.Draw(b);d.text((18,10),cfg['name']+' · '+title,font=F,fill='white')
  for j,t in enumerate(t for t in tests if Path(t['file']).name.startswith(prefix)):
   q=Image.open(out/t['file']);k=min(4,480//q.width,240//q.height);X=18+j%2*550;Y=60+j//2*325;stamp(b,q,(X,Y),k);d.text((X,Y+265),t['title']+' / 缺形'+str(len(t['unmapped']))+' / 漏点'+str(len(t['interiorAlphaLeaks'])),font=f,fill='white')
  b.save(out/'previews'/f'{prefix}-four-directions.png')
 b=Image.new('RGB',(1120,160+((len(assigned)+7)//8)*125),'#1b2228');d=ImageDraw.Draw(b);d.text((18,12),cfg['name']+' · 原始'+str(len(assigned))+'张及对应角色',font=F,fill='white')
 for i,n in enumerate(sorted(assigned)):
  row=next(r for r in rows if r['sourceSprite']==ss[n]['name']);X=18+i%8*138;Y=62+i//8*125;stamp(b,original[n],(X,Y),8);d.text((X,Y+81),'_'+str(n)+' '+('特殊' if not row['shapeId'] else '主选' if '.variant.' not in row['id'] else '变体'),font=f,fill='white')
 b.save(out/'previews/source-roles.png')
 b=Image.new('RGB',(1120,100+((len(entries)-29+7)//8)*140),'#1b2228');d=ImageDraw.Draw(b);d.text((18,12),'同部位变体与额外手动图',font=F,fill='white')
 for i,e in enumerate(entries[29:]):X=18+i%8*138;Y=60+i//8*140;stamp(b,pics[e['id']],(X,Y),8);d.text((X,Y+84),e['label'].replace(' · ','\n'),font=tiny,fill='white')
 b.save(out/'previews/variants-and-specials.png')
 atlas=Image.new('RGBA',(80,40))
 for i,s in enumerate(shapes):atlas.paste(pics[s['main']],(i%8*10,i//8*10));slots[i]['atlasRectBottomLeft']=[i%8*10,30-i//8*10,10,10]
 atlas.save(out/'atlas-80x40.png')
 catalog=dict(schema='windward-forest29/v1',id=cfg['id'],label=cfg['name']+' · 29种（新版）',revision=cfg['id']+'-20261104-r1',bucketCount=64,connectionGroup='windward.foliage',unityRoot=unity,entries=entries,shapes=shapes,contexts=layout['contexts'],missingImage=cfg['id'].replace('-','')+'/missing-shape.png',missingUnitySprite=unity+'/Sprites/missing-shape.png')
 (out/'catalog.json').write_text(json.dumps(catalog,ensure_ascii=False,indent=2),'utf-8');manifest=dict(sourceTexture=str(S.relative_to(R)),guid=meta['guid'],nativeCellPixels=[10,10],ppu=imp['spritePixelsToUnits'],pivot='original Center',sourceCount=len(assigned),slots=slots,entries=rows,remainingNormalizedMasks=sorted(set(norm(m) for m in range(256))-set(bymask)))
 (out/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),'utf-8')
 with (out/'source-to-candidate.csv').open('w',encoding='utf-8-sig',newline='') as file:
  writer=csv.DictWriter(file,fieldnames=['id','shapeId','label','sourceSprite','sourceGuid','sourceFileID','status','donors','file','changedPixels']);writer.writeheader();writer.writerows(rows)
 palette=set(p for n in assigned for p in original[n].getdata());report=dict(id=cfg['id'],sourceCount=len(assigned),mainSourceCount=sum(n is not None for n in cfg['native']),newMainCount=sum(not r['sourceSprite'] for r in rows),variants=sum(map(len,cfg['variants'].values())),manualSpecials=len(cfg['extra']),selectable=len(entries),paletteUnchanged=all(set(q.getdata())<=palette for q in pics.values()),missingTotal=sum(len(t['unmapped']) for t in tests),transparentPixelsInsideOccupancy=sum(len(t['interiorAlphaLeaks']) for t in tests),tests=tests,artAccepted=False,roomsModified=0)
 (out/'verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),'utf-8');reports.append({k:v for k,v in report.items() if k!='tests'})
 (out/'issues.md').write_text('# 尚需审阅\n\n29种不覆盖所有47种规范化邻域；额外原图只手动，不纳入自动形状。新图为原方向边纹与内角像素组合，未旋转／镜像，不引入颜色。像素补绘、边缘色差、窄条重复感仍需看图确认，缺形0不代表美术验收通过。未做关卡试铺、碰撞、Undo或运行验收。\n','utf-8')
 imgs=['full-29-use-index','source-roles','variants-and-specials','stairs-four-directions','l-bend-four-directions','t-bend-four-directions'];(out/'index.html').write_text('<meta charset="utf-8"><title>'+cfg['name']+'</title><style>body{background:#111820;color:white;font:16px Microsoft Yahei;max-width:1120px;margin:auto}img{max-width:100%;image-rendering:pixelated}</style><h1>'+cfg['name']+' · 候选审阅</h1>'+''.join('<h2>'+i+'</h2><img src="previews/'+i+'.png">' for i in imgs),'utf-8')
(O/'summary.json').write_text(json.dumps(dict(suites=reports,all27UniqueSourceSlicesRetained=True,sourceHashes={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in (O/'source-backup').iterdir()}),ensure_ascii=False,indent=2),'utf-8')
(O/'index.html').write_text('<meta charset="utf-8"><h1>剩余主体三套29形与top2核对</h1>'+''.join('<p><a href="'+c['id']+'/index.html">'+c['name']+'</a></p>' for c in configs),'utf-8')
print(json.dumps(reports,ensure_ascii=True,indent=2))
