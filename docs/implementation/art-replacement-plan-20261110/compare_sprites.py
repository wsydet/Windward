import pathlib,json,re,hashlib,collections
from PIL import Image
O=pathlib.Path('docs/implementation/art-replacement-plan-20261110'); sprites=json.loads((O/'sprites.json').read_text()); uses=json.loads((O/'old-tile-cell-uses.json').read_text()); images={}
def crop(s):
 p=s['texturePath']
 if p not in images:images[p]=Image.open(p).convert('RGBA')
 im=images[p];uv=s['uv'];w,h=im.size
 box=(round(min(v['x'] for v in uv)*w),round((1-max(v['y'] for v in uv))*h),round(max(v['x'] for v in uv)*w),round((1-min(v['y'] for v in uv))*h))
 return im.crop(box),box
def hsh(im):return str(im.size)+hashlib.sha256(im.tobytes()).hexdigest()
new=[s for s in sprites if '/ArtAtlases/' in s['path']]; exact=collections.defaultdict(list);trim=collections.defaultdict(list)
for s in new:
 im,b=crop(s);s['uvPixelBoxTopLeft']=b;exact[hsh(im)].append(s);bb=im.getbbox()
 if bb:trim[hsh(im.crop(bb))].append(s)
lookup={(s['guid'],s['fileID']):s for s in sprites};mapping={}
for s in sprites:
 if '/ArtAtlases/' in s['path']:continue
 im,b=crop(s); bb=im.getbbox();e=exact.get(hsh(im),[]);t=trim.get(hsh(im.crop(bb)),[]) if bb else []
 mapping[(s['guid'],s['fileID'])]={'source':s,'sourceUVPixelBoxTopLeft':b,'exactPixelMatches':[x for x in e],'trimmedPixelMatches':[x for x in t] if not e else [],'transparent':bb is None}
rows=[]
for tile,us in __import__('itertools').groupby(sorted(uses,key=lambda x:x['tile']),key=lambda x:x['tile']):
 us=list(us);text=pathlib.Path('\\\\?\\'+str(pathlib.Path(tile).resolve())).read_text(encoding='utf-8-sig');refs=list(dict.fromkeys((g,int(f)) for f,g in re.findall(r'(?:_fallback|sprite|m_Sprite): \{fileID: (-?\d+), guid: ([0-9a-f]{32})',text)))
 src=[mapping[k] for k in refs if k in mapping]; missing=[k for k in refs if k not in lookup]
 row={'tile':tile,'cellCount':len(us),'scenes':sorted({u['scene'] for u in us}),'oldTextures':sorted({t for u in us for t in u['oldTextures']}),'kind':'EmberTerrainTile' if '_physics:' in text else 'UnityTile','physics':re.search(r'(?:_physics|m_ColliderType): (\d+)',text).group(1) if re.search(r'(?:_physics|m_ColliderType): (\d+)',text) else None,'spriteMappings':src,'missingSpriteIds':missing,'allNonTransparentSpritesHaveExactMatch':bool(src) and all(x['exactPixelMatches'] or x['transparent'] for x in src)}
 rows.append(row)
(O/'tile-replacement-analysis.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print('tile assets',len(rows),'exact all',sum(x['allNonTransparentSpritesHaveExactMatch'] for x in rows))
for t in sorted({t for u in uses for t in u['oldTextures']}):
 rs=[r for r in rows if t in r['oldTextures']]; sm={ (m['source']['guid'],m['source']['fileID']):m for r in rs for m in r['spriteMappings'] if m['source']['path']==t}; print(pathlib.Path(t).name,'cells',sum(r['cellCount'] for r in rs),'tiles',len(rs),'sprites',len(sm),'exact',sum(bool(m['exactPixelMatches']) for m in sm.values()),'trim',sum(bool(m['trimmedPixelMatches']) for m in sm.values()))
m=[r for r in rows if any(u['scene'].endswith('/MushroomForest_Content.unity') and u['tilemapFileId']=='1342616013' and u['tile']==r['tile'] for u in uses)]
print('MUSHROOM MAIN',len(m))
for r in m:
 c=sum(u['scene'].endswith('/MushroomForest_Content.unity') and u['tilemapFileId']=='1342616013' and u['tile']==r['tile'] for u in uses);print(pathlib.Path(r['tile']).name,c,'sprites',len(r['spriteMappings']),'exact',sum(bool(s['exactPixelMatches']) for s in r['spriteMappings']),'trim',sum(bool(s['trimmedPixelMatches']) for s in r['spriteMappings']))
