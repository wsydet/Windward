from pathlib import Path
import json,math,html,hashlib,zipfile,copy
from PIL import Image,ImageDraw,ImageFont
import numpy as np
R=Path.cwd();E=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
rooms=read(R/'Migration/Mountain/room-reconstruction-catalog.json')['rooms'];cams={c['id']:c for c in read(R/'Migration/Mountain/camera-checkpoint-regions.json')['regions']}
font=lambda n:ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',n)
ns={};exec((E/'pixel-renderer.py').read_text().split('\ne=R/')[0],ns);ns['S']=20
render=ns['render'];S=20
labels={'prologue':'序章','forest':'森林','summit':'山顶'}
cn={'Crossroad':'岔路','Learn to move and jump':'移动与跳跃','Learn to wall jump':'墙跳教学','Learn to use flag':'挥旗教学','Ready to climb':'准备攀登','First Step':'森林入口','Broken Road':'破碎道路','Jump using Mushroom':'蘑菇教学','Mushroom Forest':'蘑菇森林','Stand on Mantis':'螳螂承载','Bounce the other way':'反向弹射','Sticker behind':'背后的贴纸','Flying Mantis':'飞行螳螂','Lonely Sticker':'孤独的贴纸','Rest':'休息处','Falling Mantis':'下落的螳螂','Travel with Mantis':'与螳螂同行','Between Wall and Danelion':'墙与蒲公英之间','End of Forest':'森林终点','Wind above Mantis':'螳螂上方的风','Dandelion Bounce':'蒲公英弹跳','Platformless Jump':'无平台跳跃','Jump to other side':'跳向另一侧','Follow Cloud':'跟随云朵','From Wall to Cloud':'从墙到云','Follow Cloud to other side':'乘云到另一侧','Wall and Jump':'墙与跳跃','Top':'山顶','Two Cloud':'两朵云','Very Close':'近在咫尺','Move with Cloud':'随云移动','Near top':'接近山顶'}
def frame(boxes):
 x=math.floor(min(b['min']['x'] for b in boxes)*4)/4;y=math.floor(min(b['min']['y'] for b in boxes)*4)/4
 X=math.ceil(max(b['max']['x'] for b in boxes)*4)/4;Y=math.ceil(max(b['max']['y'] for b in boxes)*4)/4
 return [x-1,y-1,math.ceil(X-x+2),math.ceil(Y-y+2)]
def cut(im,scene,fr):
 x,y,w,h=fr;sx,sy,sw,sh=scene
 return im.crop((round((x-sx)*S),round((sy+sh-y-h)*S),round((x+w-sx)*S),round((sy+sh-y)*S)))
def fit(im,size):
 r=min(size[0]/im.width,size[1]/im.height)
 return im.resize((max(1,round(im.width*r)),max(1,round(im.height*r))),Image.Resampling.NEAREST)
records=[];total=0;scene_records=[]
for lv in labels:
 d=read(E/(lv+'-source-geometry.json'));ownrooms=[r for r in rooms if r['levelId']==lv and r['groupKind']=='source-room-block']
 fr=frame([r['worldGridEnvelope'] for r in rooms if r['levelId']==lv]);rawim=render(d,fr);rawim.save(E/(lv+'-world-raw.png'))
 # Only presentation helpers are hidden in the clean view; original geometry remains archived.
 clean=copy.deepcopy(d)
 for s in clean['sprites']:
  if s['source']['source']=='Assets/Prefab/Temp/ReBirthArea.prefab':s['enabled']=False
 im=render(clean,fr);im.save(E/(lv+'-world.png'))
 scene_records.append(dict(level=lv,frame=fr,image=lv+'-world.png',roomCount=len(ownrooms)))
 numbered=im.copy();draw=ImageDraw.Draw(numbered)
 # Camera windows preserve the old room's view; all-content links retain outlying source cells.
 for r in ownrooms:
  total+=1;name=r['sourceName'].removeprefix('LevelChip-');title=cn.get(name,name);rid=r['id'];slug=f'{total:02d}-'+rid.replace('/','-');boxes=[]
  for cid in r['cameraIds']:
   c=cams[cid]
   if not c['activeInHierarchy']:continue
   boxes.extend(q['worldAabb'] for q in c['colliders'] if q['enabled'])
  rf=frame(boxes or [r['worldGridEnvelope']]);full=frame([r['worldGridEnvelope']]+boxes)
  image=cut(im,fr,rf);image.save(E/(slug+'.png'));fullimg=cut(im,fr,full);fullimg.save(E/(slug+'-full.png'));cut(rawim,fr,rf).save(E/(slug+'-raw.png'))
  record=dict(number=total,id=rid,title=title,sourceName=r['sourceName'],level=lv,frame=rf,allContentFrame=full,image=slug+'.png',allContentImage=slug+'-full.png',mapIds=[m['id'] for m in r['maps']],cameraIds=r['cameraIds'])
  record['rawImage']=slug+'-raw.png';records.append(record)
  x,y,w,h=rf;xx=round((x-fr[0])*S);yy=round((fr[1]+fr[3]-y-h)*S)
  draw.rectangle((xx,yy,xx+w*S,yy+h*S),outline='#d6bc69',width=2);draw.rectangle((xx,yy,xx+80,yy+32),fill='#141d22');draw.text((xx+5,yy+2),f'{total:02d}',font=font(24),fill='#f5df92')
 numbered.save(E/(lv+'-world-index.png'))
 print(lv,'rendered',len(ownrooms),im.size,flush=True)
# Per-theme sheets and a single full collection sheet.
def sheet(rows,path,columns=3):
 cw,ch=540,370;canvas=Image.new('RGB',(columns*cw+32,math.ceil(len(rows)/columns)*ch+100),'#10171d');g=ImageDraw.Draw(canvas)
 g.text((16,12),'Mountain 老项目 · 原始关卡参考图集',font=font(28),fill='#e7eeec')
 g.text((16,52),'原场景静态复原 · 净图仅隐藏检查点白块 · 编号用于检索，不代表游玩顺序',font=font(17),fill='#a4b4bb')
 for i,r in enumerate(rows):
  x=16+i%columns*cw;y=94+i//columns*ch
  g.text((x+5,y),f"{r['number']:02d}  {r['title']}",font=font(22),fill='#c7dda7')
  g.text((x+5,y+30),r['sourceName'].removeprefix('LevelChip-'),font=font(15),fill='#99adb6')
  src=Image.open(E/r['image']);thumb=fit(src,(cw-16,ch-72));canvas.paste(thumb,(x+(cw-16-thumb.width)//2,y+59+(ch-72-thumb.height)//2))
 canvas.save(E/path)
sheet(records,'all-rooms.png',4)
for lv in labels:sheet([r for r in records if r['level']==lv],lv+'-contact-sheet.png',2 if lv=='prologue' else 3)
manifest=dict(sourceRoot='C:/Users/wuyu/My/Mountain',kind='serialized-static-original',rooms=records,scenes=scene_records,limitations=['Not a Unity Game View screenshot; no animated frame, lighting, postprocessing or gameplay pass.','Camera reference crops use original trigger regions; full-content images retain original source outliers.','No migrated scene or transformed web baseline is an image source.'])
(E/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
parts=['<!doctype html><html lang="zh-CN"><meta charset="utf-8"><title>Mountain 原始关卡图集</title><style>body{background:#10171d;color:#d9e2e5;font:17px sans-serif;margin:28px}a{color:#bddb98}nav{position:sticky;top:0;background:#10171ded;padding:14px}section{margin:36px 0}article{background:#1a242b;padding:20px;margin:22px 0;border-radius:8px}img{image-rendering:pixelated;max-width:100%;height:auto}small{color:#9eb1b9}h2{color:#c7dda7}details{margin-top:12px}</style><h1>Mountain 老项目原始关卡图集</h1><p>32 个命名关卡＋森林公共地块。直接读取老场景、Prefab、原贴图及切片，不以迁移或移动后的场景作为来源。</p><p>这是原始序列化静态复原，保留原坐标、Grid、矩阵、PPU/Pivot、激活和排序。不是旧项目运行截图；不复刻后处理、光照和动画时序。隐藏墙保持初始遮挡。净图仅隐藏 ReBirthArea 白色检查点标记；原始静态图另附。远景保持序列化初始位置，不模拟相机跟随。</p><nav><a href="all-rooms.png">全部关卡总览</a> · <a href="#prologue">序章</a> · <a href="#forest">森林</a> · <a href="#summit">山顶</a> · <a href="handoff.md">来源/后续规则</a></nav>']
for lv,label in labels.items():
 parts.append(f'<section id="{lv}"><h2>{label}</h2><a href="{lv}-world.png">原场景完整地图</a> · <a href="{lv}-world-index.png">带关卡编号地图</a> · <a href="{lv}-contact-sheet.png">本章总览</a>')
 for r in records:
  if r['level']!=lv:continue
  parts.append(f'<article id="room-{r["number"]}"><h2>{r["number"]:02d} · {html.escape(r["title"])}</h2><p>{html.escape(r["sourceName"])}<br><small>原身份 {r["id"]} · 原视域参考 {r["frame"]}</small></p><a href="{r["rawImage"]}">含检查点标记的原始静态图</a><br><a href="{r["image"]}"><img loading="lazy" src="{r["image"]}"></a><details><summary>查看本房全部原始地块范围（含原框外内容/邻接画面）</summary><a href="{r["allContentImage"]}"><img loading="lazy" src="{r["allContentImage"]}"></a></details></article>')
 parts.append('</section>')
(E/'index.html').write_text('\n'.join(parts),encoding='utf-8')
print('complete',len(records),flush=True)
