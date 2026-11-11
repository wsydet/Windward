from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import yaml,json,hashlib,csv,shutil,zipfile,collections,math
R=Path(r'C:/Users/wuyu/My/Windward');O=R/'docs/implementation/evidence/remaining-material-production-v1-20261104';O.mkdir(exist_ok=True)
for n in ['assets','source-backup','previews','rules']:(O/n).mkdir(exist_ok=True)
P=R/'docs/implementation/terrain-art-progress-20261104.md'
if not (O/'progress-before.md').exists():shutil.copy2(P,O/'progress-before.md')
inventory=json.loads((R/'docs/implementation/evidence/remaining-art-inventory-20261104/manifest.json').read_text('utf-8'));srcs={s['number']:s for s in inventory['sources']};sources={};hashes={};decisions={};assets=[];assetByHash={};assetPics={};objects=[]
F=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',23);f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',15);tiny=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',12)
def write(p,v):p.write_text(json.dumps(v,ensure_ascii=False,indent=2),'utf-8')
def load(n):
 if n in sources:return sources[n]
 p=R/srcs[n]['path'];im=Image.open(p).convert('RGBA');meta=yaml.safe_load(Path(str(p)+'.meta').read_text('utf-8-sig'));imp=meta['TextureImporter'];cuts={}
 for sp in imp['spriteSheet']['sprites']:
  rect=sp['rect'];x,y,w,h=[int(rect[k]) for k in ['x','y','width','height']];idx=int(sp['name'].rsplit('_',1)[-1]);cuts[idx]=dict(sprite=sp,image=im.crop((x,im.height-y-h,x+w,im.height-y)),xy=[x,im.height-y-h])
 for q in [p,Path(str(p)+'.meta')]:hashes[str(q.relative_to(R))]=hashlib.sha256(q.read_bytes()).hexdigest();shutil.copy2(q,O/'source-backup'/q.name)
 sources[n]=dict(im=im,meta=meta,imp=imp,cuts=cuts);return sources[n]
def pixels(q):return list(q.get_flattened_data())
def rgbaHash(q):return hashlib.sha256(str(q.size).encode()+q.tobytes()).hexdigest()
def asset(key,q,origin=None):
 h=rgbaHash(q)
 if h in assetByHash:return assetByHash[h]
 id=key;file='assets/'+id+'.png';q.save(O/file);assets.append(dict(id=id,file=file,nativePixels=list(q.size),ppu=10,rgbaSha256=h,origin=origin));assetByHash[h]=id;assetPics[id]=q.copy();return id
def part(n,i):
 c=load(n)['cuts'][i];return dict(sourceNumber=n,sourceSprite=c['sprite']['name'],sourceGuid=load(n)['meta']['guid'],sourceFileID=str(c['sprite']['internalID']),sourceRect=c['sprite']['rect'],alignment=c['sprite']['alignment'],pivot=c['sprite']['pivot'])
def decide(n,i,action,**extra):
 assert (n,i) not in decisions,(n,i);decisions[n,i]=dict(**part(n,i),action=action,**extra)
def stamp(b,q,xy,k):
 q=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);bg=Image.new('RGB',q.size,'#34414b');d=ImageDraw.Draw(bg)
 for y in range(0,q.height,8):
  for x in range(0,q.width,8):
   if (x//8+y//8)%2:d.rectangle((x,y,x+7,y+7),fill='#43515b')
 bg.paste(q,(0,0),q);b.paste(bg,xy)
def makeObject(n,indices,family,key,role):
 s=load(n);cs=[s['cuts'][i] for i in indices];x0=min(c['xy'][0] for c in cs);y0=min(c['xy'][1] for c in cs);x1=max(c['xy'][0]+c['image'].width for c in cs);y1=max(c['xy'][1]+c['image'].height for c in cs);q=Image.new('RGBA',(x1-x0,y1-y0))
 for c in cs:q.paste(c['image'],(c['xy'][0]-x0,c['xy'][1]-y0))
 bbox=q.getbbox()
 if bbox:q=q.crop(bbox);x0+=bbox[0];y0+=bbox[1]
 aid=asset(key,q,dict(sourceNumber=n,sourceIndices=indices));obj=dict(id=key,family=family,renderRole=role,asset=aid,nativePixels=list(q.size),ppu=s['imp']['spritePixelsToUnits'],anchorPixelsBottomCenter=[q.width/2,q.height],sourceTopLeft=[x0,y0],sourceParts=[part(n,i) for i in indices],manualOnly=True,collision='none' if role!='body-other' else 'preserve-existing-pending-integration');objects.append(obj)
 for i in indices:decide(n,i,'manual-object-part',objectId=key,asset=aid,family=family,renderRole=role)
 return obj
def componentObjects(n,mask,family,prefix,role):
 # Every opaque pixel belongs to exactly one 8-connected component; tiny pieces
 # stay separate manual supplements and retain their original assembly positions.
 seen=set();comps=[]
 for y in range(mask.height):
  for x in range(mask.width):
   if (x,y) in seen or not mask.getpixel((x,y))[3]:continue
   todo=[(x,y)];seen.add((x,y));pts=[]
   while todo:
    a,bb=todo.pop();pts.append((a,bb))
    for dx in [-1,0,1]:
     for dy in [-1,0,1]:
      u,v=a+dx,bb+dy
      if 0<=u<mask.width and 0<=v<mask.height and (u,v) not in seen and mask.getpixel((u,v))[3]:seen.add((u,v));todo.append((u,v))
   comps.append(pts)
 out=[];rebuild=Image.new('RGBA',mask.size)
 for j,pts in enumerate(sorted(comps,key=lambda c:(min(y for x,y in c),min(x for x,y in c)))):
  x0=min(x for x,y in pts);x1=max(x for x,y in pts)+1;y0=min(y for x,y in pts);y1=max(y for x,y in pts)+1;q=Image.new('RGBA',(x1-x0,y1-y0))
  for x,y in pts:q.putpixel((x-x0,y-y0),mask.getpixel((x,y)));rebuild.putpixel((x,y),mask.getpixel((x,y)))
  key=prefix+'.'+str(j);aid=asset(key,q,dict(sourceNumber=n,sourceTopLeft=[x0,y0]));obj=dict(id=key,asset=aid,family=family,renderRole=role,nativePixels=list(q.size),ppu=load(n)['imp']['spritePixelsToUnits'],anchorPixelsBottomCenter=[q.width/2,q.height],sourceTopLeft=[x0,y0],opaquePixels=len(pts),manualSupplement=len(pts)<8,manualOnly=True,collision='none');objects.append(obj);out.append(obj)
 # Ignore RGB hidden under alpha0 when verifying pixel conservation.
 assert all((a==b) or (a[3]==b[3]==0) for a,b in zip(pixels(rebuild),pixels(mask)))
 return out
for n in [4,9,10,11,12,13,16,20,25,26,27]:load(n)
# Atlas4 is a strict57-slice subset of16, including both plants and stones.
dupes=[]
for i,c in load(4)['cuts'].items():
 matches=[j for j,z in load(16)['cuts'].items() if z['image'].size==c['image'].size and z['image'].tobytes()==c['image'].tobytes()];assert matches;target=matches[0];decide(4,i,'deduplicate-source',canonicalSourceNumber=16,canonicalSprite=load(16)['cuts'][target]['sprite']['name']);dupes.append(dict(duplicateSource=4,index=i,canonicalSource=16,canonicalIndex=target))
write(O/'grass22-to-grass1-deduplication.json',dict(duplicateSlices=dupes,canonicalReferencesOnly=True))
# Original native manual chunks remain available; wide objects are assembled from
# the original pixels rather than resizing each10px slice.
for i in range(7):makeObject(16,[i],'weeds',f'grass.weed.{i}','body-overlay')
# Stone+twig shapes occupy two grid rows; each connected island is a manual object.
s=load(16);stoneMask=Image.new('RGBA',s['im'].size)
for i in range(7,24):c=s['cuts'][i];stoneMask.paste(c['image'],tuple(c['xy']))
stoneObjects=componentObjects(16,stoneMask,'stones','grass.stone','decoration')
for i in range(7,24):decide(16,i,'stone-family-source-part',family='stones',objects=[o['id'] for o in stoneObjects],renderRole='decoration',sourceAssemblyRetained=True)
# Explicit source9 and10 object recipes follow the inspected original rectangles.
makeObject(9,[4,6,12,14,20],'foreground-vines','forest10.foreground-vine','foreground')
for i in range(4):makeObject(9,[i],'background-particles',f'forest10.particle.{i}','background')
makeObject(9,[5,7,8,9,10,11],'background-wood','forest10.log.upper','background')
makeObject(9,[13,15,16,17,18,19,21,22],'background-wood','forest10.log.lower-with-leaves','background')
makeObject(9,[23,24],'background-wood','forest10.stump','background')
for i in range(3):makeObject(10,[i],'body-other',f'forest11.body-other.{i}','body-other')
for ids,key in [([3,4,7],'curve'),([5,8,10],'left'),([6,9,11],'right')]:makeObject(10,ids,'background-roots','forest11.root.'+key,'background')
# Forest12 natural silhouettes: complete connected pieces and tiny detached tips
# with a source-position assembly recipe (all48 slices preserved).
s=load(11);bgObjects=componentObjects(11,s['im'],'background-foliage','forest12.background','background')
for i in s['cuts']:decide(11,i,'background-object-source-part',family='background-foliage',objects=[o['id'] for o in bgObjects],sourceAssemblyRetained=True)
# Top2 is a mixed atlas. Classify opaque pixels spatially, including tiles that
# straddle two object families, so no gold trim is baked into a neighboring rock.
s=load(20);masks={family:Image.new('RGBA',s['im'].size) for family in ['stones','weeds','other-edge','other-hanging','other-fence','other-flags']};perPixel={}
for y in range(s['im'].height):
 for x in range(s['im'].width):
  px=s['im'].getpixel((x,y))
  if not px[3]:continue
  if y>=63 and (x<100 or (min(px[:3])>230 and max(px[:3])-min(px[:3])<5)):family='other-flags'
  elif px[1]>=px[0] and px[2]<px[1]*.8:family='weeds'
  elif y>=49 and x<56:family='other-fence'
  elif (x>=100 and y<20) or (y>=32 and ((36<=x<70 and y<50)or x>=70)):family='stones'
  elif (20<=y<32) or (32<=y<49 and x<36):family='weeds'
  elif x>=35 and y<20:family='other-hanging'
  else:family='other-edge'
  masks[family].putpixel((x,y),px);perPixel[x,y]=family
top2Objects={family:componentObjects(20,q,family,'top2.'+family,'decoration') for family,q in masks.items()}
assert sum(sum(p[3]>0 for p in pixels(q)) for q in masks.values())==sum(p[3]>0 for p in pixels(s['im']))
for i,c in s['cuts'].items():
 x0,y0=c['xy'];families=collections.Counter(perPixel[x0+x,y0+y] for y in range(c['image'].height) for x in range(c['image'].width) if c['image'].getpixel((x,y))[3]);decide(20,i,'manual-family-pixel-parts',families=dict(families),objectIds=[o['id'] for family in families for o in top2Objects[family]],splitMixedCell=len(families)>1,sourceAssemblyRetained=True)
# Forest edge supplements: only26 is an exact duplicate of the adopted library.
audit=json.loads((R/'docs/implementation/evidence/final-material-classification-20261104/forest-fragment-pixel-audit.json').read_text('utf-8'))['rows']
for n in [12,27]:
 for i,c in load(n)['cuts'].items():
  aid=asset(f'forest.special.{n}.{i}',c['image'],part(n,i));decide(n,i,'manual-body-special',asset=aid,family='forest1-specials',automaticRule=False)
for i,c in load(26)['cuts'].items():
 row=next(r for r in audit if r['sourceNumber']==26 and r['sprite']==c['sprite']['name']);assert row['exactCurrentCandidateMatches'];decide(26,i,'reuse-existing-canonical',canonicalAsset=row['exactCurrentCandidateMatches'][0],automaticExtraWeight=False)
# Source25 top region is background object art, bottom is a separate soil family.
s=load(25);mask=Image.new('RGBA',s['im'].size)
for i in range(11):c=s['cuts'][i];mask.paste(c['image'],tuple(c['xy']))
soilDecor=componentObjects(25,mask,'background-tree-and-stump','walls21.background','background')
for i in range(11):decide(25,i,'background-object-source-part',family='background-tree-and-stump',objects=[o['id'] for o in soilDecor],sourceAssemblyRetained=True)
#29 shape definitions are shared, while each material retains its own pixel art.
ref=json.loads((R/'docs/implementation/evidence/forest1-29-v5-20261104/manifest.json').read_text('utf-8'))['slots'];layout=json.loads((R/'docs/implementation/evidence/forest1-29-layout-v5a-20261104/layout.json').read_text('utf-8'));fixtures=json.loads((R/'docs/implementation/evidence/forest1-29-v5-20261104/verification.json').read_text('utf-8'))['tests'];offsets=[(1,0),(0,-1),(-1,0),(0,1),(1,-1),(-1,-1),(-1,1),(1,1)]
def norm(m):
 r=15
 for b,d in [(3,16),(6,32),(12,64),(9,128)]:
  if m&b==b:r|=d
 return m&r
reports=[]
configs=[dict(id='bright-moss-overlay-29',name='明亮苔草 · 主体覆盖装饰',source=16,indices=list(range(24,67)),kind='overlay',top=29,left=26,right=27,bottom=40),dict(id='forest-grass-overlay-29',name='森林草边 · 主体覆盖装饰',source=13,indices=list(range(30)),kind='overlay',top=0,left=13,right=21,bottom=27),dict(id='walls21-soil-29',name='暗褐泥土 · 独立主体',source=25,indices=list(range(11,26)),kind='body',fill=11,top=17,left=19,right=18,bottom=25)]
for cfg in configs:
 n=cfg['source'];s=load(n);out=O/'rules'/cfg['id'];out.mkdir(exist_ok=True);(out/'previews').mkdir(exist_ok=True);(out/'raw-stitches').mkdir(exist_ok=True);pal=set(px for i in cfg['indices'] for px in pixels(s['cuts'][i]['image']))|{(0,0,0,0)};clear=(0,0,0,0)
 fill=s['cuts'][cfg['fill']]['image'].copy() if cfg['kind']=='body' else Image.new('RGBA',(10,10));edges={}
 for side in ['top','left','right','bottom']:
  src=s['cuts'][cfg[side]]['image'];q=Image.new('RGBA',(10,10))
  if cfg['kind']=='body':q=src.copy()
  elif side in ['top','bottom']:
   # Keep original hanging grass direction; reposition, never mirror or rescale.
   for y in range(4):
    for x in range(10):q.putpixel((x,y if side=='top' else y+6),src.getpixel((x,y)))
  else:
   for y in range(10):
    occupied=[x for x in range(10) if src.getpixel((x,y))[3]]
    if not occupied:continue
    start=min(occupied) if side=='left' else max(occupied);offset=min(start,2) if side=='left' else 9-min(9-start,2)
    for k in range(3):
     X=start+k if side=='left' else start-k;dest=offset+k if side=='left' else offset-k
     if 0<=X<10 and 0<=dest<10:q.putpixel((dest,y),src.getpixel((X,y)))
  edges[side]=q
 entries=[];shapes=[];mains={};sourceEntries={}
 for slot in ref:
  mask=slot['canonicalMask'];q=fill.copy();openSides=[side for bit,side in [(1,'right'),(2,'top'),(4,'left'),(8,'bottom')] if not mask&bit]
  if cfg['kind']=='body':
   for y in range(10):
    for x in range(10):
     ds={'left':x,'right':9-x,'top':y,'bottom':9-y}
     if openSides:
      side=min(openSides,key=lambda z:ds[z]);v=edges[side].getpixel((x,y));q.putpixel((x,y),v if all(edges[z].getpixel((x,y))[3] for z in openSides) else clear)
   # Small native-scale corner cutoffs keep the low-contrast original soil style.
   for bits,corner in [(6,'top-left'),(3,'top-right'),(12,'bottom-left'),(9,'bottom-right')]:
    if mask&bits==0:
     X=0 if 'left' in corner else 9;Y=0 if 'top' in corner else 9;q.putpixel((X,Y),clear)
  else:
   for side in openSides:q.alpha_composite(edges[side])
  for bits,diag,corner in [(6,32,'top-left'),(3,16,'top-right'),(12,64,'bottom-left'),(9,128,'bottom-right')]:
   if mask&bits==bits and not mask&diag:
    for y in range(3):
     for x in range(3):
      X=x if 'left' in corner else 9-x;Y=y if 'top' in corner else 9-y
      if cfg['kind']=='body':
       if x+y<2:q.putpixel((X,Y),clear)
      elif x+y in [2,3]:
       donor=edges['top'].getpixel(((x+y+2)%10,0));donor=donor if donor[3] else next(px for px in pixels(s['cuts'][cfg['top']]['image']) if px[3]);q.putpixel((X,Y),donor)
  id=cfg['id']+'.'+slot['shapeId'];aid=asset(id,q,dict(composition='native-directional-pixels',sourceNumber=n,donorIndices=[cfg[k] for k in ['top','left','right','bottom']],sourceFill=cfg.get('fill')));mains[slot['shapeId']]=q;entries.append(dict(id=id,shapeId=slot['shapeId'],asset=aid,status='new-native-pixel-composition',manualOnly=False));shapes.append(dict(id=slot['shapeId'],label=slot['label'],mask=mask,main=id,variants=[id]))
 # Match branch ports only for solid-body soil. Overlay interiors/ports are allowed
 # to be transparent so the underlying terrain remains visible.
 if cfg['kind']=='body':
  vm=mains['vertical-middle'];hm=mains['horizontal-middle'];vs=[vm.getpixel((x,5)) for x in range(10)];hs=[hm.getpixel((5,y)) for y in range(10)];vs[0]=vs[9]=clear;hs[0]=hs[9]=clear
  for key,side,profile in [('cross','top',vs),('cross','bottom',vs),('cross','left',hs),('cross','right',hs),('vertical-middle','top',vs),('vertical-middle','bottom',vs),('vertical-top','bottom',vs),('vertical-bottom','top',vs),('horizontal-middle','left',hs),('horizontal-middle','right',hs),('horizontal-left','right',hs),('horizontal-right','left',hs)]:
   q=mains[key]
   for k,v in enumerate(profile):q.putpixel((k,0) if side=='top' else (k,9) if side=='bottom' else (0,k) if side=='left' else (9,k),v)
  for entry in entries:entry['asset']=asset(entry['id']+'.ports',mains[entry['shapeId']],dict(sourceNumber=n,operation='connector-boundary-match'))
 # Preserve all native pieces. Only known interior fill variants enter the soil
 # automatic pool; ambiguous native fragments remain explicitly manual.
 for i in cfg['indices']:
  q=s['cuts'][i]['image'];aid=asset(cfg['id']+'.original.'+str(i),q,part(n,i));isInterior=cfg['kind']=='body' and i in [11,16];id=cfg['id']+'.original.'+str(i);entry=dict(id=id,asset=aid,shapeId='interior' if isInterior else None,status='source-unchanged',manualOnly=not isInterior);entries.append(entry);sourceEntries[i]=id
  if isInterior:next(sh for sh in shapes if sh['id']=='interior')['variants'].append(id)
  decide(n,i,'rule-original-variant' if isInterior else 'rule-manual-special',rule=cfg['id'],entry=id,asset=aid,automatic=isInterior)
 lookup={e['id']:e for e in entries};bymask={sh['mask']:sh for sh in shapes}
 def render(points,underlay=False):
  occ=set(points);minx=min(x for x,y in occ);miny=min(y for x,y in occ);q=Image.new('RGBA',((max(x for x,y in occ)-minx+1)*10,(max(y for x,y in occ)-miny+1)*10));missing=[];cells=[]
  for x,y in sorted(occ,key=lambda c:(c[1],c[0])):
   mask=norm(sum(1<<k for k,(dx,dy) in enumerate(offsets) if (x+dx,y+dy) in occ));sh=bymask.get(mask)
   if not sh:missing.append([x,y,mask]);continue
   pic=assetPics[lookup[sh['main']]['asset']];q.paste(pic,((x-minx)*10,(y-miny)*10));cells.append(dict(x=x-minx,y=y-miny,mask=mask,entry=sh['main']))
  return q,cells,missing
 tests=[]
 for t in fixtures:
  q,c,miss=render([(c['x'],c['y']) for c in t['cells']]);file='raw-stitches/'+Path(t['file']).name;q.save(out/file);tests.append(dict(title=t['title'],file=file,cells=c,missing=miss))
 board=Image.new('RGB',(1120,850),'#192229');d=ImageDraw.Draw(board);d.text((18,12),cfg['name']+' · 29形候选',font=F,fill='white');d.text((18,51),'保持10×10／PPU10；原片全部保留手动；未接入工具或改关卡',font=f,fill='#c6d4db')
 atlas=Image.new('RGBA',(80,40));maprows=[]
 for j,sh in enumerate(shapes):
  q=assetPics[lookup[sh['main']]['asset']];atlas.paste(q,(j%8*10,j//8*10));maprows.append(dict(shape=sh['id'],mask=sh['mask'],asset=lookup[sh['main']]['asset'],rectBottomLeft=[j%8*10,30-j//8*10,10,10]))
  if j<16:stamp(board,q,(18+j%4*80+(18 if j%4==3 else 0),115+j//4*80+(18 if j//4==3 else 0)),8)
 atlas.save(out/'atlas-80x40.png');d.text((18,85),'16格整块／窄条／独立；透明处显示底层',font=f,fill='white');cross=next(t for t in tests if 'baseline-08' in t['file']);stamp(board,Image.open(out/cross['file']),(18,525),4);d.text((18,490),'十字中心实际接四条支路',font=f,fill='white')
 for j,ctx in enumerate(layout['contexts']):
  X=450 if j==0 else 450+(j-1)%2*220;Y=115 if j==0 else 440+(j-1)//2*180;q,_,_=render([(c['x'],c['y']) for c in ctx['cells']]);stamp(board,q,(X,Y),5)
  for c in ctx['cells']:
   if c['index'] is not None:d.rectangle((X+c['x']*50,Y+c['y']*50,X+c['x']*50+49,Y+c['y']*50+49),outline='#e9bd63',width=2)
 d.text((450,85),'4内角 · 带孔位置',font=f,fill='white');d.text((450,410),'8复合角 · 四向阶梯位置',font=f,fill='white');board.save(out/'previews/full-29.png')
 for prefix,label in [('stairs','四向阶梯'),('l-bend','四向L转折'),('t-bend','四向T转折')]:
  b=Image.new('RGB',(1120,720),'#192229');d=ImageDraw.Draw(b);d.text((18,10),cfg['name']+' · '+label,font=F,fill='white')
  for j,t in enumerate(t for t in tests if Path(t['file']).name.startswith(prefix)):
   q=Image.open(out/t['file']);k=min(4,480//q.width,240//q.height);X=18+j%2*550;Y=60+j//2*325;stamp(b,q,(X,Y),k);d.text((X,Y+270),'缺形 '+str(len(t['missing']))+' · 实际PNG离线拼接',font=f,fill='white')
  b.save(out/'previews'/f'{prefix}.png')
 b=Image.new('RGB',(1120,70+((len(cfg['indices'])+7)//8)*125),'#192229');d=ImageDraw.Draw(b);d.text((18,10),cfg['name']+' · 原片变体／手动特殊图',font=F,fill='white')
 for j,i in enumerate(cfg['indices']):X=18+j%8*138;Y=60+j//8*125;stamp(b,s['cuts'][i]['image'],(X,Y),7);d.text((X,Y+74),'原_'+str(i),font=f,fill='white')
 b.save(out/'previews/native-specials.png')
 remaining=sorted(set(norm(m) for m in range(256))-set(bymask));assert len(remaining)==18;assert all(set(pixels(assetPics[e['asset']]))<=pal for e in entries);assert sum(len(t['missing']) for t in tests)==0;assert mains['cross'].tobytes()!=mains['interior'].tobytes()
 catalog=dict(schema='windward-rule-art-candidate/v1',id=cfg['id'],kind=cfg['kind'],renderRole='body-overlay' if cfg['kind']=='overlay' else 'body',relativeOrder='body < overlay < player' if cfg['kind']=='overlay' else 'body',collision='none' if cfg['kind']=='overlay' else 'requires-body-authoring-on-later-integration',entries=entries,shapes=shapes,contexts=layout['contexts'],unsupportedMasks=remaining,pixelCell=[10,10],ppu=10,automaticAndManualShareLibrary=True,transparentInteriorIntent=cfg['kind']=='overlay',productionStatus='candidate-art-awaiting-review',integrationPerformed=False)
 write(out/'catalog.json',catalog);write(out/'atlas-map.json',maprows);write(out/'verification.json',dict(patterns=22,missing=0,paletteUnchanged=True,mask15DiffersFrom255=True,tests=tests,roomsModified=0));reports.append(dict(id=cfg['id'],name=cfg['name'],mainShapes=29,nativePieces=len(cfg['indices']),manualSpecials=sum(e['manualOnly'] for e in entries),patterns=22,missing=0,role=catalog['renderRole']))
 for entry in entries:
  if entry['status']=='source-unchanged':entry['sourceParts']=[part(n,int(entry['id'].rsplit('.',1)[-1]))]
 write(out/'catalog.json',catalog)
style='<meta charset="utf-8"><style>body{background:#192229;color:white;font:17px Microsoft Yahei;max-width:1120px;margin:24px auto;line-height:1.8}a{color:#addac0}img{max-width:100%;image-rendering:pixelated}td,th{padding:8px;border:1px solid #65727b}table{border-collapse:collapse}</style>'
for report in reports:
 out=O/'rules'/report['id'];page=style+'<h1>'+report['name']+'</h1><p>候选素材与映射，尚未双端接入或试铺；29形不覆盖所有47形，原特殊片手动保留。</p><p><a href="catalog.json">规则图形与变体</a> · <a href="atlas-map.json">切片映射</a></p>'
 for name in ['full-29','native-specials','stairs','l-bend','t-bend']:page+='<img src="previews/'+name+'.png">'
 (out/'index.html').write_text(page,'utf-8')
# Per-family pages preserve object dimensions and tiny isolated supplements.
families=sorted(set(o['family'] for o in objects));familyPages=[]
for family in families:
 os=[o for o in objects if o['family']==family];pages=[]
 for start in range(0,len(os),24):
  chunk=os[start:start+24];b=Image.new('RGB',(1120,65+math.ceil(len(chunk)/4)*190),'#192229');d=ImageDraw.Draw(b);d.text((18,12),family+' · 手动物件／补片',font=F,fill='white')
  for j,obj in enumerate(chunk):
   q=assetPics[obj['asset']];k=max(1,min(6,240//q.width,125//q.height));X=18+j%4*280;Y=60+j//4*190;stamp(b,q,(X,Y),k);d.text((X,Y+128),obj['id'],font=tiny,fill='white');d.text((X,Y+147),str(obj['nativePixels'])+'px · '+obj['renderRole'],font=tiny,fill='#c8d5db')
  file='previews/'+family+'-'+str(start//24+1)+'.png';b.save(O/file);pages.append(file)
 familyPages.append(dict(family=family,count=len(os),previews=pages))
write(O/'manual-objects.json',dict(objects=objects,families=familyPages,sourcePositionRecipesRetained=True,componentExtraction='8-connected components; detached tiny tips remain manual supplements and source-position recipes reconstruct the source exactly.',runtimeIntegrationPerformed=False))
write(O/'candidate-assets.json',dict(assets=assets,uniqueAssetCount=len(assets),rgbaDeduplicated=True))
write(O/'new-source-decisions.json',dict(decisions=list(decisions.values()),ruleLibraries=reports))
# Every newly handled source slice must be assigned exactly once.
for n in [4,9,10,11,12,13,16,20,25,26,27]:assert set(i for nn,i in decisions if nn==n)==set(load(n)['cuts']),(n,'unassigned source')
write(O/'source-protection.json',dict(hashes=hashes,changed=[p for p,h in hashes.items() if hashlib.sha256((R/p).read_bytes()).hexdigest()!=h],roomsModified=0,codeModified=False))
page=style+'<h1>剩余素材候选制作与逐片去向</h1><p>原生像素，不改原图、关卡或代码。4号57片复用16号；26号9片复用已有森林。蘑菇未来停用，不在当前关卡删除。主体覆盖装饰位于主体上、玩家下。物件保留源坐标、尺寸、锚点与零散补片。</p>'
for report in reports:page+='<p><a href="rules/'+report['id']+'/index.html">'+report['name']+'：完整29形、特殊图及22拼接</a></p><img src="rules/'+report['id']+'/previews/full-29.png">'
for fam in familyPages:
 page+='<h2>'+fam['family']+'（'+str(fam['count'])+'个物件／补片）</h2>'+''.join('<img src="'+p+'">' for p in fam['previews'])
page+='<p><a href="new-source-decisions.json">逐片处理结果</a> · <a href="manual-objects.json">整体物件与补片映射</a> · <a href="all-source-coverage.json">全部来源覆盖审计</a> · <a href="remaining-materials-v1.zip">完整交付包</a></p>'; (O/'index.html').write_text(page,'utf-8')
print(json.dumps(dict(assignedSlices=len(decisions),uniqueAssets=len(assets),manualObjects=len(objects),ruleLibraries=reports,families=familyPages),ensure_ascii=True,indent=2))
