from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,re,math,shutil,zipfile,collections
R=Path(r'C:/Users/wuyu/My/Windward');C=R/'docs/implementation/evidence/all-new-art-catalog-20261104';O=R/'docs/implementation/evidence/canonical-atlas-preview-v1-20261104';O.mkdir(exist_ok=True)
for n in ['atlases','previews','pages']:(O/n).mkdir(exist_ok=True)
def read(p):return json.loads(p.read_text('utf-8-sig'))
def write(p,v):p.write_text(json.dumps(v,ensure_ascii=False,indent=2),'utf-8')
cat=read(C/'catalog.json');objects=read(R/'docs/implementation/evidence/remaining-material-production-v1-20261104/manual-objects.json')['objects'];objectById={o['id']:o for o in objects};groups=[];entries=[];pictures={}
for rule in cat['rules']:
 g=dict(id=rule['id'],label=rule['name'],category=rule['category'],kind='rule',priorStatus=rule['status'],entries=[],sourceCatalog=rule['sourceCatalog']);groups.append(g)
 source=read(R/rule['sourceCatalog']);main={s['main']:i for i,s in enumerate(source['shapes'])}
 for e in rule['entries']:
  key='rule:'+g['id']+':'+e['id'];v=dict(key=key,entryId=e['id'],group=g['id'],label=e['label'],image=e['image'],shapeId=e.get('shapeId'),manualOnly=e['manualOnly'],mainIndex=main.get(e['id']),ppu=10,pivotNormalized=[.5,.5],logicalSourceCatalog=rule['sourceCatalog']);g['entries'].append(key);entries.append(v)
manual={}
for family in cat['manualGroupsDetail']:
 id='miscellaneous' if family['id'] in ['other-edge','other-hanging','other-fence','other-flags'] else 'manual.'+family['id']
 if id not in manual:manual[id]=dict(id=id,label='杂物：边饰／悬垂／围栏／彩旗' if id=='miscellaneous' else family['name'],category='手动',kind='manual',priorStatus=family['status'],entries=[]);groups.append(manual[id])
 for e in family['entries']:
  key='manual:'+family['id']+':'+e['id'];obj=objectById.get(e['id']);pivot=[.5,0] if obj and obj['renderRole']!='body-other' else [.5,.5]
  if family['id']=='sign-family' and e['id'].startswith('sign-'):pivot=[.5,0]
  role=obj.get('renderRole') if obj else None
  # Accepted distinction: asset appearance does not force player occlusion.
  allowed=['TerrainDecor','ForegroundOcclusion'] if role=='foreground' else None
  v=dict(key=key,entryId=e['id'],group=id,label=family['name']+' · '+e['id'],image=e['image'],ppu=10,pivotNormalized=pivot,sourceFamily=family['id'],sourceRenderRole=role,proposedDefaultVisualRole='TerrainDecor' if role=='foreground' else role,allowedVisualRoles=allowed,placementProfileStatus='candidate-proposal-not-applied-to-Unity');manual[id]['entries'].append(key);entries.append(v)
byKey={e['key']:e for e in entries};owners=collections.defaultdict(set)
for e in entries:owners[e['image']].add(e['group']);pictures.setdefault(e['image'],Image.open(C/e['image']).convert('RGBA'))
shared={image for image,gs in owners.items() if len(gs)>1};assert len(shared)==2
sharedGroup=dict(id='shared',label='公共共享片：黑色填充／透明占位',category='共享',kind='manual',priorStatus='候选',entries=[]);groups.append(sharedGroup)
placements={};records=[];PAD=2;STEP=14
def sliceKey(e):return re.sub(r'[^a-zA-Z0-9_.-]+','_',e['entryId'])
for g in groups:
 images=[]
 for key in g['entries']:
  e=byKey[key]
  if e['image'] not in shared and e['image'] not in images:images.append(e['image'])
 if g['id']=='shared':images=sorted(shared)
 locations={};w=h=0
 if g['kind']=='rule':
  occupied=set();extra=[]
  for key in g['entries']:
   e=byKey[key];image=e['image']
   if image in shared or image in locations:continue
   i=e.get('mainIndex')
   if i is None:extra.append(image);continue
   if i<16:col,row=i%4,i//4
   elif i==16:col,row=5,1
   elif i<=20:col,row=7+(i-17)%2,(i-17)//2
   else:col,row=6+(i-21)%4,3+(i-21)//4
   x=PAD+col*STEP;y=PAD+row*STEP;locations[image]=(x,y);occupied.add((col,row))
  for j,image in enumerate(extra):locations[image]=(PAD+(j%10)*STEP,PAD+(6+j//10)*STEP)
  w=10*STEP;h=max((y+pictures[image].height+PAD for image,(x,y) in locations.items()),default=60)
 else:
  total=sum((pictures[image].width+2*PAD)*(pictures[image].height+2*PAD) for image in images);maxW=max((pictures[image].width+2*PAD for image in images),default=1);target=max(64,min(256,2**math.ceil(math.log2(max(maxW,math.sqrt(max(total,1))*1.3)))));target=max(target,maxW);x=y=PAD;shelfH=0
  for image in sorted(images,key=lambda v:(-pictures[v].height,-pictures[v].width,v)):
   q=pictures[image]
   if x+q.width+PAD>target:x=PAD;y+=shelfH+2*PAD;shelfH=0
   locations[image]=(x,y);x+=q.width+2*PAD;shelfH=max(shelfH,q.height)
  w=target;h=y+shelfH+PAD
 atlas=Image.new('RGBA',(w,h))
 for image,(x,y) in locations.items():atlas.paste(pictures[image],(x,y));placements[image]=dict(atlas=g['id'],rectTopLeft=[x,y,*pictures[image].size],rectBottomLeft=[x,h-y-pictures[image].height,*pictures[image].size])
 file='atlases/'+g['id']+'.png';atlas.save(O/file);record=dict(id=g['id'],label=g['label'],category=g['category'],kind=g['kind'],file=file,pixelSize=[w,h],padding=PAD,storedUniqueImages=len(images),entryCount=len(g['entries']),priorStatus=g['priorStatus'],externalSharedImages=sum(byKey[k]['image'] in shared for k in g['entries']));records.append(record)
assert len(groups)==35 and len(placements)==932
# A shared atlas rectangle may expose multiple pivots if placement semantics differ;
# this never stores duplicate pixels or silently changes the source anchor.
sprites={};mapRows=[]
for e in entries:
 placement=placements[e['image']];pivot=e['pivotNormalized'];canonical=next(v['entryId'] for v in entries if v['image']==e['image']);spriteId=placement['atlas']+'.'+re.sub(r'[^a-zA-Z0-9_.-]+','_',canonical)+'.p'+str(round(pivot[0]*10000))+'_'+str(round(pivot[1]*10000))
 if spriteId not in sprites:sprites[spriteId]=dict(id=spriteId,name=spriteId,**placement,ppu=e['ppu'],pivotNormalized=pivot,pixelHash=hashlib.sha256(pictures[e['image']].tobytes()).hexdigest())
 e['targetSprite']=spriteId;mapRows.append(dict(**e,atlas=placement['atlas'],rectBottomLeft=placement['rectBottomLeft']))
verification=[]
for image,pl in placements.items():
 atlas=Image.open(O/'atlases'/(pl['atlas']+'.png')).convert('RGBA');x,y,w,h=pl['rectTopLeft'];q=atlas.crop((x,y,x+w,y+h));assert q.tobytes()==pictures[image].tobytes();verification.append(dict(image=image,atlas=pl['atlas'],rgbaDifferentPixels=0))
for g in cat['rules']:
 keys={e['entryId']:e for e in entries if e['group']==g['id']};source=read(R/g['sourceCatalog'])
 for shape in source['shapes']:assert shape['main'] in keys and all(id in keys for id in shape['variants'])
ruleMapping=[]
for g in cat['rules']:
 source=read(R/g['sourceCatalog']);lookup={e['entryId']:e['targetSprite'] for e in entries if e['group']==g['id']};ruleMapping.append(dict(id=g['id'],shapes=[dict(id=s['id'],mask=s['mask'],mainSprite=lookup[s['main']],variantSprites=list(dict.fromkeys(lookup[id] for id in s['variants']))) for s in source['shapes']],manualSpecials=[lookup[e['id']] for e in source['entries'] if e.get('manualOnly')]))
manifest=dict(schema='windward-canonical-atlas-candidate/v1',status='preview-only-not-imported',atlases=records,sprites=list(sprites.values()),entries=mapRows,ruleMappings=ruleMapping,uniquePixelImages=932,physicalAtlases=35,ruleAtlases=15,manualAtlases=19,sharedAtlases=1,unclassifiedEntries=0,unclassifiedPolicy='Future unclassified manual pieces go to miscellaneous; none currently unresolved.',sourceArtUnchanged=True,projectAssetsChanged=False,unityImportSettingsProposal=dict(spriteMode='Multiple',textureType='Sprite',ppu=10,filter='Point',compression='Uncompressed',mipmaps=False,wrap='Clamp',npotScale='None',mesh='FullRect',alphaIsTransparency=True),futureSpriteIdentity='Assign stable Unity sprite IDs from logical targetSprite keys at first import; preserve on later updates. No GUID/fileID fabricated now.');write(O/'atlas-manifest.json',manifest)
write(O/'verification.json',dict(uniquePixelImages=932,verifiedExactCrops=len(verification),differentPixels=0,missingEntryMappings=0,logicalEntries=len(entries),ruleLibraries=15,mainShapeSlots=435,duplicatePixelStorage=0,verification=verification,unityImportPerformed=False))
rewrite=[]
for g in cat['rules']:
 c=read(R/g['sourceCatalog']);lookup={e['entryId']:e for e in mapRows if e['group']==g['id']}
 for old in c['entries']:rewrite.append(dict(rule=g['id'],entryId=old['id'],oldUnitySpritePath=old.get('unitySprite'),oldCandidateFile=old.get('file'),newAtlas='Assets/GameResource/Windward/ArtAtlases/'+lookup[old['id']]['atlas']+'.png',targetSpriteKey=lookup[old['id']]['targetSprite'],rectBottomLeft=lookup[old['id']]['rectBottomLeft'],action='future-sprite-reference-rebind-after-approved-import',preserveExistingTileGuid=True,preserveExistingRuleAssetGuid=True))
write(O/'unity-replacement-plan.json',dict(status='proposed-only-user-requested-preview-before-Unity',newAtlasRootProposal='Assets/GameResource/Windward/ArtAtlases',replacements=rewrite,requiredCodeChanges=['Resolve Sprite subassets by stable sprite key/name instead of LoadAssetAtPath<Sprite>(singlePNG).','Update both rules and fixed manual Tiles to reference named atlas Sprite subassets; retain their GUIDs.','Web uses atlas+rect mapping and native-sized pixel crops rather than old per-sprite source PNGs.','Layer validation must compare SortingLayer rank plus Order, not require background and body to share a SortingLayer.'],deleteOldArtNow=False,repaintRooms=False,replaceFrozenRoomsJson=False))
F=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',23);f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',15);tiny=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',11)
def stamp(b,q,xy,k):
 q=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);bg=Image.new('RGB',q.size,'#34414b');d=ImageDraw.Draw(bg)
 for y in range(0,q.height,8):
  for x in range(0,q.width,8):
   if (x//8+y//8)%2:d.rectangle((x,y,x+7,y+7),fill='#43515b')
 bg.paste(q,(0,0),q);b.paste(bg,xy)
style='<meta charset="utf-8"><style>body{background:#192229;color:white;font:17px Microsoft Yahei;max-width:1400px;margin:24px auto;line-height:1.8}a{color:#addbc0}img{max-width:100%;image-rendering:pixelated}td,th{padding:8px;border:1px solid #637883}table{border-collapse:collapse}</style>'
overview=Image.new('RGB',(1400,60+((len(records)+3)//4)*285),'#192229');d=ImageDraw.Draw(overview);d.text((18,10),'按规则／系列重组的35张图集候选（未写入Unity）',font=F,fill='white')
for j,a in enumerate(records):
 q=Image.open(O/a['file']).convert('RGBA');k=max(1,min(3,310//q.width,210//q.height));X=12+j%4*350;Y=60+j//4*285;d.text((X,Y),a['label'][:20],font=f,fill='white');stamp(overview,q,(X,Y+30),k);d.text((X,Y+245),str(a['storedUniqueImages'])+'原像素切片 · '+str(a['pixelSize'])+'px',font=tiny,fill='#c5d5dd')
 b=Image.new('RGB',(max(1100,q.width*6+40),q.height*6+160),'#192229');dr=ImageDraw.Draw(b);dr.text((18,12),a['label']+' · 来源图集候选',font=F,fill='white');dr.text((18,50),str(a['pixelSize'])+'px · 原尺寸／PPU10 · 2px透明间隔 · 未导入Unity',font=f,fill='#c6d8de');stamp(b,q,(18,95),6)
 if a['externalSharedImages']:dr.text((18,q.height*6+112),'公共黑色填充／透明片通过shared.png引用，不在本图重复存放。',font=f,fill='#e5c47d')
 preview='previews/'+a['id']+'.png';b.save(O/preview);a['preview']=preview
 entriesHere=[e for e in mapRows if e['group']==a['id']];page=style+'<h1>'+a['label']+'</h1><p>图集候选，尚未导入Unity。点击原图可按原尺寸查看；图板中共有片从shared引用。</p><p><a href="../index.html">返回</a> · <a href="../'+a['file']+'">透明原PNG</a></p><img src="../'+preview+'"><table><tr><th>图形／物件</th><th>目标图集</th><th>切片坐标（左下原点）</th><th>Pivot</th></tr>'
 for e in entriesHere:page+='<tr><td>'+e['label']+'</td><td>'+e['atlas']+'</td><td>'+str(e['rectBottomLeft'])+'</td><td>'+str(e['pivotNormalized'])+'</td></tr>'
 (O/'pages'/(a['id']+'.html')).write_text(page+'</table>','utf-8')
overview.save(O/'previews/all-atlases.png');write(O/'atlas-manifest.json',manifest)
page=style+'<h1>新版素材按规则整理成来源图集 · 候选预览</h1><p>15张规则图集＋19张手动系列图集＋1张公共共享片，共35张PNG。932份不同RGBA图形只存一次，958条逻辑引用均有切片映射；原尺寸、透明边、PPU与Pivot单独保留。规则图集包含29主形、变体和特殊图；杂物集中收纳边饰、悬垂、围栏和彩旗。当前没有未分类项。</p><p>公共图集只有黑色填充和透明占位两片，避免跨材质重复存像素；除这两片外，每套规则使用自己的图集。全部图集仍是候选，未写入Unity、未改关卡、未删除旧素材。</p><p><a href="atlas-manifest.json">完整切片与引用映射</a> · <a href="unity-replacement-plan.json">Unity引用替换计划</a> · <a href="verification.json">逐像素回读核对</a> · <a href="canonical-atlas-preview.zip">图集与映射包</a></p><img src="previews/all-atlases.png"><table><tr><th>图集</th><th>分类</th><th>尺寸</th><th>实际图形</th><th>原状态</th></tr>'
for a in records:page+='<tr><td><a href="pages/'+a['id']+'.html">'+a['label']+'</a></td><td>'+a['category']+'</td><td>'+str(a['pixelSize'])+'</td><td>'+str(a['storedUniqueImages'])+'</td><td>'+a['priorStatus']+'</td></tr>'
(O/'index.html').write_text(page+'</table>','utf-8')
before=read(R/'.utmp/foliage-layered-20261104/protected-before.json');changed=[p for p,h in before.items() if not (R/p).is_file() or hashlib.sha256((R/p).read_bytes()).hexdigest()!=h];assert not changed;write(O/'protection.json',dict(checked=len(before),changed=changed,projectAssetsChanged=False,roomsModified=0))
shutil.copy2(R/'.utmp/foliage-layered-20261104/pack-canonical-atlases.py',O/'build-atlases.py')
print(json.dumps(dict(atlases=35,ruleAtlases=15,manualAtlases=19,shared=1,uniqueImages=len(placements),logicalEntries=len(entries),spriteDefinitions=len(sprites),allPixelCropsExact=True,protectedFiles=len(before)),ensure_ascii=True))
