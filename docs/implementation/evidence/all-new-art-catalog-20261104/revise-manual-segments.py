from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,yaml,hashlib,copy,shutil,collections,csv,zipfile
R=Path(r'C:/Users/wuyu/My/Windward');O=R/'docs/implementation/evidence/remaining-material-production-v1-20261104';B=O/'segmentation-v2';B.mkdir(exist_ok=True);P=R/'docs/implementation/terrain-art-progress-20261104.md'
def read(p):return json.loads(p.read_text('utf-8-sig'))
def write(p,v):p.write_text(json.dumps(v,ensure_ascii=False,indent=2),'utf-8')
objDoc=read(O/'manual-objects.json');assetDoc=read(O/'candidate-assets.json');objects=objDoc['objects'];assetList=assetDoc['assets'];assets={a['id']:a for a in assetList};oldById={o['id']:o for o in objects}
for name in ['manual-objects.json','candidate-assets.json','new-source-decisions.json']:
 if not (B/('before-'+name)).exists():shutil.copy2(O/name,B/('before-'+name))
def addAsset(key,q,origin):
 h=hashlib.sha256(str(q.size).encode()+q.tobytes()).hexdigest();match=next((a for a in assetList if a['rgbaSha256']==h),None)
 if match:return match['id']
 file='assets/'+key+'.png';q.save(O/file);a=dict(id=key,file=file,nativePixels=list(q.size),ppu=10,rgbaSha256=h,origin=origin);assetList.append(a);assets[key]=a;return key
def addObject(old,key,q,offset,family=None,role=None,parts=None):
 o=copy.deepcopy(old);o.update(id=key,asset=addAsset(key,q,dict(sourceNumber=9 if key.startswith('forest10.') else 20,sourceTopLeft=offset)),nativePixels=list(q.size),anchorPixelsBottomCenter=[q.width/2,q.height],sourceTopLeft=offset)
 if family:o['family']=family
 if role:o['renderRole']=role
 if parts is not None:o['sourceParts']=parts
 objects.append(o);return o
changes=[];replacement={}
# Three grid-aligned native vine sections:20px top,20px middle,8px bottom.
old=oldById['forest10.foreground-vine'];q=Image.open(O/assets[old['asset']]['file']).convert('RGBA');children=[]
for j,(y0,y1) in enumerate([(0,20),(20,40),(40,48)]):
 child=q.crop((0,y0,10,y1));parts=old['sourceParts'][j*2:j*2+2];o=addObject(old,'forest10.foreground-vine.'+['top','middle','bottom'][j],child,[old['sourceTopLeft'][0],old['sourceTopLeft'][1]+y0],parts=parts);children.append(o)
rebuild=Image.new('RGBA',q.size)
for child,y in zip(children,[0,20,40]):rebuild.paste(Image.open(O/assets[child['asset']]['file']),(0,y))
assert rebuild.tobytes()==q.tobytes();replacement[old['id']]=[o['id'] for o in children];changes.append(dict(old=old['id'],new=replacement[old['id']],sizes=[o['nativePixels'] for o in children],reconstructionRgbaDifferences=0))
# The lower tree alone remains one background object. Its two bottom source
# slices21/22 become independent foreground decorations.
source=R/'Assets/GameResource/Levels/Mountain/Tile/forest10.png';im=Image.open(source).convert('RGBA');meta=yaml.safe_load(Path(str(source)+'.meta').read_text('utf-8-sig'));ss={int(s['name'].rsplit('_',1)[-1]):s for s in meta['TextureImporter']['spriteSheet']['sprites']}
old=oldById['forest10.log.lower-with-leaves'];oldImage=Image.open(O/assets[old['asset']]['file']).convert('RGBA');children=[]
for ids,key,family,role in [([13,15,16,17,18,19],'forest10.log.lower','background-wood','background'),([21],'forest10.foreground-leaf.21','foreground-foliage','foreground'),([22],'forest10.foreground-leaf.22','foreground-foliage','foreground')]:
 parts=[p for p in old['sourceParts'] if int(p['sourceSprite'].rsplit('_',1)[-1]) in ids];xs=[int(ss[i]['rect']['x']) for i in ids];ys=[im.height-int(ss[i]['rect']['y'])-10 for i in ids];x0=min(xs);y0=min(ys);x1=max(xs)+10;y1=max(ys)+10;q=Image.new('RGBA',(x1-x0,y1-y0))
 for i,x,y in zip(ids,xs,ys):q.paste(im.crop((x,y,x+10,y+10)),(x-x0,y-y0))
 box=q.getbbox();q=q.crop(box);x0+=box[0];y0+=box[1];children.append(addObject(old,key,q,[x0,y0],family,role,parts))
rebuilt=Image.new('RGBA',im.size)
for o in children:rebuilt.alpha_composite(Image.open(O/assets[o['asset']]['file']).convert('RGBA'),tuple(o['sourceTopLeft']))
oldFull=Image.new('RGBA',im.size);oldFull.paste(oldImage,tuple(old['sourceTopLeft']));assert rebuilt.tobytes()==oldFull.tobytes();replacement[old['id']]=[o['id'] for o in children];changes.append(dict(old=old['id'],new=replacement[old['id']],roles=[o['renderRole'] for o in children],reconstructionRgbaDifferences=0))
# The indicated27x4 strip is a manual edge decoration: three9px native crops.
old=oldById['top2.other-hanging.13'];q=Image.open(O/assets[old['asset']]['file']).convert('RGBA');assert q.size==(27,4);children=[]
for j in range(3):children.append(addObject(old,'top2.edge-strip.part.'+str(j+1),q.crop((j*9,0,(j+1)*9,4)),[old['sourceTopLeft'][0]+j*9,old['sourceTopLeft'][1]],'other-edge','decoration'))
rebuild=Image.new('RGBA',q.size)
for j,o in enumerate(children):rebuild.paste(Image.open(O/assets[o['asset']]['file']),(j*9,0))
assert rebuild.tobytes()==q.tobytes();replacement[old['id']]=[o['id'] for o in children];changes.append(dict(old=old['id'],new=replacement[old['id']],sizes=[o['nativePixels'] for o in children],reconstructionRgbaDifferences=0))
objects[:]=[o for o in objects if o['id'] not in replacement];objDoc['objects']=objects;objDoc['segmentationRevision']='manual-segmentation-v2-20261104'
write(B/'changes.json',dict(changes=changes,originalPixelsUnchanged=True,allSplitReconstructionRgbaDifferences=0,rolesCorrected=True,roomsModified=0,codeModified=False))
# Replace all old object IDs in current source decision/coverage records. Source9
# pieces get exact per-slice ownership instead of the old composite ownership.
def walk(v):
 if isinstance(v,dict):
  if v.get('objectId') in replacement:v['objectIds']=replacement[v.pop('objectId')]
  for key,x in list(v.items()):
   if key in ['objects','objectIds'] and isinstance(x,list):v[key]=[child for id in x for child in replacement.get(id,[id])]
   else:walk(x)
 elif isinstance(v,list):
  for x in v:walk(x)
for name in ['new-source-decisions.json','all-source-slice-decisions.json']:
 p=O/name;doc=read(p);walk(doc)
 def correct(v):
  if isinstance(v,dict):
   if v.get('sourceNumber')==9 and 'sourceSprite' in v:
    i=int(v['sourceSprite'].rsplit('_',1)[-1]);owner=None
    if i in [4,6]:owner='forest10.foreground-vine.top'
    elif i in [12,14]:owner='forest10.foreground-vine.middle'
    elif i==20:owner='forest10.foreground-vine.bottom'
    elif i in [13,15,16,17,18,19]:owner='forest10.log.lower'
    elif i in [21,22]:owner='forest10.foreground-leaf.'+str(i)
    if owner:
     o=next(o for o in objects if o['id']==owner);v.pop('objectIds',None);v.update(objectId=owner,asset=o['asset'],renderRole=o['renderRole'],family=o['family'])
   for x in v.values():correct(x)
  elif isinstance(v,list):
   for x in v:correct(x)
 correct(doc);write(p,doc)
rows=read(O/'all-source-slice-decisions.json')
with (O/'all-source-slice-decisions.csv').open('w',encoding='utf-8-sig',newline='') as file:
 w=csv.DictWriter(file,fieldnames=list(rows[0]),extrasaction='ignore');w.writeheader();w.writerows(rows)
used={o['asset'] for o in objects}
for p in (O/'rules').glob('*/catalog.json'):used.update(e['asset'] for e in read(p)['entries'])
assetDoc.update(assets=[a for a in assetList if a['id'] in used],uniqueAssetCount=len(used));write(O/'candidate-assets.json',assetDoc)
F=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',23);f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',15)
families=[]
for family in sorted(set(o['family'] for o in objects)):
 os=[o for o in objects if o['family']==family];pages=[]
 for start in range(0,len(os),24):
  chunk=os[start:start+24];b=Image.new('RGB',(1120,65+math.ceil(len(chunk)/4)*190),'#192229') if False else Image.new('RGB',(1120,65+((len(chunk)+3)//4)*190),'#192229');d=ImageDraw.Draw(b);d.text((18,12),family+' · 手动物件／补片',font=F,fill='white')
  for j,o in enumerate(chunk):
   q=Image.open(O/assets[o['asset']]['file']).convert('RGBA');k=max(1,min(6,240//q.width,125//q.height));z=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);bg=Image.new('RGB',z.size,'#3d4953');bg.paste(z,(0,0),z);X=18+j%4*280;Y=60+j//4*190;b.paste(bg,(X,Y));d.text((X,Y+130),o['id'],font=f,fill='white')
  path='previews/'+family+'-'+str(start//24+1)+'.png';b.save(O/path);pages.append(path)
 families.append(dict(family=family,count=len(os),previews=pages))
objDoc['families']=families;write(O/'manual-objects.json',objDoc)
b=Image.new('RGB',(1120,760),'#192229');d=ImageDraw.Draw(b);d.text((18,12),'手动分段修正版 · 不缩放原像素／不改关卡',font=F,fill='white')
groups=[('藤蔓三段',[o for o in objects if o['id'].startswith('forest10.foreground-vine.')]),('树木整体＋下方两片前景',[o for o in objects if o['id']=='forest10.log.lower' or o['id'].startswith('forest10.foreground-leaf.')]),('暖色边饰三段',[o for o in objects if o['id'].startswith('top2.edge-strip.part.')])]
for row,(label,os) in enumerate(groups):
 Y=60+row*225;d.text((18,Y),label,font=f,fill='white')
 for col,o in enumerate(os):
  q=Image.open(O/assets[o['asset']]['file']).convert('RGBA');k=max(1,min(7,310//q.width,125//q.height));z=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);bg=Image.new('RGB',z.size,'#3d4953');bg.paste(z,(0,0),z);X=18+col*365;b.paste(bg,(X,Y+30));d.text((X,Y+165),str(o['nativePixels'])+'px · '+o['renderRole'],font=f,fill='white')
b.save(B/'corrected-segments.png')
summary=read(O/'summary.json');summary['uniqueAssets']=len(used);summary['manualSegmentationRevision']='v2';summary['manualObjectRecordsIncludingSupplements']=len(objects);write(O/'summary.json',summary)
p=O/'index.html';s=p.read_text('utf-8');s=s.replace('<h1>剩余素材候选制作与逐片去向</h1>','<h1>剩余素材候选制作与逐片去向</h1><p>手动分段以v2修正版为准。</p><img src="segmentation-v2/corrected-segments.png">');p.write_text(s,'utf-8')
print(json.dumps(dict(objects=len(objects),referencedAssets=len(used),changes=changes),ensure_ascii=True))
