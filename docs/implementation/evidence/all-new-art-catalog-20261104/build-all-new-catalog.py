from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,yaml,hashlib,shutil,zipfile,collections
R=Path(r'C:/Users/wuyu/My/Windward');O=R/'docs/implementation/evidence/all-new-art-catalog-20261104';O.mkdir(exist_ok=True)
for name in ['art','previews','rules','manual']:(O/name).mkdir(exist_ok=True)
V=R/'docs/implementation/evidence/remaining-material-production-v1-20261104';B=R/'docs/implementation/evidence/backgrounds-signs-wood-v1-20261104';P=R/'docs/implementation/terrain-art-progress-20261104.md'
def read(p):return json.loads(p.read_text('utf-8-sig'))
def write(p,v):p.write_text(json.dumps(v,ensure_ascii=False,indent=2),'utf-8')
F=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',22);f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',14);tiny=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',11)
unique={}
def keep(q):
 h=hashlib.sha256(str(q.size).encode()+q.tobytes()).hexdigest();path='art/'+h+'.png'
 if h not in unique:q.save(O/path);unique[h]=dict(file=path,size=list(q.size))
 return path
def stamp(b,q,xy,k):
 q=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);bg=Image.new('RGB',q.size,'#34414b');d=ImageDraw.Draw(bg)
 for y in range(0,q.height,8):
  for x in range(0,q.width,8):
   if (x//8+y//8)%2:d.rectangle((x,y,x+7,y+7),fill='#43515b')
 bg.paste(q,(0,0),q);b.paste(bg,xy)
specs=[]
for root,id,label in [('Forest29_20261104','forest1-29','森林Ⅰ'),('ForestRock29_20261104','forest-rock-29','灰绿森林岩石'),('EarthStone29_20261104','earth-stone-29','棕色实心土石'),('DarkEarth29_20261104','dark-earth-29','黑底深棕土壁'),('GreyEarth29_20261104','grey-earth-29','灰褐土石'),('CoolForestRock29_20261104','cool-forest-rock-29','冷灰森林岩石'),('PurpleSummit29_20261104','purple-summit-29','紫灰山顶岩石')]:specs.append((R/'Assets/Game/Development/Windward'/root/'catalog.json',label,'主体','已接入网页／Unity'))
specs.append((V/'rules/walls21-soil-29/catalog.json','暗褐泥土（walls21）','主体','候选，尚未接入'))
specs.append((R/'Assets/Game/Development/Windward/Foliage29_20261104/catalog.json','森林枝叶背景','背景','已接入网页／Unity'))
for id,label in [('dark-forest-background-29','深色森林背景'),('purple-wall-background-29','紫色墙面背景'),('pink-wall-background-29','粉色墙面背景'),('warm-weathered-background-29','暖色风化背景')]:specs.append((B/id/'catalog.json',label,'背景','候选，尚未接入'))
for id,label in [('bright-moss-overlay-29','明亮苔草覆盖'),('forest-grass-overlay-29','森林草边覆盖')]:specs.append((V/'rules'/id/'catalog.json',label,'主体覆盖装饰','候选，尚未接入'))
ad=read(V/'candidate-assets.json');known={a['id'] for a in ad['assets']}
for e in read(V/'new-source-decisions.json')['decisions']:
 if e.get('asset') and e['asset'] not in known:
  path='assets/'+e['asset']+'.png';q=Image.open(V/path).convert('RGBA');ad['assets'].append(dict(id=e['asset'],file=path,nativePixels=list(q.size),ppu=10,rgbaSha256=hashlib.sha256(str(q.size).encode()+q.tobytes()).hexdigest(),origin=dict(sourceNumber=e['sourceNumber'],sourceSprite=e['sourceSprite'])));known.add(e['asset'])
ad['uniqueAssetCount']=len(ad['assets']);write(V/'candidate-assets.json',ad)
assetMap={a['id']:a for a in ad['assets']};rules=[];cards=[]
style='<meta charset="utf-8"><style>body{background:#192229;color:#ecf3f5;font:17px Microsoft Yahei;max-width:1600px;margin:24px auto;line-height:1.8;padding:0 15px}a{color:#aadbbd}img{max-width:100%;image-rendering:pixelated}table{border-collapse:collapse}td,th{padding:8px;border:1px solid #657781;text-align:left}section{margin:35px 0}</style>'
for cp,label,category,status in specs:
 c=read(cp);id=c['id'];pics={};entries=[]
 for e in c['entries']:
  if 'unitySprite' in e:path=R/e['unitySprite']
  elif 'file' in e:path=cp.parent/e['file']
  else:path=V/assetMap[e['asset']]['file']
  q=Image.open(path).convert('RGBA');pics[e['id']]=q;entries.append(dict(id=e['id'],label=e.get('label',e['id']),shapeId=e.get('shapeId'),manualOnly=e.get('manualOnly',False),image=keep(q)))
 shapes=c['shapes'];assert len(shapes)==29;byMask={s['mask']:s for s in shapes};byShape={s['id']:s for s in shapes}
 def render(cells,k):
  minx=min(cell['x'] for cell in cells);miny=min(cell['y'] for cell in cells);q=Image.new('RGBA',((max(cell['x'] for cell in cells)-minx+1)*10,(max(cell['y'] for cell in cells)-miny+1)*10))
  for cell in cells:q.paste(pics[byShape[cell['shapeId']]['main']],((cell['x']-minx)*10,(cell['y']-miny)*10))
  return q
 # Standard full-size board: base16, real cross, inner/compound contexts.
 board=Image.new('RGB',(1120,850),'#192229');d=ImageDraw.Draw(board);d.text((18,12),label+' · 29形',font=F,fill='white');d.text((18,49),category+' · '+status,font=f,fill='#c8d8dd')
 for i,s in enumerate(shapes[:16]):stamp(board,pics[s['main']],(18+i%4*80+(18 if i%4==3 else 0),115+i//4*80+(18 if i//4==3 else 0)),8)
 d.text((18,85),'16格基础图板',font=f,fill='white');d.text((18,490),'十字中心实际接四条支路',font=f,fill='white')
 crossCells=[dict(x=1,y=1,shapeId='cross'),dict(x=1,y=0,shapeId='vertical-top'),dict(x=1,y=2,shapeId='vertical-bottom'),dict(x=0,y=1,shapeId='horizontal-left'),dict(x=2,y=1,shapeId='horizontal-right')];stamp(board,render(crossCells,1),(18,525),8)
 for j,ctx in enumerate(c['contexts']):
  X=450 if j==0 else 450+(j-1)%2*220;Y=115 if j==0 else 440+(j-1)//2*180;stamp(board,render(ctx['cells'],1),(X,Y),5)
  for cell in ctx['cells']:
   if cell.get('index') is not None:d.rectangle((X+cell['x']*50,Y+cell['y']*50,X+cell['x']*50+49,Y+cell['y']*50+49),outline='#e9bd63',width=2)
 d.text((450,85),'4内角使用位置',font=f,fill='white');d.text((450,410),'8复合角使用位置',font=f,fill='white');path='previews/'+id+'.29.png';board.save(O/path)
 # Compact card for all-family contact sheets; each native pixel stays integer-scaled.
 card=Image.new('RGB',(400,420),'#192229');d=ImageDraw.Draw(card);d.text((10,8),label,font=F,fill='white');d.text((10,38),status,font=f,fill='#aed4bc')
 for i,s in enumerate(shapes[:16]):stamp(card,pics[s['main']],(10+i%4*40+(4 if i%4==3 else 0),75+i//4*40+(4 if i//4==3 else 0)),4)
 stamp(card,render(crossCells,1),(10,270),4);d.text((10,245),'17基础',font=f,fill='white');d.text((205,60),'4内角＋8复合角',font=f,fill='white')
 for j,s in enumerate(shapes[17:]):stamp(card,pics[s['main']],(205+j%4*42,85+j//4*42),4)
 d.text((205,245),'共'+str(len(entries))+'款',font=f,fill='white');special=sum(e['manualOnly'] for e in entries);variant=sum(len(s['variants'])-1 for s in shapes);d.text((205,272),'变体 '+str(variant),font=f,fill='#c6d7dc');d.text((205,299),'特殊 '+str(special),font=f,fill='#c6d7dc');cards.append((category,card))
 # Every current entry is shown, including variants and extra manual-only art.
 pages=[]
 for start in range(0,len(entries),64):
  es=entries[start:start+64];b=Image.new('RGB',(1120,70+((len(es)+7)//8)*120),'#192229');dr=ImageDraw.Draw(b);dr.text((18,10),label+' · 全部图形／变体／特殊图',font=F,fill='white')
  for j,e in enumerate(es):
   X=18+j%8*138;Y=60+j//8*120;stamp(b,pics[e['id']],(X,Y),7);dr.text((X,Y+73),e['id'].split('.')[-1][:17],font=tiny,fill='white');dr.text((X,Y+91),'仅手动' if e['manualOnly'] else '图形／变体',font=tiny,fill='#c6d6dc')
  file='previews/'+id+'.all-'+str(start//64+1)+'.png';b.save(O/file);pages.append(file)
 record=dict(id=id,name=label,category=category,status=status,mainShapes=29,variants=variant,manualSpecials=special,selectableEntries=len(entries),sourceCatalog=str(cp.relative_to(R)),preview=path,allEntryPreviews=pages,entries=entries);rules.append(record)
 page=style+'<h1>'+label+'</h1><p>'+category+'；'+status+'。29主形＋'+str(variant)+'变体＋'+str(special)+'手动特殊图。此处为素材审阅，不代表关卡实机验收。</p><p><a href="../index.html">返回总目录</a></p><img src="../'+path+'">'+''.join('<img src="../'+p+'">' for p in pages);(O/'rules'/(id+'.html')).write_text(page,'utf-8')
for category,name in [('主体','all-body'),('背景','all-background'),('主体覆盖装饰','all-body-overlays')]:
 cs=[c for cat,c in cards if cat==category];cols=min(4,len(cs));b=Image.new('RGB',(cols*400,((len(cs)+cols-1)//cols)*420),'#192229')
 for i,card in enumerate(cs):b.paste(card,(i%cols*400,i//cols*420))
 b.save(O/'previews'/(name+'.png'))
# Manual libraries: integrated forest2 decorations/top6, prior candidates and the
# revised current object families. Duplicate background images are not listed again.
manual=[]
decor=read(R/'Assets/Game/Development/Windward/ForestDecorations_20261104/catalog.json');source=R/decor['source'];im=Image.open(source).convert('RGBA');sm=yaml.safe_load(Path(str(source)+'.meta').read_text('utf-8-sig'));spByID={str(s['internalID']):s for s in sm['TextureImporter']['spriteSheet']['sprites']}
for group in decor['sets']:
 es=[]
 for e in group['entries']:
  sp=spByID[str(e['sourceFileID'])];rr=sp['rect'];x,y,w,h=[int(rr[k]) for k in ['x','y','width','height']];q=im.crop((x,im.height-y-h,x+w,im.height-y));es.append(dict(id=e['id'],image=keep(q),nativePixels=list(q.size)))
 manual.append(dict(id=group['id'],name=group['label'],status='已接入网页／Unity',entries=es))
top=read(R/'Assets/Game/Development/Windward/TopFragments_20261104/catalog.json');manual.append(dict(id='top6',name='顶层碎屑',status='已接入网页／Unity',entries=[dict(id=e['id'],image=keep(Image.open(R/'docs/implementation/evidence/foliage-layered-v1-20261104/top6'/(e['id']+'.png')).convert('RGBA'))) for e in top['entries']]))
sign=read(B/'sign-family/manifest.json');manual.append(dict(id='sign-family',name='整体告示牌与支杆',status='候选，尚未接入',entries=[dict(id=e['id'],image=keep(Image.open(B/'sign-family'/e['file']).convert('RGBA')),nativePixels=e['nativePixels']) for e in sign['signs']+sign['posts']]))
split=read(B/'froest7-split/manifest.json')
for role,name in [('foreground-fragment','14号前置碎屑'),('wood-manual','14号独立木块')]:manual.append(dict(id='froest7.'+role,name=name,status='候选，尚未接入',entries=[dict(id=e['sourceSprite'],image=keep(Image.open(B/'froest7-split'/e['file']).convert('RGBA'))) for e in split['entries'] if e['role']==role]))
objects=read(V/'manual-objects.json');labels={'background-foliage':'背景枝叶与叶尖补片','background-particles':'背景光点','background-roots':'背景根须','background-tree-and-stump':'背景树木与木桩','background-wood':'背景枯木','body-other':'主体·其他木纹块','foreground-vines':'前景藤蔓三段','foreground-foliage':'枯木下方两片前景','other-edge':'暖色边饰（含三段边饰）','other-fence':'围栏','other-flags':'彩旗与绳线','other-hanging':'悬垂与边饰补片','stones':'石头系列','weeds':'杂草系列'}
for family in objects['families']:
 es=[]
 for o in objects['objects']:
  if o['family']==family['family']:es.append(dict(id=o['id'],image=keep(Image.open(V/assetMap[o['asset']]['file']).convert('RGBA')),nativePixels=o['nativePixels'],renderRole=o['renderRole']))
 manual.append(dict(id=family['family'],name=labels[family['family']],status='候选，尚未接入',entries=es))
dec=read(V/'new-source-decisions.json');specials=[]
for e in dec['decisions']:
 if e['sourceNumber'] in [12,27]:specials.append(dict(id=e['sourceSprite'],image=keep(Image.open(V/assetMap[e['asset']]['file']).convert('RGBA'))))
manual.append(dict(id='forest-body-specials',name='森林主体补充特殊片（12／27）',status='候选，尚未接入',entries=specials))
for group in manual:
 pages=[]
 for start in range(0,len(group['entries']),32):
  es=group['entries'][start:start+32];b=Image.new('RGB',(1120,65+((len(es)+3)//4)*185),'#192229');d=ImageDraw.Draw(b);d.text((18,10),group['name']+' · '+group['status'],font=F,fill='white')
  for j,e in enumerate(es):
   q=Image.open(O/e['image']);k=max(1,min(7,240//q.width,120//q.height));X=18+j%4*280;Y=60+j//4*185;stamp(b,q,(X,Y),k);d.text((X,Y+128),e['id'][:33],font=tiny,fill='white');d.text((X,Y+147),str(list(q.size))+'px',font=tiny,fill='#c5d6db')
  file='previews/manual.'+group['id']+'.'+str(start//32+1)+'.png';b.save(O/file);pages.append(file)
 group['previews']=pages;page=style+'<h1>'+group['name']+'</h1><p>'+group['status']+'；'+str(len(group['entries']))+'项（包含补片／原位置组合记录，不等于独立大物件数）。</p><p><a href="../index.html">返回总目录</a></p>'+''.join('<img src="../'+p+'">' for p in pages);(O/'manual'/(group['id']+'.html')).write_text(page,'utf-8')
assert len(rules)==15 and sum(r['mainShapes'] for r in rules)==435
summary=dict(ruleLibraries=15,logicalRuleFamilies=14,bodyLibraries=8,backgroundPaletteLibraries=5,bodyOverlayLibraries=2,mainShapeSlots=435,ruleSelectableEntries=sum(r['selectableEntries'] for r in rules),manualGroups=len(manual),manualRecordsIncludingSupplements=sum(len(g['entries']) for g in manual),integratedRuleLibraries=sum(r['status'].startswith('已接入') for r in rules),candidateRuleLibraries=sum(not r['status'].startswith('已接入') for r in rules),uniquePngs=len(unique),rules=rules,manualGroupsDetail=manual,retired=['mushroom decoration source17'],preserved=['native platforms','hazards','tools','existing sticker atlas'],roomsModified=0,codeModified=False)
write(O/'catalog.json',summary)
page=style+'<h1>Windward现有全部新版素材总目录</h1><p>15套29形配色图库＝8主体＋5背景＋2主体覆盖；紫／粉墙面为同类的两套配色，因此对应14个逻辑规则系列。435是主形槽位数，不是435张独立PNG。所有主形、变体、额外特殊图和手动物件／补片都列在下方。</p><p>已接入8套规则图库，另7套为候选。候选制作完成不代表美术采纳或关卡迁移完成。原平台／危险／工具与贴纸按原用途保留；蘑菇装饰未来停用，不列新版选择库。</p><p><a href="catalog.json">完整机器可读目录</a> · <a href="../remaining-material-production-v1-20261104/segmentation-v2/corrected-segments.png">本轮分段修正</a> · <a href="all-new-art-catalog.zip">全部新版像素预览包</a></p>'
for category,file in [('主体','all-body'),('背景','all-background'),('主体覆盖装饰','all-body-overlays')]:
 page+='<section><h2>'+category+'</h2><img src="previews/'+file+'.png"><table><tr><th>图库</th><th>状态</th><th>主形</th><th>变体</th><th>手动特殊图</th><th>合计</th></tr>'
 for rule in rules:
  if rule['category']==category:page+='<tr><td><a href="rules/'+rule['id']+'.html">'+rule['name']+'</a></td><td>'+rule['status']+'</td><td>29</td><td>'+str(rule['variants'])+'</td><td>'+str(rule['manualSpecials'])+'</td><td>'+str(rule['selectableEntries'])+'</td></tr>'
 page+='</table></section>'
page+='<section><h2>全部手动图库</h2><table><tr><th>系列</th><th>状态</th><th>物件／补片记录</th></tr>'
for group in manual:page+='<tr><td><a href="manual/'+group['id']+'.html">'+group['name']+'</a></td><td>'+group['status']+'</td><td>'+str(len(group['entries']))+'</td></tr>'
page+='</table></section>';(O/'index.html').write_text(page,'utf-8')
# Protection check: this catalog reads project assets but modifies none of them.
before=read(R/'.utmp/foliage-layered-20261104/protected-before.json');changed=[p for p,h in before.items() if not (R/p).is_file() or hashlib.sha256((R/p).read_bytes()).hexdigest()!=h];assert not changed;write(O/'protection.json',dict(checked=len(before),changed=changed,roomsModified=0,codeModified=False))
shutil.copy2(P,O/'progress-before.md');s=P.read_text('utf-8');intro='''## 最新修正与汇总：手动分段v2，全部新版图库列图（2026-11-04）

用户指出上一张手动物件示例的切分问题，已修正候选：前景藤蔓为10×20／10×20／10×8三个原像素段；下方枯木仅树木整体为背景，原21／22两片从合并物件拆出为独立前景；原27×4暖色边饰拆为9×4三段。旧合并物件退出当前候选选择表，拆分按原坐标重建均RGBA差异0。原PNG／meta、代码和关卡均未改；此节覆盖下方历史里“21／22随枯木作为背景”的分类。

[修正版分段预览](evidence/remaining-material-production-v1-20261104/segmentation-v2/corrected-segments.png)、[分段与重建记录](evidence/remaining-material-production-v1-20261104/segmentation-v2/changes.json)。源切片处理结论与对象引用已同步更新，当前手动物件／补片记录150项，仍不是150个完整大物件；未替用户在关卡中放置。

新增[全部新版素材总目录](evidence/all-new-art-catalog-20261104/index.html)，逐套展示29形主板、实际十字支路、内角／复合角位置、所有变体和特殊图；手动图库也全部列图。统计按实际catalog读取：**15套29形配色图库＝8主体＋5背景＋2主体覆盖，共435个主形槽位**。紫／粉墙面为同一类的两种配色，因此共14个逻辑规则系列。435不是独立PNG数，像素相同的素材在总目录中共用一个PNG。

- 主体8套：森林Ⅰ、灰绿森林岩石、棕色实心土石、黑底深棕土壁、灰褐土石、冷灰森林岩石、紫灰山顶岩石、walls21暗褐泥土。
- 背景5套配色：枝叶背景、深色森林背景、紫色墙面、粉色墙面、暖色风化。
- 主体覆盖2套：明亮苔草、森林草边，主体＜覆盖装饰＜玩家。
- 前7主体及枝叶背景共8套规则已接入网页／Unity；新增泥土、4套背景配色、2套主体覆盖共7套规则尚为候选。手动森林三装饰与top6已接入；告示牌、14号和本轮剩余物件／补片待接入。

总目录的手动部分包含森林三装饰、top6、5告示牌＋3支杆、14号前置碎屑／独立木块、藤蔓三段、两片前景叶片、枯木、背景根须／枝叶／光点、树木木桩、石头、杂草、边饰／悬垂／围栏／彩旗、主体其他3片、森林12／27特殊片。26及其他重复片复用不重复列图；蘑菇不列新版选择库；平台危险工具与贴纸原用途保留。

逐套数量、接入状态与全PNG见[完整catalog](evidence/all-new-art-catalog-20261104/catalog.json)、[全部新版预览包](evidence/all-new-art-catalog-20261104/all-new-art-catalog.zip)。上轮34张瓦片原图／1487切片与旧Tile／Sprite的处理结论仍全覆盖；本轮只改变物件分段及前后层分类。2556项保护文件变化0，未改关卡、已发布图库或Unity资产；美术人工审阅及候选接入仍待后续。

''';P.write_text(s.split('\n',1)[0]+'\n\n'+intro+s.split('\n',1)[1].lstrip(),'utf-8');shutil.copy2(P,O/'progress-current.md')
with zipfile.ZipFile(O/'all-new-art-catalog.zip','w',zipfile.ZIP_DEFLATED) as z:
 for p in O.rglob('*'):
  if p.is_file() and p.suffix!='.zip':z.write(p,p.relative_to(O))
valid={a['file'] for a in read(V/'candidate-assets.json')['assets']}
with zipfile.ZipFile(V/'remaining-materials-v1.zip','w',zipfile.ZIP_DEFLATED) as z:
 for p in V.rglob('*'):
  rel=p.relative_to(V).as_posix()
  if p.is_file() and p.suffix!='.zip' and (not rel.startswith('assets/') or rel in valid):z.write(p,p.relative_to(V))
print(json.dumps({k:v for k,v in summary.items() if k not in ['rules','manualGroupsDetail']},ensure_ascii=True));print([(r['name'],r['selectableEntries']) for r in rules])
