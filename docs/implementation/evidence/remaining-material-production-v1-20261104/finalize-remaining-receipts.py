from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,zipfile,shutil
R=Path(r'C:/Users/wuyu/My/Windward');O=R/'docs/implementation/evidence/remaining-material-production-v1-20261104';P=R/'docs/implementation/terrain-art-progress-20261104.md'
# Correctly distinguish terrain-art source coverage from the additional sticker
# atlas discovered while checking all legacy Sprite references.
s=P.read_text('utf-8');s=s.replace('**覆盖核查已闭合：34张原图、1487个原切片／单图，全部有处理结论；原目录1230个Tile条目（包含187个旧规则登记）、1562个Sprite条目均已追溯到原图，未匹配／未分类0。**','**覆盖核查已闭合：34张瓦片原图、1487个原切片／单图，全部有处理结论；原目录1230个Tile条目（包含187个旧规则登记）均已追溯。1562个Sprite中，1561项来自这批原图，另1项来自既有贴纸图集Stickers/World/export.png，按原样保留处理。包括该图集35片在内，合计35张来源、1522条逐片结论；未匹配／未分类0。**').replace('[1487项逐片结论]','[1522项逐片结论（含贴纸保留）]');P.write_text(s,'utf-8');shutil.copy2(P,O/'progress-current.md')
p=O/'handoff-and-issues.md';s=p.read_text('utf-8').replace('和1562个Sprite条目，全都追溯到34张真实源PNG、1487个原切片／单图，未匹配0、未分类0。','全部追溯到34张瓦片原图、1487个原切片／单图。另核对1562个Sprite，其中1561项来自上述来源，1项为既有贴纸图集export.png，整张图集35片按原用途保留；合计35来源、1522条逐片结论，未匹配0、未分类0。');p.write_text(s,'utf-8')
p=O/'coverage.html';s=p.read_text('utf-8').replace('34源PNG、1487原切片／单图；1230旧Tile（含187规则登记）及1562 Sprite未匹配0。','34张瓦片原图1487片，另有1张贴纸图集35片保留，合计35来源1522条逐片结论；1230旧Tile（含187规则登记）及1562 Sprite未匹配0。');p.write_text(s,'utf-8')
# Audit exact references and keep intermediate pixel candidates out of the package.
p=O/'candidate-assets.json';m=json.loads(p.read_text('utf-8'));allAssets={a['id']:a for a in m['assets']};objects=json.loads((O/'manual-objects.json').read_text('utf-8'))['objects'];used={o['asset'] for o in objects}
for c in (O/'rules').glob('*/catalog.json'):
 cat=json.loads(c.read_text('utf-8'));used.update(e['asset'] for e in cat['entries'])
assert used<=set(allAssets)
inactive=set(allAssets)-used;assets=[a for a in m['assets'] if a['id'] in used];m.update(assets=assets,uniqueAssetCount=len(assets));p.write_text(json.dumps(m,ensure_ascii=False,indent=2),'utf-8')
(O/'asset-reference-audit.json').write_text(json.dumps(dict(referencedAssets=len(assets),missingReferences=[],intermediateCandidatesExcludedFromPackage=sorted(inactive),localIntermediateFilesPreserved=True),ensure_ascii=False,indent=2),'utf-8')
summary=O/'summary.json';m=json.loads(summary.read_text('utf-8'));m['uniqueAssets']=len(assets);summary.write_text(json.dumps(m,ensure_ascii=False,indent=2),'utf-8')
# Main-rule fixture edge diagnostics expose all differences instead of declaring
# the artwork seamless from a successful shape lookup alone.
results=[]
for d in (O/'rules').iterdir():
 if not d.is_dir():continue
 cat=json.loads((d/'catalog.json').read_text('utf-8'));verify=json.loads((d/'verification.json').read_text('utf-8'));es={e['id']:e for e in cat['entries']};pics={id:Image.open(O/allAssets[e['asset']]['file']).convert('RGBA') for id,e in es.items()};pairs=diff=alpha=core=0
 for t in verify['tests']:
  cs={(c['x'],c['y']):c for c in t['cells']}
  for (x,y),c in cs.items():
   a=pics[c['entry']]
   for dx,dy in [(1,0),(0,1)]:
    n=cs.get((x+dx,y+dy))
    if not n:continue
    b=pics[n['entry']]
    for k in range(10):
     pa=a.getpixel((9,k) if dx else (k,9));pb=b.getpixel((0,k) if dx else (k,0));pairs+=1;diff+=pa!=pb;alpha+=bool(pa[3])!=bool(pb[3]);core+=cat['kind']=='body' and k in [4,5] and (not pa[3] or not pb[3])
 assert core==0
 results.append(dict(id=cat['id'],patterns=22,connectedPixelPairs=pairs,rgbaDifferences=diff,alphaDifferences=alpha,bodyCorePortLeaks=core,note='Natural source silhouettes/texture differences are retained for art review. Overlay transparent interiors are intentional.'))
(O/'seam-diagnostics.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),'utf-8')
# Three-family overview and a concise representative manual gallery.
reports=json.loads((O/'new-source-decisions.json').read_text('utf-8'))['ruleLibraries'];b=Image.new('RGB',(1680,425),'#192229')
for i,r in enumerate(reports):b.paste(Image.open(O/'rules'/r['id']/'previews/full-29.png').resize((560,425),Image.Resampling.NEAREST),(i*560,0))
b.save(O/'previews/new-three-29-overview.png');F=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',23);f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',14);b=Image.new('RGB',(1120,730),'#192229');dr=ImageDraw.Draw(b);dr.text((18,12),'手动物件举例 · 原生像素与尺寸（包含独立补片）',font=F,fill='white')
selections=[]
for family in ['foreground-vines','background-wood','background-roots','background-foliage','background-tree-and-stump','stones','weeds','other-hanging','other-fence','other-flags','body-other','background-particles']:
 a=max((o for o in objects if o['family']==family),key=lambda o:o['nativePixels'][0]*o['nativePixels'][1]);selections.append(a)
for i,o in enumerate(selections):
 q=Image.open(O/allAssets[o['asset']]['file']).convert('RGBA');k=max(1,min(5,240//q.width,135//q.height));q=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);bg=Image.new('RGB',q.size,'#3c4a54');bg.paste(q,(0,0),q);X=18+i%4*280;Y=60+i//4*215;b.paste(bg,(X,Y));dr.text((X,Y+145),o['family'],font=f,fill='white');dr.text((X,Y+166),str(o['nativePixels'])+'px / '+o['renderRole'],font=f,fill='#c5d3dc')
b.save(O/'previews/manual-examples.png')
p=O/'index.html';s=p.read_text('utf-8').replace('<h1>剩余素材候选制作与逐片去向</h1>','<h1>剩余素材候选制作与逐片去向</h1><img src="previews/new-three-29-overview.png"><img src="previews/manual-examples.png">');p.write_text(s,'utf-8')
inactiveFiles={allAssets[id]['file'] for id in inactive}
with zipfile.ZipFile(O/'remaining-materials-v1.zip','w',zipfile.ZIP_DEFLATED) as z:
 for p in O.rglob('*'):
  if p.is_file() and p.suffix!='.zip' and p.relative_to(O).as_posix() not in inactiveFiles:z.write(p,p.relative_to(O))
print(json.dumps(dict(sourceSheets=35,tileSourceSheets=34,tileSourceSlices=1487,allSourceSlicesIncludingPreservedStickers=1522,activeAssets=len(assets),manualObjectsIncludingSupplements=len(objects),fixtures=66,missingReferences=0,bodyCorePortLeaks=0),ensure_ascii=True))
