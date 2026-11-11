from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,yaml,shutil,hashlib
R=Path('C:/Users/wuyu/My/Windward');O=R/'docs/implementation/evidence/rocktile2-29-v1-20261104';T=R/'.utmp/rocktile2-20261104';ss=yaml.safe_load((O/'source-backup/rocktile2.png.meta').read_text('utf-8-sig'))['TextureImporter']['spriteSheet']['sprites'];f=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',14)
for id in ['earth-stone-29','dark-earth-29']:
 out=O/id;m=json.loads((out/'manifest.json').read_text('utf-8'));assigned={int(e['sourceSprite'].split('_')[-1]) for e in m['entries'] if e['sourceSprite']};m['sourceSlices']=[s for s in ss if int(s['name'].split('_')[-1]) in assigned];(out/'manifest.json').write_text(json.dumps(m,ensure_ascii=False,indent=2),'utf-8')
 if id=='dark-earth-29':
  errors=[]
  for s in m['slots']:
   q=Image.open(out/s['file']).convert('RGBA');mask=s['canonicalMask']
   for bit,ps in [(1,[(9,k) for k in range(3,7)]),(2,[(k,0) for k in range(3,7)]),(4,[(0,k) for k in range(3,7)]),(8,[(k,9) for k in range(3,7)])]:
    pixels=[q.getpixel(p)[:3] for p in ps];connected=bool(mask&bit);passed=any(p==(0,0,0) for p in pixels) if connected else any(p!=(0,0,0) for p in pixels)
    if not passed:errors.append([s['shapeId'],bit,connected])
  report=dict(cases=116,errors=errors,method='middle four edge pixels include black fill for connected direction, brown wall for exposed direction; native chips allowed',note='palette-specific diagnostic, not full art acceptance');(out/'cardinal-pixel-check.json').write_text(json.dumps(report,indent=2),'utf-8');print(report);assert not errors
 v=json.loads((out/'verification.json').read_text('utf-8'));b=Image.new('RGB',(1120,6*240),'#1b2228');d=ImageDraw.Draw(b)
 for i,t in enumerate(v['tests']):
  q=Image.open(out/t['file']).convert('RGBA');cells={(c['x'],c['y']) for c in t['cells']};diff=0
  for x,y in cells:
   for dx,dy in [(1,0),(0,1)]:
    if (x+dx,y+dy) not in cells:continue
    for k in range(10):
     a=(x*10+9,y*10+k) if dx else (x*10+k,y*10+9);bb=(a[0]+dx,a[1]+dy);diff+=q.getpixel(a)!=q.getpixel(bb)
  t['edgeColorDifferentPixels']=diff;k=min(3,245//q.width,180//q.height);p=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);x=15+i%4*280;y=15+i//4*240;bg=Image.new('RGB',p.size,'#4a525b');bg.paste(p,(0,0),p);b.paste(bg,(x,y));d.text((x,y+185),t['title'].split('（')[0],font=f,fill='white')
 b.save(out/'previews/all-22-stitches.png');v['edgeColorPolicy']='Native edge color differences recorded, not art acceptance.';(out/'verification.json').write_text(json.dumps(v,ensure_ascii=False,indent=2),'utf-8')
shutil.copy2(T/'build.py',O/'build-art.py')
(O/'upload.json').write_text(json.dumps(dict(ok=True,appId='app_17hb7jtcyk3',bucket='bucket_aadk5h642i2bg',path='/1880920801896569.zip',**json.loads((T/'bundle-corrected.json').read_text('utf-8'))),indent=2),'utf-8')
