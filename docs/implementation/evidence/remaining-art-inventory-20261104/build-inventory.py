from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,yaml,math,hashlib,csv,shutil,html
R=Path.cwd();T=R/'.utmp/remaining-art-inventory-20261104';O=R/'docs/implementation/evidence/remaining-art-inventory-20261104';O.mkdir(exist_ok=True);(O/'originals').mkdir(exist_ok=True);(O/'previews').mkdir(exist_ok=True);(O/'slices').mkdir(exist_ok=True)
shutil.copy2(R/'docs/implementation/terrain-art-progress-20261104.md',O/'progress-before.md')
rows=json.loads((T/'remaining-sources.json').read_text('utf-8'));defs={
'froest5':('A','细苔藓底边','待整理片段'), 'forest9':('A','竖向岩壁与风化片段','待整理片段'), 'forest8':('A','局部苔藓／岩壁片段','待整理片段'), 'top2':('A','边饰、悬垂片、草植、散石、木片与旗帜','待拆分装饰'),
'grass 1':('B','草皮、草叶与石色边缘混合','待拆分装饰'), 'grass22':('B','另一套草皮、草叶与石色边缘混合','待拆分装饰'), 'froest4':('B','细草边、草丛与叶片','待整理装饰'), 'froest8':('B','深绿枝叶／藤蔓片段','待整理装饰'), 'froest8 1':('B','同类枝叶的另一原图，像素并非完全相同','待整理装饰'), 'forest10':('B','藤蔓、横向枯木及点状片段','待整理装饰'), 'forest11':('B','悬挂绳索／根须与长条片段','待确认装饰'), 'forest12':('B','竖向枝叶、悬垂植物及褐色片段','待确认装饰'), 'mushroom':('B','大型蘑菇组合图；471是切片格数，不是471个蘑菇','待按完整物件整理'),
'sigh':('C','告示牌、标识及支架；需按整块物件组合','待整理物件'), 'sign2':('C','告示牌支杆片段','待整理物件'),
'froest7':('D','混合土层、木纹、木块及零碎片段','待逐块确认主体／物件用途'), 'walls21':('D','混合土层、树木、草边与零碎片段','待逐块确认主体／背景／装饰用途'),
'bg2-Sheet':('E','深色森林背景连接图','背景，暂不处理'), 'bg2-Sheet-2':('E','另一张深色森林背景连接图','背景，暂不处理'), 'top3':('E','深紫色岩壁／墙面图','待确认图层用途'), 'top4':('E','暖色岩壁覆盖／风化轮廓','待确认图层用途'), 'top5':('E','较浅紫色岩壁／墙面图','待确认图层用途'), 'top6':('E','暗色碎屑／点状片段','待确认图层用途'),
'ci':('F','荆棘危险','原生危险，保持'), 'danger':('F','尖刺危险','原生危险，保持'), 'platform':('F','木平台片段','原生平台，保持'),
'Whitebox':('G','白盒保护资源','工具，保持'), 'tempTile':('G','临时白格资源','工具，保持')}
groups={'A':'剩余边缘片段与top2','B':'草皮、枝叶、枯木与蘑菇','C':'告示牌及支杆','D':'混合图集：先核对用途','E':'背景、岩壁与暗色片段','F':'平台与危险：仅列出保留','G':'工具资源：仅列出保留'}
font=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',20);small=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',13);title=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',25);slice_rows=[]
def checker(size):
 b=Image.new('RGB',size,'#303c46');d=ImageDraw.Draw(b)
 for y in range(0,size[1],8):
  for x in range(0,size[0],8):
   if (x//8+y//8)%2:d.rectangle((x,y,x+7,y+7),fill='#44515c')
 return b
def paste(canvas,q,xy,maxsize,up=5):
 k=min(up,maxsize[0]/q.width,maxsize[1]/q.height);q=q.resize((max(1,round(q.width*k)),max(1,round(q.height*k))),Image.Resampling.NEAREST);b=checker(q.size);b.paste(q,(0,0),q);canvas.paste(b,xy)
for i,r in enumerate(rows):
 key=Path(r['path']).stem;g,desc,status=defs[key];r.update(number=i+1,key=key,group=g,description=desc,status=status,sliceCount=r['slices'] or 1);p=R/r['path'];meta=Path(str(p)+'.meta');r['sourceSha256']=hashlib.sha256(p.read_bytes()).hexdigest();r['metaSha256']=hashlib.sha256(meta.read_bytes()).hexdigest();shutil.copy2(p,O/'originals'/p.name);shutil.copy2(meta,O/'originals'/meta.name);imp=yaml.safe_load(meta.read_text('utf-8-sig'))['TextureImporter'];im=Image.open(p).convert('RGBA');sprites=imp.get('spriteSheet',{}).get('sprites',[])
 if not sprites:sprites=[dict(name=key,rect=dict(x=0,y=0,width=im.width,height=im.height),internalID=None,alignment=0,pivot=dict(x=.5,y=.5))]
 r['pages']=[]
 for page in range(math.ceil(len(sprites)/64)):
  chunk=sprites[page*64:page*64+64];board=Image.new('RGB',(1120,60+math.ceil(len(chunk)/8)*126),'#192229');d=ImageDraw.Draw(board);d.text((14,10),str(r['number'])+'. '+p.name+' · 原切片 '+str(page*64)+'～'+str(page*64+len(chunk)-1),font=font,fill='white')
  for j,sp in enumerate(chunk):
   rect=sp['rect'];x,y,w,h=[int(rect[k]) for k in ['x','y','width','height']];q=im.crop((x,im.height-y-h,x+w,im.height-y));X=12+j%8*140;Y=48+j//8*126;paste(board,q,(X,Y),(110,82),8);label=sp['name'];label='_'+label.rsplit('_',1)[-1] if '_' in label else '#'+str(page*64+j);d.text((X,Y+84),label+' / '+str(w)+'×'+str(h),font=small,fill='#d6e2e8')
   slice_rows.append(dict(texture=r['path'],guid=r['guid'],sprite=sp['name'],fileID=sp.get('internalID'),x=x,y=y,width=w,height=h,ppu=imp['spritePixelsToUnits'],alignment=sp.get('alignment'),pivot=sp.get('pivot'),group=g,status=status))
  filename='slices/'+str(r['number']).zfill(2)+'-'+str(page+1)+'.png';board.save(O/filename);r['pages'].append(filename)
 b=Image.new('RGB',(max(700,im.width*3+32),90+im.height*3),'#192229');d=ImageDraw.Draw(b);d.text((16,12),str(r['number'])+'. '+p.name+' · '+str(r['sliceCount'])+'原切片 / PPU'+str(r['ppu']),font=font,fill='white');paste(b,im,(16,65),(im.width*3,im.height*3),3);r['preview']='previews/'+str(r['number']).zfill(2)+'-atlas.png';b.save(O/r['preview'])
for g in groups:
 members=[r for r in rows if r['group']==g];h=70+math.ceil(len(members)/3)*360;b=Image.new('RGB',(1140,h),'#192229');d=ImageDraw.Draw(b);d.text((16,10),g+' · '+groups[g],font=title,fill='white')
 for j,r in enumerate(members):
  X=16+j%3*380;Y=62+j//3*360;d.text((X,Y),str(r['number'])+'. '+Path(r['path']).name+' / '+str(r['sliceCount']),font=font,fill='white');paste(b,Image.open(R/r['path']).convert('RGBA'),(X,Y+36),(345,275),3)
 b.save(O/('group-'+g+'.png'))
manifest=dict(scope='Frozen terrain-rules catalog sprite/Tile references, full source sheets of those families, plus the three deferred fragment sources. Completed main suites and forest2 decorations excluded; backgrounds, mechanisms and tools listed separately for preservation.',sources=rows,totalSourceSheets=len(rows),totalSlicesIncludingSingle= sum(r['sliceCount'] for r in rows),sourceSheetsForReview=sum(r['group'] not in ['F','G'] for r in rows),slicesForReview=sum(r['sliceCount'] for r in rows if r['group'] not in ['F','G']),derivedAlias=dict(tileIndex=1079,source='top6.png',note='Existing aligned crop of top6_1; not counted as another original sheet'),artModified=False,codeModified=False,roomsModified=False)
(O/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),'utf-8')
with (O/'slices.csv').open('w',encoding='utf-8-sig',newline='') as f:w=csv.DictWriter(f,fieldnames=list(slice_rows[0]));w.writeheader();w.writerows(slice_rows)
style='<style>body{background:#152027;color:#dfebf0;font:16px Microsoft YaHei,sans-serif;max-width:1400px;margin:30px auto;padding:0 20px}a{color:#a3d4e5}p{line-height:1.8}img{max-width:100%;image-rendering:pixelated}article{background:#202e38;padding:18px;margin:20px 0}table{border-collapse:collapse;width:100%}td,th{border:1px solid #50616c;padding:9px;text-align:left}</style>'
body='<h1>剩余素材：全部原图与逐片索引</h1><p>共28张原图，1233个原切片／单图；其中23张、1206片为后续审阅范围，平台／危险／工具5张、27片只列出保留。切片数不等于物件数量；大蘑菇和告示牌应按完整物件看。图片取自真实PNG与meta，未改素材、规则、关卡或正式分类。</p><p><a href="manifest.json">原图清单</a> · <a href="slices.csv">逐片来源与坐标</a></p>'
for g,label in groups.items():
 body+='<h2>'+g+' · '+label+'</h2><img src="group-'+g+'.png"><table><tr><th>编号</th><th>原图</th><th>切片数</th><th>内容与状态</th><th>预览</th></tr>'
 for r in [r for r in rows if r['group']==g]:
  detail=str(r['number']).zfill(2)+'.html';body+='<tr><td>'+str(r['number'])+'</td><td>'+html.escape(Path(r['path']).name)+'</td><td>'+str(r['sliceCount'])+'</td><td>'+r['description']+'；'+r['status']+'</td><td><a href="'+detail+'">原图＋全部编号切片</a></td></tr>'
  text='<h1>'+str(r['number'])+'. '+Path(r['path']).name+'</h1><p>'+r['description']+'；'+r['status']+'</p><p>'+r['path']+'<br>原生'+str(r['size'])+'，PPU '+str(r['ppu'])+'；'+str(r['sliceCount'])+'切片。编号直接对应原Sprite名；预览棋盘不在素材内。</p><p><a href="index.html">返回总表</a> · <a href="originals/'+Path(r['path']).name+'">原PNG</a></p><img src="'+r['preview']+'"><h2>全部切片（原像素尺寸标在每格下）</h2>'+''.join('<img src="'+page+'">' for page in r['pages'])
  (O/detail).write_text('<!doctype html><meta charset="utf-8">'+style+text,'utf-8')
 body+='</table>'
(O/'index.html').write_text('<!doctype html><meta charset="utf-8"><title>Windward剩余素材全表</title>'+style+body,'utf-8')
assert all(hashlib.sha256((R/r['path']).read_bytes()).hexdigest()==r['sourceSha256'] and hashlib.sha256(Path(str(R/r['path'])+'.meta').read_bytes()).hexdigest()==r['metaSha256'] for r in rows)
print(json.dumps({k:v for k,v in manifest.items() if k not in ['sources','scope']},ensure_ascii=True));print('Groups',[(g,len([r for r in rows if r['group']==g]),sum(r['sliceCount'] for r in rows if r['group']==g)) for g in groups])
