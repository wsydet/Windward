from pathlib import Path
import json,yaml,csv,hashlib,shutil
from PIL import Image,ImageDraw,ImageFont
R=Path.cwd();O=R/'docs/implementation/evidence/remaining-four-terrain-29-v1-20261104';T=R/'.utmp/remaining-four-terrain-20261104';registered={r['sprite']:r for r in csv.DictReader((R/'docs/implementation/evidence/terrain-inventory-20261104/registered-187.csv').open(encoding='utf-8-sig'))};font=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',14);reports=[]
for id in ['grey-earth-29','cool-forest-rock-29','purple-summit-29']:
 out=O/id;m=json.loads((out/'manifest.json').read_text('utf-8'));c=json.loads((out/'catalog.json').read_text('utf-8'));p=R/m['sourceTexture'];meta=yaml.safe_load(Path(str(p)+'.meta').read_text('utf-8-sig'));source=Image.open(p).convert('RGBA');m['sourceSlices']=meta['TextureImporter']['spriteSheet']['sprites'];byname={s['name']:s for s in m['sourceSlices']};m['sourceTextureSha256']=hashlib.sha256(p.read_bytes()).hexdigest();m['sourceMetaSha256']=hashlib.sha256(Path(str(p)+'.meta').read_bytes()).hexdigest();native=0
 for row in m['entries']:
  row['oldTileIndex']=int(registered[row['sourceSprite']]['tileIndex']) if row['sourceSprite'] in registered else None
  if row['sourceSprite']:
   r=byname[row['sourceSprite']]['rect'];x,y,w,h=[int(r[k]) for k in ['x','y','width','height']];original=source.crop((x,source.height-y-h,x+w,source.height-y));q=Image.open(out/row['file']).convert('RGBA');assert q.tobytes()==original.tobytes();native+=1
  row['rgbaSha256']=hashlib.sha256(Image.open(out/row['file']).convert('RGBA').tobytes()).hexdigest()
 for s in m['sourceSlices']:s['oldTileIndex']=int(registered[s['name']]['tileIndex']) if s['name'] in registered else None
 atlas=Image.new('RGBA',(40,40))
 for i,s in enumerate(m['slots'][:16]):atlas.paste(Image.open(out/s['file']),(i%4*10,i//4*10))
 atlas.save(out/'base16-40x40.png');(out/'manifest.json').write_text(json.dumps(m,ensure_ascii=False,indent=2),'utf-8')
 with (out/'source-to-candidate.csv').open('w',encoding='utf-8-sig',newline='') as f:
  fields=list(dict.fromkeys(k for row in m['entries'] for k in row));writer=csv.DictWriter(f,fieldnames=fields);writer.writeheader();writer.writerows(m['entries'])
 v=json.loads((out/'verification.json').read_text('utf-8'));b=Image.new('RGB',(1120,6*240),'#1b2228');d=ImageDraw.Draw(b)
 for i,t in enumerate(v['tests']):
  q=Image.open(out/t['file']).convert('RGBA');cells={(c['x'],c['y']) for c in t['cells']};diff=0
  for x,y in cells:
   for dx,dy in [(1,0),(0,1)]:
    if (x+dx,y+dy) not in cells:continue
    for k in range(10):
     a=(x*10+9,y*10+k) if dx else (x*10+k,y*10+9);bb=(a[0]+dx,a[1]+dy);diff+=q.getpixel(a)!=q.getpixel(bb)
  t['edgeColorDifferentPixels']=diff;k=min(3,245//q.width,180//q.height);p=q.resize((q.width*k,q.height*k),Image.Resampling.NEAREST);x=15+i%4*280;y=15+i//4*240;bg=Image.new('RGB',p.size,'#4a525b');bg.paste(p,(0,0),p);b.paste(bg,(x,y));d.text((x,y+185),t['title'].split('（')[0],font=font,fill='white')
 b.save(out/'previews/all-22-stitches.png');v['sourceCandidatePixelsUnchanged']=native;v['edgeColorPolicy']='Original edge color differences are diagnostic; this does not claim all seams match or art acceptance.';(out/'verification.json').write_text(json.dumps(v,ensure_ascii=False,indent=2),'utf-8');reports.append(dict(suite=id,sourcePixelEqual=native))
shutil.copy2(T/'build.py',O/'build-art.py');(O/'upload.json').write_text(json.dumps(dict(ok=True,appId='app_17hb7jtcyk3',bucket='bucket_aadk5h642i2bg',path='/1880921853504633.zip',**json.loads((T/'bundle.json').read_text('utf-8'))),indent=2),'utf-8');print(reports)
