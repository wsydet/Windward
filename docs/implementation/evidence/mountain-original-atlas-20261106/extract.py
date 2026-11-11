from pathlib import Path
import json,hashlib,math,collections
import numpy as np
from PIL import Image
R=Path.cwd();OLD=R.parent/'Mountain';E=R/'docs/implementation/evidence/mountain-original-atlas-20261106'
read=lambda p:json.loads(Path(p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
visual=read(R/'Migration/Mountain/visual-source-catalog.json');catalog=read(R/'Migration/Mountain/tilemap-instance-catalog.json');rooms=read(R/'Migration/Mountain/room-reconstruction-catalog.json')
sources={};missing=[];skipped=[];used={};dims={}
for cat in [visual,catalog,rooms,read(R/'Migration/Mountain/camera-checkpoint-regions.json')]:
 for s in cat['sources']:
  assert sources.setdefault(s['path'],s['sha256'].lower())==s['sha256'].lower()
fallback={};unavailable=[]
for p,h in sources.items():
 if not (OLD/p).exists() and p.startswith('Library/PackageCache/'):
  matches=[q for q in (R/'Library/PackageCache').glob('com.unity.2d.sprite*/Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/'+Path(p).name) if sha(q)==h]
  if not matches and p.endswith('.meta'):
   unavailable.append(p);continue
  assert len(matches)==1,(p,matches);fallback[p]=matches[0]
 assert sha(fallback.get(p,OLD/p))==h,p
print('verified source files',len(sources),flush=True)
def verify(p):
 if p not in used:used[p]=sha(fallback.get(p,OLD/p));assert p not in sources or used[p]==sources[p],p
 return fallback.get(p,OLD/p)
sprites={(s['sourceGuid'],str(s['sourceFileID'])):s for s in visual['spriteMappings']}
for ext in visual['externalPackageResources']:
 for fid,sl in ext['slices'].items():sprites[(ext['sourceGuid'],fid)]={'source':ext['source'],'slice':sl,'pixelsPerUnit':256}
align={0:(.5,.5),1:(0,1),2:(.5,1),3:(1,1),4:(0,.5),5:(1,.5),6:(0,0),7:(.5,0),8:(1,0)}
def geom(ref,matrix,color,ident,flip=(False,False),size=None):
 s=sprites.get((ref.get('guid'),str(ref.get('fileID'))))
 if not ref.get('fileID'):return None
 if not s or not s.get('slice'):
  missing.append({'id':ident,'sprite':ref,'status':s.get('status') if s else 'unmapped'});return None
 p=verify(s['source']);meta=s['source']+'.meta'
 if (OLD/meta).exists():verify(meta)
 if str(p) not in dims:dims[str(p)]=Image.open(p).size
 iw,ih=dims[str(p)];sl=s['slice'];rc=sl['rect'];x,y,w,h=[rc[k] for k in ['x','y','width','height']]
 pivot=tuple(sl['pivot'][k] for k in 'xy') if sl['alignment']==9 else align[sl['alignment']]
 ppu=s['pixelsPerUnit'];sw,sh=size or (w/ppu,h/ppu)
 px,py=pivot[0]*sw,pivot[1]*sh
 local=np.array([[-px,sh-py,0,1],[sw-px,sh-py,0,1],[-px,-py,0,1],[sw-px,-py,0,1]],float)
 if flip[0]:local[:,0]*=-1
 if flip[1]:local[:,1]*=-1
 vs=(local@np.array(matrix).T)[:,:3].tolist()
 return dict(texture=str(p),uv=[[x/iw,(y+h)/ih],[(x+w)/iw,(y+h)/ih],[x/iw,y/ih],[(x+w)/iw,y/ih]],vertices=vs,color=color,sprite=sl['name'],sourceSprite=ref,id=ident)
out={lv:{'maps':[],'sprites':[]} for lv in ['prologue','forest','summit']}
for ref in catalog['maps']:
 assert sha(R/ref['path'])==ref['sha256']
 m=read(R/ref['path']);cfg=m['effectiveConfiguration'];ren=m['renderers'][0]['configuration'] if m['renderers'] else {'m_Enabled':0,'m_SortingOrder':0}
 assert ren.get('m_SortingLayerID',0)==0
 nm=dict(id=m['id'],name=m['name'],active=m['activeInHierarchy'],enabled=bool(ren['m_Enabled']),order=ren['m_SortingOrder'],cells=[])
 for cell in m['cells']:
  idx=cell['indices'];si=idx['m_TileSpriteIndex']
  if si==65535:continue
  sp=cfg['m_TileSpriteArray'][si]['m_Data'];cm=cfg['m_TileMatrixArray'][idx['m_TileMatrixIndex']]['m_Data']
  mat=np.array([[float(cm[f'e{i}{j}']) for j in range(4)] for i in range(4)])
  world=np.array(m['worldMatrix'])@mat;world[:3,3]+=np.array([cell['worldAnchor'][k] for k in 'xyz'])-np.array(m['worldMatrix'])[:3,3]
  col=cfg['m_TileColorArray'][idx['m_TileColorIndex']]['m_Data'];color=[float(col[k])*float(cfg['m_Color'][k]) for k in 'rgba']
  g=geom(sp,world,color,m['id']+':'+','.join(map(str,cell['cell'])))
  if g:g['cell']=cell['cell'];nm['cells'].append(g)
 out[m['levelId']]['maps'].append(nm)
print('tile geometry extracted',sum(len(m['cells']) for d in out.values() for m in d['maps']),flush=True)
# Reuse only the read-only resolver definitions, not its exporting entry point.
ns={'__file__':str(E/'resolver-definitions.py')}
exec((E/'resolver-definitions.py').read_text(encoding='utf-8').split('\nvisual_path=')[0],ns)
def fast_transform(go):
 c,_,d,_=go
 return next(c.ref(q['component']) for q in d['m_Component'] if c.blocks[q['component']['fileID']]['type'] in (4,224))
for lv,path in ns['SCENES'].items():
 root=ns['Context'](path,lv)
 for c in ns['walk'](root):
  for ident,b in c.blocks.items():
   if b['stripped'] or b['type']!=212:continue
   obj=c.obj(ident)
   if obj is None:continue
   d=obj[2];go=c.ref(d['m_GameObject'])
   if go is None:continue
   matrix,active,proof=ns['pose'](fast_transform(go));name='/'.join(q['name'] for q in proof);sid=c.key+'/sprite-'+str(ident)
   assert d.get('m_SortingLayerID',0)==0,(sid,d.get('m_SortingLayerID'))
   size=None
   if d.get('m_DrawMode',0):
    size=(d['m_Size']['x'],d['m_Size']['y']);skipped.append(dict(id=sid,name=name,drawMode=d['m_DrawMode'],note='non-simple renderer size recorded; see render audit'))
   g=geom(d['m_Sprite'],matrix,[float(d['m_Color'][k]) for k in 'rgba'],sid,(d.get('m_FlipX'),d.get('m_FlipY')),size)
   if g:
    g.update(active=active,enabled=bool(d['m_Enabled']),order=d['m_SortingOrder'],name=name,context=c.key,source=obj[3],drawMode=d.get('m_DrawMode',0))
    out[lv]['sprites'].append(g)
 print(lv,'sprites',len(out[lv]['sprites']),flush=True)
for p,h in ns['HASHES'].items():used[p]=h;assert p not in sources or sources[p]==h,p
for lv,d in out.items():(E/(lv+'-source-geometry.json')).write_text(json.dumps(d,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
audit=dict(sourceRoot=str(OLD),identicalPackageFallback={k:str(v) for k,v in fallback.items()},unavailableHistoricalPackageMeta=unavailable,historicalSourceFilesVerified=len(sources)-len(unavailable),sourceFiles={**sources,**used},missing=missing,nonSimpleSprites=skipped,counts={lv:dict(maps=len(d['maps']),cells=sum(len(m['cells']) for m in d['maps']),sprites=len(d['sprites'])) for lv,d in out.items()})
(E/'source-audit.json').write_text(json.dumps(audit,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'counts':audit['counts'],'missing':missing,'nonSimpleSprites':skipped},ensure_ascii=False),flush=True)

