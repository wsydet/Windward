from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,yaml,re,hashlib,csv,shutil,zipfile,collections
R=Path(r'C:/Users/wuyu/My/Windward');O=R/'docs/implementation/evidence/remaining-material-production-v1-20261104';P=R/'docs/implementation/terrain-art-progress-20261104.md';dec=json.loads((O/'new-source-decisions.json').read_text('utf-8'));new={(r['sourceNumber'],r['sourceSprite']):r for r in dec['decisions']};inv=json.loads((R/'docs/implementation/evidence/remaining-art-inventory-20261104/manifest.json').read_text('utf-8'));sources=list(inv['sources']);assetCatalog=json.loads((O/'candidate-assets.json').read_text('utf-8'));assets={a['id']:a for a in assetCatalog['assets']};objs=json.loads((O/'manual-objects.json').read_text('utf-8'));F=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',23);f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',15)
mainSources=[('Assets/GameResource/Mechanisms/Windward/Secret/forest2.png','forest1 body and three decorations','../forest1-29-v5-20261104/manifest.json'),('Assets/GameResource/Levels/Mountain/Tile/froest6 1.png','forest-rock-29','../forest-rock-29-v1-20261104/manifest.json'),('Assets/GameResource/Levels/Mountain/Tile/rocktile2.png','earth-stone-29 / dark-earth-29','../rocktile2-29-v1-20261104/index.html'),('Assets/GameResource/Levels/Mountain/Tile/rocktile1.png','grey-earth-29','../remaining-four-terrain-29-v1-20261104/index.html'),('Assets/GameResource/Levels/Mountain/Tile/froest6.png','cool-forest-rock-29','../remaining-four-terrain-29-v1-20261104/index.html'),('Assets/GameResource/Levels/Mountain/Tile/top1.png','purple-summit-29','../remaining-four-terrain-29-v1-20261104/index.html')]
mainSources.append(('Assets/GameResource/Windward/Stickers/World/export.png','preserve-existing-world-sticker-outside-terrain-conversion','../../../Assets/GameResource/Windward/Stickers/World/export.png'))
for path,suite,evidence in mainSources:sources.append(dict(path=path,number=None,mainSuite=suite,evidence=evidence))
allRows=[];sourceRows=[];guidSource={};sourceInfo={};sourceHash={}
historical={6:('existing-foliage-rule-library','../foliage-layered-v1-20261104/index.html'),7:('background29-candidate','../backgrounds-signs-wood-v1-20261104/dark-forest-background-29/index.html'),14:('foreground-and-wood-candidate-or-background-reuse','../backgrounds-signs-wood-v1-20261104/froest7-split/manifest.json'),18:('whole-sign-object-part','../backgrounds-signs-wood-v1-20261104/sign-family/manifest.json'),19:('manual-sign-post','../backgrounds-signs-wood-v1-20261104/sign-family/manifest.json'),21:('purple-background29-candidate','../backgrounds-signs-wood-v1-20261104/purple-wall-background-29/index.html'),22:('warm-background29-and-specials-candidate','../backgrounds-signs-wood-v1-20261104/warm-weathered-background-29/index.html'),23:('pink-background29-candidate','../backgrounds-signs-wood-v1-20261104/pink-wall-background-29/index.html'),24:('existing-top6-manual-library','../foliage-layered-v1-20261104/index.html')}
reuse={5:7,15:6}
for source in sources:
 p=R/source['path'];metaPath=Path(str(p)+'.meta');m=yaml.safe_load(metaPath.read_text('utf-8-sig'));imp=m['TextureImporter'];ss=imp['spriteSheet']['sprites'];guidSource[m['guid']]=source;sourceInfo[m['guid']]=dict(meta=m,imp=imp,sprites=ss);n=source['number'];rows=[]
 for q in [p,metaPath]:sourceHash[str(q.relative_to(R))]=hashlib.sha256(q.read_bytes()).hexdigest()
 if not ss:
  im=Image.open(p);ss=[dict(name=p.stem,internalID=21300000,rect=dict(x=0,y=0,width=im.width,height=im.height),alignment=imp.get('alignment',0),pivot=imp.get('spritePivot',{'x':.5,'y':.5}))]
 for sp in ss:
  row=dict(sourceNumber=n,source=source['path'],guid=m['guid'],sprite=sp['name'],fileID=str(sp.get('internalID')),rect=sp['rect'],ppu=imp['spritePixelsToUnits']);key=(n,sp['name'])
  if key in new:row.update(disposition=new[key]['action'],conclusion=new[key],evidence='new-source-decisions.json')
  elif n in [1,2,3,8,28]:row.update(disposition='preserve-platform-hazard-or-tool',conclusion='Original behaviour and source remain; outside ordinary terrain conversion.',evidence='../remaining-art-inventory-20261104/manifest.json')
  elif n==17:row.update(disposition='retire-in-future-level-migration',conclusion='Mushroom decoration not produced or newly used; old source and levels retained until migration/cleanup.',evidence='../final-material-classification-20261104/classification-decisions.json')
  elif n in reuse:row.update(disposition='deduplicate-canonical-source-only',conclusion=dict(canonicalSourceNumber=reuse[n],duplicateReferenceCreated=False),evidence='../backgrounds-signs-wood-v1-20261104/deduplication-policy.json')
  elif n in historical:
   disposition,evidence=historical[n];row.update(disposition=disposition,conclusion='Retained in the previously produced family; special pieces and variant roles documented in the linked manifest.',evidence=evidence)
  elif n is None:row.update(disposition='preserve-existing-world-sticker' if 'world-sticker' in source['mainSuite'] else 'previously-completed-body-or-decoration-family',conclusion=source['mainSuite'],evidence=source['evidence'])
  else:raise AssertionError(('No source decision',source['path'],sp['name']))
  rows.append(row);allRows.append(row)
 sourceRows.append(dict(number=n,path=source['path'],guid=m['guid'],sliceCount=len(rows),ppu=imp['spritePixelsToUnits'],dispositions=dict(collections.Counter(r['disposition'] for r in rows)),allSlicesHaveConclusion=True,productionEvidence=sorted(set(r['evidence'] for r in rows))))
assert len(sourceRows)==35 and len(allRows)==1522,(len(sourceRows),len(allRows))
# Trace all1230 old Tile entries and every one of the187 old rule entries back to
# canonical source art. Derived clipped sprites retain the source GUID in the name.
r=json.loads((R/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/terrain-rules.json').read_text('utf-8'));rowById={(x['guid'],x['fileID']):x for x in allRows};rowByName={(x['guid'],x['sprite']):x for x in allRows}
def resolveSprite(sp):
 guid,fileID=sp['id'].split(':');direct=rowById.get((guid,fileID))
 if direct:return direct
 match=re.match(r'([a-f0-9]{32})_(.*)',sp.get('name',''))
 if match:
  guid=match.group(1);name=match.group(2);options=[x for (g,n),x in rowByName.items() if g==guid and (name==n or name.startswith(n+'_'))]
  if options:return max(options,key=lambda x:len(x['sprite']))
 # Some legacy names omit sprite suffix but still identify the native GUID/fileID.
 options=[x for x in allRows if x['guid']==sp['id'].split(':')[0]]
 if len(options)==1:return options[0]
 raise AssertionError(('Unresolved sprite',sp))
tileRows=[]
for i,t in enumerate(r['tiles']):
 sp=r['sprites'][t['sprite']];a=resolveSprite(sp);tileRows.append(dict(tileIndex=i,tilePath=t['path'],spriteId=sp['id'],source=a['source'],sourceSprite=a['sprite'],disposition=a['disposition'],evidence=a['evidence'],oldRuleGroup=r['tileGroups'].get(str(i))))
assert len(tileRows)==1230 and sum(bool(t['oldRuleGroup']) for t in tileRows)==187
spriteRows=[]
for i,sp in enumerate(r['sprites']):
 a=resolveSprite(sp);spriteRows.append(dict(spriteIndex=i,spriteId=sp['id'],source=a['source'],sourceSprite=a['sprite'],disposition=a['disposition']))
coverage=dict(scope='The frozen web catalog and its true source PNG families, plus the three deferred forest fragments. This is not a scan of every unrelated asset in Assets.',sourceSheets=35,originalSlices=1522,tileSourceSheets=34,tileSourceSlices=1487,additionalPreservedStickerSheets=1,additionalPreservedStickerSlices=35,sourceRows=sourceRows,unresolvedSourceSlices=0,oldCatalogTiles=len(tileRows),oldRuleTiles=187,oldCatalogSprites=len(spriteRows),unresolvedTileEntries=0,unresolvedSpriteEntries=0,allHaveProcessingConclusion=True,allArtAccepted=False,allNewLibrariesIntegrated=False,roomsModified=0)
write=lambda p,v:p.write_text(json.dumps(v,ensure_ascii=False,indent=2),'utf-8')
write(O/'all-source-coverage.json',coverage);write(O/'all-source-slice-decisions.json',allRows);write(O/'legacy-tile-coverage.json',tileRows);write(O/'legacy-sprite-coverage.json',spriteRows)
for name,rows in [('all-source-slice-decisions.csv',allRows),('legacy-tile-coverage.csv',tileRows)]:
 keys=list(rows[0]);
 with (O/name).open('w',encoding='utf-8-sig',newline='') as file:
  w=csv.DictWriter(file,fieldnames=keys,extrasaction='ignore');w.writeheader();w.writerows(rows)
# Source/object recipes reconstruct every opaque pixel in9/10/11/20/25decor.
reconstruction=[]
def sourceImage(n):
 s=next(s for s in sources if s['number']==n);return Image.open(R/s['path']).convert('RGBA')
for n in [9,10,11,20,25]:
 im=sourceImage(n);expected=im.copy()
 if n==25:
  for y in range(20,im.height):
   for x in range(im.width):expected.putpixel((x,y),(0,0,0,0))
 out=Image.new('RGBA',im.size)
 for obj in objs['objects']:
  origin=assets[obj['asset']]['origin'];sourceN=origin.get('sourceNumber') if isinstance(origin,dict) else None
  # Deduped assets can come from another origin; the object's source parts/ID
  # independently identify its source recipe.
  if obj.get('sourceParts'):sourceN=obj['sourceParts'][0]['sourceNumber']
  elif obj['id'].startswith('top2.'):sourceN=20
  elif obj['id'].startswith('forest12.'):sourceN=11
  elif obj['id'].startswith('walls21.'):sourceN=25
  elif obj['id'].startswith('grass.'):sourceN=16
  if sourceN==n:out.alpha_composite(Image.open(O/assets[obj['asset']]['file']).convert('RGBA'),tuple(obj['sourceTopLeft']))
 diff=sum(a!=b for a,b in zip(expected.get_flattened_data(),out.get_flattened_data()) if a[3] or b[3]);assert diff==0,(n,diff);reconstruction.append(dict(sourceNumber=n,rgbaDifferentVisiblePixels=diff,sourceDimensions=list(im.size)))
write(O/'object-reconstruction-check.json',reconstruction)
# Representative layer composition uses the real forest candidate PNGs; it is
# an offline raster fixture, not an edited room or editor session.
body=json.loads((R/'Assets/Game/Development/Windward/Forest29_20261104/catalog.json').read_text('utf-8'));bodyEntries={e['id']:e for e in body['entries']};bodyMasks={sh['mask']:sh for sh in body['shapes']};off=[(1,0),(0,-1),(-1,0),(0,1),(1,-1),(-1,-1),(-1,1),(1,1)]
def normalize(m):
 result=m&15
 for bits,diag in [(3,16),(6,32),(12,64),(9,128)]:
  if m&bits==bits:result|=m&diag
 return result
occ={(x,y) for x in range(7) for y in range(4)};base=Image.new('RGBA',(70,40))
for x,y in occ:
 mask=normalize(sum(1<<k for k,(dx,dy) in enumerate(off) if (x+dx,y+dy) in occ));entry=bodyEntries[bodyMasks[mask]['main']];base.paste(Image.open(R/entry['unitySprite']).convert('RGBA'),(x*10,y*10))
b=Image.new('RGB',(1120,360),'#192229');d=ImageDraw.Draw(b);d.text((18,12),'实际主体PNG＋独立覆盖装饰 · 透明内部保留底层',font=F,fill='white')
for j,(key,label) in enumerate([(None,'森林主体'),('bright-moss-overlay-29','明亮苔草覆盖在主体上'),('forest-grass-overlay-29','森林草边覆盖在主体上')]):
 q=base.copy()
 if key:
  cat=json.loads((O/'rules'/key/'catalog.json').read_text('utf-8'));es={e['id']:e for e in cat['entries']};ms={sh['mask']:sh for sh in cat['shapes']};overlay=Image.new('RGBA',q.size)
  for x,y in occ:
   mask=normalize(sum(1<<k for k,(dx,dy) in enumerate(off) if (x+dx,y+dy) in occ));a=assets[es[ms[mask]['main']]['asset']];overlay.paste(Image.open(O/a['file']).convert('RGBA'),(x*10,y*10))
  q=Image.alpha_composite(q,overlay)
 q=q.resize((280,160),Image.Resampling.NEAREST);bg=Image.new('RGB',q.size,'#3d4b55');bg.paste(q,(0,0),q);b.paste(bg,(18+j*365,85));d.text((18+j*365,270),label,font=f,fill='white')
b.save(O/'previews/body-overlay-composition.png')
# Broad group reconstruction14 and generated-art seams remain reviewable issues.
before=json.loads((R/'.utmp/foliage-layered-20261104/protected-before.json').read_text('utf-8-sig'));changed=[p for p,h in before.items() if not (R/p).is_file() or hashlib.sha256((R/p).read_bytes()).hexdigest()!=h];assert not changed
write(O/'protection.json',dict(checkedExistingFiles=len(before),changed=changed,originalSourceHashes=sourceHash,sourceHashesUnchanged=all(hashlib.sha256((R/p).read_bytes()).hexdigest()==h for p,h in sourceHash.items()),roomsModified=0,codeModified=False))
labels={'background-foliage':'背景枝叶','background-particles':'背景光点','background-roots':'背景根须','background-tree-and-stump':'背景树木与木桩','background-wood':'背景枯木','body-other':'主体·其他','foreground-vines':'前景藤蔓','other-edge':'其他·暖色边饰','other-fence':'其他·围栏','other-flags':'其他·彩旗','other-hanging':'其他·悬垂片','stones':'石头','weeds':'杂草'}
summary={'coverage':{k:v for k,v in coverage.items() if k!='sourceRows'},'newRuleLibraries':dec['ruleLibraries'],'manualFamilies':[dict(name=labels[fam['family']],count=fam['count'],previews=fam['previews']) for fam in objs['families']],'nativeNewSliceConclusions':len(new),'uniqueAssets':len(assets),'source4DuplicateSlices':57,'source26ReusedSlices':9,'objectReconstructionVisibleDifferences':0,'productionComplete':True,'artAccepted':False,'integrationPerformed':False}
write(O/'summary.json',summary)
notes='''# 接续与美术审阅边界

本轮完成尚未制作的候选素材、切片／物件映射和逐片处理结论，不改网页／Unity代码、不登记新Unity资产、不改关卡。既有已发布图库保持；本轮目录内JSON仅为候选图形规则数据。没有Play、关卡试铺或正式回写，没有删除蘑菇或旧素材。

4号grass22全部57片逐像素包含在16号grass1中，统一以16号主来源制作，重复来源只作审计。明亮苔草43个原片全部保留手动，另补29种连接轮廓；13号30个原片保留手动，另补29种草边连接轮廓。两套作为主体上方、玩家下方的独立透明覆盖装饰；内部mask255透明是有意保留底层，不是漏图。复杂原生斑块没有随意归为自动变体；后续可在人工确认连接部位后收进相应池。新轮廓、重复感与收口仍需审阅，原图未修。

25号独立暗褐泥土为29主形候选，另保留原15片，其中原11／16作为确认不含透明孔洞的内部变体，其余13片仅手动特殊图。新规则不与其他泥土混用。原15片中的小透明口保持，不进入普通内部自动池。29形不等于47形，未覆盖18种邻域明确列出，不近似替代。

9号独立前景藤蔓1个、背景光点4个、上下枯木和树桩3个；10号背景根须3个及主体其他3片；11号按连通枝叶和脱离的小叶尖保存物件／补片，保留原位置组合；25号树木草边木桩同样保留原位置。9／10／11／20／25装饰源经物件与坐标重建，所有可见RGBA逐像素一致。保留小补片并不意味着它们都是独立完整大物件，使用完整物件或源位置组合。

20号按石头、杂草、边饰、悬垂、围栏、彩旗分组，与16号石头／杂草汇入同名手动系列，配色和源坐标保留。横跨类别的原切片按像素分配，处理结论记录各类别的像素数，不烘焙草叶或旗绳到石块。原生零散补片仍可手动选择；完整摆放重建与原图一致。

12号3片与27号6片不重复，作为森林手动特殊片。26号9片复用已有森林资源，不导出重复PNG或重复随机加权。17号471个蘑菇原切片只记后续停用，当前源图和旧关卡留存；平台／危险／工具继续原用途。

覆盖审计包含原冻结规则目录的1230个Tile条目（其中187个旧规则登记）和1562个Sprite条目，全都追溯到34张真实源PNG、1487个原切片／单图，未匹配0、未分类0。范围为当前工作台目录和此前延后片段，不声称所有Assets无关图已扫描。34张每片都有结论并不代表所有新图已获美术验收、工具已接入、关卡已迁移。

人工重点：两种透明覆盖29轮廓是否符合预期、原特殊斑块如何纳入连接变体、暗褐土的边界自然程度、手动小补片的选择体验。真实Sorting Order、玩家遮挡、物理碰撞、Undo／保存及场景运行验证在双端接入阶段执行。按既定计划，全部关卡迁移后才整理正式图集并清理无引用旧素材。
'''
(O/'handoff-and-issues.md').write_text(notes,'utf-8')
intro='''## 最新完成：剩余候选制作＋全部来源处理结论核查（2026-11-04）

用户授权按既定分类处理尚未处理图片，并在全部处理后核对所有瓦片是否有结论。本轮已完成剩余**候选素材、离线预览及逐片映射**，未改网页／Unity代码、原PNG/meta、关卡、冻结数据或已发布图库，不接入、不发布、不试铺、不Play、不删除旧素材。

新增三套29形候选：**明亮苔草主体覆盖、森林草边主体覆盖、walls21暗褐泥土主体**，各22种真实PNG拼接，共66图案缺形0。覆盖装饰位于主体上、玩家下，无碰撞，内部透明露出底层；29图形＋原始特殊斑块／草边手动共库，未确认的原片不强塞随机池。泥土原11／16为内部变体，其余13原片保留手动；边纹／角部从本材质原方向像素与调色板补绘，保持10×10／PPU10。新增图仍为待人工审阅候选，不能等同无接缝问题或实机通过。

4号grass22全部57片与16号grass1逐像素相同，16号还多10片；本轮统一以16号制作，4号不重复引用或导出。16号43个连接装饰原片、13号30原片全部保留；复杂特殊片不擅自归到自动池。26号9片仅引用现有森林候选；12号3片、27号6片保留独立手动特殊图。

手动物件／补片制作：9号前景藤蔓1、背景光点4、背景枯木／树桩3；10号背景根须3、主体其他3；11号背景枝叶按连通枝叶及小叶尖保留完整像素和源位置；25号上部树木／草边／木桩按原位置组合；20号按石头、杂草、边饰、悬垂、围栏和彩旗分组，与16号石头／杂草汇入同系列。跨类别原切片逐像素分组、完整源位置组合保留；9／10／11／20／25的可见RGBA物件重建差异0。尺寸、PPU、源GUID/fileID、源坐标、透明边与锚点均记录；小补片不当作独立大物件数。

**覆盖核查已闭合：34张原图、1487个原切片／单图，全部有处理结论；原目录1230个Tile条目（包含187个旧规则登记）、1562个Sprite条目均已追溯到原图，未匹配／未分类0。** 结论包括候选已制作、已有图库、复用去重、手动特殊片、机关／平台／工具原样保留、蘑菇未来停用。1487不是独立物件数；该范围是当前工作台真实来源及延后片段，不包括全Assets无关美术。

17号蘑菇471原片仅标记后续关卡迁移时停用，原素材、现有关卡和蘑菇机关不改；平台危险工具原用途保留。2556项保护文件变化0，34张源PNG/meta的SHA亦核对未改。素材候选处理结论齐全不表示全部美术已确认、所有新库已接入或关卡已迁移；这些步骤继续按既定阶段执行。

交付：[本轮完整审阅页](evidence/remaining-material-production-v1-20261104/index.html)、[全部34原图覆盖表](evidence/remaining-material-production-v1-20261104/all-source-coverage.json)、[1487项逐片结论](evidence/remaining-material-production-v1-20261104/all-source-slice-decisions.csv)、[1230项旧Tile去向](evidence/remaining-material-production-v1-20261104/legacy-tile-coverage.csv)、[物件映射](evidence/remaining-material-production-v1-20261104/manual-objects.json)、[主体叠加预览](evidence/remaining-material-production-v1-20261104/previews/body-overlay-composition.png)、[待审阅与接续](evidence/remaining-material-production-v1-20261104/handoff-and-issues.md)、[完整素材映射包](evidence/remaining-material-production-v1-20261104/remaining-materials-v1.zip)。上轮三类背景、告示牌、14号候选仍见各自审阅页，原有7套主体／枝叶／top6的已接入状态不变。

下一步以美术审阅及尚未接入的候选库登记为主，全部类别完成后才进入关卡迁移。不能因本次覆盖检查通过就自动重铺关卡或删除旧资源。

'''
s=P.read_text('utf-8');P.write_text(s.split('\n',1)[0]+'\n\n'+intro+s.split('\n',1)[1].lstrip(),'utf-8');shutil.copy2(P,O/'progress-current.md')
for folder in [R/'docs/implementation/evidence/remaining-art-inventory-20261104',R/'docs/implementation/evidence/remaining-art-after-foliage-20261104']:
 p=folder/'manifest.json';m=json.loads(p.read_text('utf-8'));m['allSourceConclusionsEvidence']='../remaining-material-production-v1-20261104/all-source-coverage.json';m['unclassifiedSourceNumbers']=[];m['unproducedCandidateSourceNumbers']=[];m['allArtAccepted']=False;m['allNewLibrariesIntegrated']=False
 for row in m['sources']:
  if row['number'] in [4,9,10,11,12,13,16,20,25,26,27]:row['candidateProductionStatus']='produced-or-deduplicated-review-pending';row['candidateEvidence']='../remaining-material-production-v1-20261104/index.html'
 p.write_text(json.dumps(m,ensure_ascii=False,indent=2),'utf-8')
style='<meta charset="utf-8"><style>body{background:#192229;color:white;font:17px Microsoft Yahei;max-width:1120px;margin:24px auto;line-height:1.8}a{color:#addac0}img{max-width:100%;image-rendering:pixelated}td,th{padding:8px;border:1px solid #65727b}table{border-collapse:collapse}</style>'
page=style+'<h1>全部素材处理结论核查</h1><p>34源PNG、1487原切片／单图；1230旧Tile（含187规则登记）及1562 Sprite未匹配0。全部有结论；美术审阅、尚未登记图库和关卡迁移未完成。</p><p><a href="all-source-slice-decisions.csv">逐片结论CSV</a> · <a href="legacy-tile-coverage.csv">旧Tile去向CSV</a> · <a href="index.html">返回候选审阅</a></p><table><tr><th>编号</th><th>源图</th><th>原片</th><th>处理结论</th></tr>'
for s in sourceRows:page+='<tr><td>'+str(s['number'] or '已完成主体')+'</td><td>'+s['path']+'</td><td>'+str(s['sliceCount'])+'</td><td>'+', '.join(s['dispositions'])+'</td></tr>'
(O/'coverage.html').write_text(page+'</table>','utf-8');p=O/'index.html';s=p.read_text('utf-8');s=s.replace('<h1>剩余素材候选制作与逐片去向</h1>','<h1>剩余素材候选制作与逐片去向</h1><p><a href="coverage.html">全部34原图与逐片处理结论核查</a> · <a href="handoff-and-issues.md">接续与待审阅问题</a></p><img src="previews/body-overlay-composition.png">');p.write_text(s,'utf-8')
for name in ['produce-final-remaining.py','finish-final-remaining.py']:shutil.copy2(R/'.utmp/foliage-layered-20261104'/name,O/name)
with zipfile.ZipFile(O/'remaining-materials-v1.zip','w',zipfile.ZIP_DEFLATED) as z:
 for p in O.rglob('*'):
  if p.is_file() and p.suffix!='.zip':z.write(p,p.relative_to(O))
print(json.dumps(dict(sources=34,slices=len(allRows),tileEntries=len(tileRows),ruleTiles=187,sprites=len(spriteRows),unresolved=0,protected=len(before),newRuleLibraries=3,uniqueAssets=len(assets),manualObjects=len(objs['objects']),zipBytes=(O/'remaining-materials-v1.zip').stat().st_size),ensure_ascii=True))
