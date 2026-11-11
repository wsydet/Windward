"""Resolve original room presentation without modifying source or existing formal assets."""
from pathlib import Path
import json, re, hashlib, shutil
ROOT=Path(__file__).resolve().parents[1]; OLD=Path('C:/Users/wuyu/My/Mountain'); DATA=ROOT/'Migration/Mountain'
ns={'__file__':str(ROOT/'Tools/Resolve-WindwardCameraCheckpoints.py')}
exec((ROOT/'Tools/Resolve-WindwardCameraCheckpoints.py').read_text(encoding='utf-8').split('records=[];counts={}')[0],ns)
def read(name):return json.loads((DATA/name).read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
guidpaths={}; existing={}
for base,index in ((OLD,guidpaths),(ROOT,existing)):
 for meta in (base/'Assets').rglob('*.meta'):
  m=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig',errors='replace'),re.M)
  if m:index[m[1]]=meta.with_suffix('')
plan={'levels':[],'cameraChecks':[],'embeddedSprite':{},'assets':[]}
def stage(guid):
 src=guidpaths[guid];target=existing.get(guid)
 if target:assert sha(src)==sha(target),str(target)
 else:
  target=ROOT/'Assets/GameResource/Windward/Art/SourcePreserved/Mountain'/src.relative_to(OLD/'Assets');target.parent.mkdir(parents=True,exist_ok=True)
  if target.exists():assert sha(src)==sha(target)
  else:shutil.copyfile(src,target)
  meta=Path(str(target)+'.meta')
  if not meta.exists():shutil.copyfile(str(src)+'.meta',meta)
  existing[guid]=target
 path=target.relative_to(ROOT).as_posix();plan['assets'].append({'path':path,'source':src.relative_to(OLD).as_posix(),'sha256':sha(src),'guid':guid});return path
regions=read('camera-checkpoint-regions.json');confiners=read('confiner-entry-exit.json')
for entry in regions['sources']+confiners['sources']:assert sha(OLD/entry['path'])==entry['sha256'],entry['path']
for level,path in ns['scenes'].items():
 root=ns['Context'](path,level);contexts={c.key:c for c in ns['walk'](root)}
 entry={'id':level}
 for c in contexts.values():
  for ident,b in c.blocks.items():
   if b['stripped'] or b['type'] not in (20,82,212,114):continue
   raw=ns['parsed'](b)
   if b['type']==114:
    if 'm_DefaultBlend' in raw:entry['blend']=c.obj(ident)[2]['m_DefaultBlend']
    continue
   try:o=c.obj(ident);d=o[2];go=c.ref(d['m_GameObject']);name=go[2]['m_Name']
   except (ValueError,KeyError):continue
   if b['type']==20:entry['clearColor']=d['m_BackGroundColor']
   if b['type']==82 and name=='Bgm':entry['bgm']={'path':stage(d['m_audioClip']['guid']),'volume':d['m_Volume'],'loop':bool(d['Loop']),'source':o[3]}
   if b['type']==212 and name=='bg1.5':
    chain=ns['chain'](ns['transform'](go));assert len(chain)==2
    entry['background']={'path':stage(d['m_Sprite']['guid']),'fileId':str(d['m_Sprite']['fileID']),'position':chain[-1][2]['m_LocalPosition'],'scale':chain[-1][2]['m_LocalScale'],'color':d['m_Color'],'order':d['m_SortingOrder'],'drawMode':d['m_DrawMode'],'size':d['m_Size'],'source':o[3]}
 plan['levels'].append(entry)
 for r in [r for r in regions['regions'] if r['kind']=='camera' and r['levelId']==level]:
  cam=r['camera']; key=cam['transformChain'][-1]['context']+'/vcam-'+cam['source']['fileID']
  conf=next((c for c in confiners['confiners'] if r['id'] in c['linkedCameraChecks']),None)
  body=None
  if r['configuration']['isFollow']:
   owner=contexts[r['id'].split('/camera-')[0]]
   body=next(owner.obj(i)[2] for i,b in owner.blocks.items() if not b['stripped'] and b['type']==114 and 'm_ScreenX' in ns['parsed'](b))
  plan['cameraChecks'].append({'id':r['id'],'levelId':level,'key':key,'active':r['activeInHierarchy'] and r['scriptEnabled'],'follow':bool(r['configuration']['isFollow']),'position':cam['worldPosition'],'lens':cam['configuration']['m_Lens'],'boxes':r['colliders'],'body':body,'confiner':conf['boundary']['worldPaths'] if conf else None})
blocks=ns['document'](ns['scenes']['summit']);sprite=ns['parsed'](blocks[1124555655]);tile=ns['parsed'](blocks[106383120])
assert sprite['m_RD']['texture']['fileID']==0 and tile['m_Sprite']['fileID']==1124555655
plan['embeddedSprite']={'source':'Assets/Level/Level-Top.unity','sourceHash':sha(OLD/ns['scenes']['summit']),'spriteFileId':'1124555655','texture':None,'tile':tile,'cells':read('s4-formal-assembly-plan.json')['unresolvedVisualCells'],'decision':'Preserve exact native Sprite with null source texture; do not invent replacement art.'}
out=ROOT/'Assets/GameResource/Windward/Art/SourcePreserved/Mountain/EmbeddedTopSprite.asset'
if not out.exists():out.write_text('%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!213 &21300000\n'+blocks[1124555655]['raw'].lstrip('\r\n'),encoding='utf-8')
plan['embeddedSprite']['path']=out.relative_to(ROOT).as_posix()
plan['sourceHashes']=[{'path':p,'sha256':h} for p,h in sorted(ns['HASHES'].items())]
(DATA/'s4-presentation-plan.json').write_text(json.dumps(plan,ensure_ascii=False,indent=2),encoding='utf-8')
print('levels',len(plan['levels']),'checks',len(plan['cameraChecks']),'active',sum(r['active'] for r in plan['cameraChecks']),'assets',len(plan['assets']),'embeddedCells',len(plan['embeddedSprite']['cells']))
