from pathlib import Path
import json,re,yaml,hashlib,math,shutil
from PIL import Image

ROOT=Path(__file__).resolve().parents[3]
OUT=Path(__file__).parent/'dist'; (OUT/'sprites').mkdir(parents=True,exist_ok=True)
def read(p):
 s=p.read_text(encoding='utf-8-sig');a=re.split(r'^--- !u!(\d+) &(-?\d+).*\n',s,flags=re.M)
 return {a[i+1]:(int(a[i]),next(iter(yaml.load(a[i+2],Loader=yaml.CSafeLoader).values()))) for i in range(1,len(a),3)}
assets={}
for p in (ROOT/'Assets').rglob('*.meta'):
 m=re.search(r'^guid: (\w+)',p.read_text(encoding='utf-8-sig',errors='ignore'),re.M)
 if m:assets[m[1]]=p.with_suffix('')
palette=[];sprite_ids={};tile_ids={};tile_palette=[];missing=set();meta_cache={};image_cache={}
def sprite(ref):
 g=ref.get('guid');fid=ref.get('fileID',0);key=f'{g}:{fid}'
 if not g or not fid:return -1
 if key in sprite_ids:return sprite_ids[key]
 p=assets.get(g)
 if p and p.suffix.lower()=='.asset':
  try:
   block=read(p).get(str(fid));d=block[1] if block else {};tex=assets.get(d.get('m_RD',{}).get('texture',{}).get('guid'));r=d['m_Rect'];ppu=d.get('m_PixelsToUnits',16);pivot=d.get('m_Pivot',{'x':.5,'y':.5})
   if tex not in image_cache:image_cache[tex]=Image.open(tex).convert('RGBA')
   im=image_cache[tex];x,y,w,h=[r[k] for k in ['x','y','width','height']];im=im.crop((round(x),round(im.height-y-h),round(x+w),round(im.height-y)));idx=len(palette);url=f'sprites/{idx}.png';im.save(OUT/url);palette.append({'id':key,'src':url,'w':w/ppu,'h':h/ppu,'px':pivot['x'],'py':pivot['y'],'name':d.get('m_Name') or p.stem});sprite_ids[key]=idx;return idx
  except Exception:missing.add(key);sprite_ids[key]=-1;return -1
 if not p or p.suffix.lower() not in ['.png','.jpg','.jpeg','.tga']:missing.add(key);sprite_ids[key]=-1;return -1
 try:
  if p not in meta_cache:meta_cache[p]=yaml.load(p.with_suffix(p.suffix+'.meta').read_text(encoding='utf-8-sig'),Loader=yaml.CSafeLoader)
  if p not in image_cache:image_cache[p]=Image.open(p).convert('RGBA')
  meta=meta_cache[p];t=meta['TextureImporter'];im=image_cache[p];ppu=t.get('spritePixelsToUnits',16);pivot=t.get('spritePivot',{'x':.5,'y':.5});w,h=im.size
  if t.get('spriteMode')==2:
   ss=next((s for s in t.get('spriteSheet',{}).get('sprites',[]) if s.get('internalID')==fid),None)
   if not ss:missing.add(key);return -1
   r=ss['rect'];x,y,w,h=[int(r[k]) for k in ['x','y','width','height']];im=im.crop((x,im.height-y-h,x+w,im.height-y));pivot=ss.get('pivot',pivot)
  idx=len(palette);url=f'sprites/{idx}.png';im.save(OUT/url)
  palette.append({'id':key,'src':url,'w':w/ppu,'h':h/ppu,'px':pivot['x'],'py':pivot['y'],'name':p.stem});sprite_ids[key]=idx;return idx
 except Exception as e:missing.add(key);return -1
def tile(ref):
 key=f"{ref.get('guid')}:{ref.get('fileID')}"
 if key in tile_ids:return tile_ids[key]
 p=assets.get(ref.get('guid'));d={}
 if p and p.suffix=='.asset':
  try:d=next(iter(read(p).values()))[1]
  except Exception:pass
 idx=len(tile_palette);tile_palette.append({'id':key,'path':str(p.relative_to(ROOT)).replace('\\','/') if p else '', 'name':d.get('m_Name','地块'),'sprite':sprite(d.get('m_Sprite',{})),'collider':d.get('m_ColliderType',0)});tile_ids[key]=idx;return idx
def scene(path,frame,source_envelope=None):
 blocks=read(path);gos={k:d for k,(kind,d) in blocks.items() if kind==1};trs={k:d for k,(kind,d) in blocks.items() if kind==4};bygo={str(d['m_GameObject']['fileID']):k for k,d in trs.items()};components={}
 for k,(kind,d) in blocks.items():
  if d.get('m_GameObject'):components.setdefault(str(d['m_GameObject']['fileID']),[]).append((k,kind,d))
 cache={}
 def world(tr):
  if tr in cache:return cache[tr]
  d=trs[tr];p=d.get('m_LocalPosition',{});s=d.get('m_LocalScale',{});q=d.get('m_LocalRotation',{});ang=2*math.atan2(q.get('z',0),q.get('w',1));a,b,c,e=math.cos(ang)*s.get('x',1),math.sin(ang)*s.get('x',1),-math.sin(ang)*s.get('y',1),math.cos(ang)*s.get('y',1);v=(a,b,c,e,p.get('x',0),p.get('y',0));parent=str(d.get('m_Father',{}).get('fileID',0))
  if parent in trs:
   A,B,C,D,X,Y=world(parent);a,b,c,e,x,y=v;v=(A*a+C*b,B*a+D*b,A*c+C*e,B*c+D*e,A*x+C*y+X,B*x+D*y+Y)
  cache[tr]=v;return v
 def active(go):
  if not gos.get(go,{}).get('m_IsActive',1):return False
  tr=bygo.get(go);parent=str(trs.get(tr,{}).get('m_Father',{}).get('fileID',0))
  return active(str(trs[parent]['m_GameObject']['fileID'])) if parent in trs else True
 def point(go,x,y):
  a,b,c,d,tx,ty=world(bygo[go]);return [round(a*x+c*y+tx-frame[0],5),round(frame[1]+frame[3]-(b*x+d*y+ty),5)]
 def rootname(go):
  tr=bygo.get(go);parent=str(trs.get(tr,{}).get('m_Father',{}).get('fileID',0))
  return rootname(str(trs[parent]['m_GameObject']['fileID'])) if parent in trs else gos.get(go,{}).get('m_Name','')
 items=[];layers=[];actor_sprites=[]
 for k,(kind,d) in blocks.items():
  if kind!=1839735485:continue
  go=str(d['m_GameObject']['fileID']);com=components.get(go,[]);renderer=next((v for _,c,v in com if c==483693784),{});collider=next((v for _,c,v in com if c==19719996),{});name=rootname(go);visible=bool(renderer.get('m_Enabled',0)) and active(go);order=renderer.get('m_SortingOrder',0)
  one_way=bool(collider.get('m_UsedByEffector')) or any(g.get('m_Name','').startswith(name+'/spawn-') and any(c.get('m_UsedByEffector') for _,_,c in components.get(gid,[])) for gid,g in gos.items())
  role='collision' if collider.get('m_Enabled') and not one_way else 'terrain' if visible and order>=2 and not one_way and 'secret-wall' not in name else 'reference'
  layers.append({'id':k,'name':name.split('/')[-1],'role':role,'visible':visible,'order':order,'oneWay':one_way})
  refs=d.get('m_TileAssetArray',[]);sprs=d.get('m_TileSpriteArray',[]);anchor=d.get('m_TileAnchor',{'x':.5,'y':.5})
  for cell in d.get('m_Tiles',[]):
   v=cell['second'];ti=v['m_TileIndex'];si=v.get('m_TileSpriteIndex',65535)
   if ti==65535 or ti>=len(refs):continue
   t=tile(refs[ti]['m_Data']);sp=sprite(sprs[si]['m_Data']) if si<len(sprs) else tile_palette[t]['sprite'];pos=cell['first'];cx,cy=point(go,pos['x']+anchor['x'],pos['y']+anchor['y']);w=palette[sp]['w'] if sp>=0 else 1;h=palette[sp]['h'] if sp>=0 else 1;px=palette[sp]['px'] if sp>=0 else .5;py=palette[sp]['py'] if sp>=0 else .5
   items.append({'id':f'{k}:{pos["x"]}:{pos["y"]}:{pos.get("z",0)}','layer':k,'x':round(cx-w*px,5),'y':round(cy-h*(1-py),5),'w':w,'h':h,'tile':t,'sprite':sp,'role':role,'visible':visible,'order':order,'cell':[pos['x'],pos['y'],pos.get('z',0)]})
 # Scene-native static sprites and owned generated protection fragments.
 for k,(kind,d) in blocks.items():
  if kind!=212:continue
  go=str(d['m_GameObject']['fileID'])
  if go not in bygo or not active(go) or not d.get('m_Enabled',1):continue
  name=gos[go].get('m_Name','');sp=sprite(d.get('m_Sprite',{}));cx,cy=point(go,0,0);a,b,c,e,_,_=world(bygo[go]);scaleX=math.hypot(a,b);scaleY=math.hypot(c,e)
  sz=d.get('m_Size',{});w=sz.get('x',1)*scaleX if d.get('m_DrawMode',0) else (palette[sp]['w'] if sp>=0 else 1)*scaleX;h=sz.get('y',1)*scaleY if d.get('m_DrawMode',0) else (palette[sp]['h'] if sp>=0 else 1)*scaleY
  generated=rootname(go).startswith('__V6') or rootname(go).startswith('__WindwardProtection') or any(v.get('roomId') and 'kind' in v for _,_,v in components.get(go,[]))
  if sp<0 and not generated:continue
  role='protection' if generated and 'RetainedVisual' not in name else 'terrain' if generated else 'reference'
  items.append({'id':'object:'+k,'layer':'generated' if generated else 'actors','x':cx-w/2,'y':cy-h/2,'w':w,'h':h,'tile':-1,'sprite':sp,'role':role,'visible':True,'order':d.get('m_SortingOrder',3),'object':go,'name':name})
 return {'items':items,'layers':layers,'fingerprint':hashlib.sha256(path.read_bytes()).hexdigest(),'path':str(path.relative_to(ROOT)).replace('\\','/')}

targets=json.loads((ROOT/'docs/implementation/evidence/integer-grid-v6-20261102/migration-targets.json').read_text(encoding='utf-8'));rooms=[]
for theme in targets:
 for row in theme['rooms']:
  o=row.get('original');frame=row['outer'];name=row['name'];rp=o['path'] if o else row['assetPath'];roomasset=read(ROOT/rp);rd=next(v for k,v in roomasset.values() if k==114)
  scene_path=o['scene'] if o else str(Path(rp).parent/'Content.unity').replace('\\','/');current=scene(ROOT/scene_path,frame,row.get('sourceEnvelope'))
  # Align the original comparison through the explicitly declared rigid translation.
  if o:
   dx,dy=row['translation'];orig_frame=[frame[0]-dx,frame[1]-dy,frame[2],frame[3]];original=scene(ROOT/o['baseline']/scene_path,orig_frame,row.get('sourceEnvelope'))
  else:original={'items':[],'layers':[],'path':None,'fingerprint':None}
  preview=json.loads((ROOT/f'docs/implementation/evidence/integer-grid-v6-20261102/previews/{name}.json').read_text(encoding='utf-8'));dest=f'previews/{name}.png';(OUT/'previews').mkdir(exist_ok=True);shutil.copy2(ROOT/preview['path'],OUT/dest)
  actors=[]
  for i,a in enumerate(row.get('sourceEnvelope',{}).get('actors',[])):
   x,y,w,h=a['rect'];dx,dy=row['translation'];actors.append({'id':f'actor:{i}','name':a['name'],'hazard':a['hazard'],'x':x+dx-frame[0],'y':frame[1]+frame[3]-y-dy-h,'w':w,'h':h})
  ports=[{'key':p['key'],'side':p['side'],'x':p['anchor'][0]-frame[0],'y':frame[1]+frame[3]-p['anchor'][1],'count':p['count']} for p in row['ports']]
  dx,dy=row.get('translation',[0,0]);originalPorts=[{'key':p['key'],'side':p['side'],'x':p['anchor'][0]+dx-frame[0],'y':frame[1]+frame[3]-p['anchor'][1]-dy,'count':p['count']} for p in o['ports']] if o else []
  rooms.append({'id':row['id'],'name':name,'title':rd.get('_authoringTitle') or name,'theme':theme['theme'],'size':row['size'],'frame':frame,'scene':scene_path,'roomAsset':rp,'original':original,'current':current,'actors':actors,'ports':ports,'originalPorts':originalPorts,'preview':dest,'translation':row.get('translation',[0,0])})
  print(name,len(original['items']),len(current['items']),flush=True)
data={'schema':'windward-terrain-source/v1','revision':'integer-grid-v6-20261102','coordinates':'room-local, top-left, x right/y down; 1 unit=1 Unity unit','rooms':rooms,'sprites':palette,'tiles':tile_palette,'missingSprites':sorted(missing)}
from camera_audit import enrich
enrich(data)
from upgrade_editing_data import enrich_editing
enrich_editing(data)
(OUT/'rooms.json').write_text(json.dumps(data,ensure_ascii=False,separators=(',',':')),encoding='utf-8');print('DONE',len(rooms),'rooms',len(palette),'sprites',len(tile_palette),'tiles','missing',len(missing))
