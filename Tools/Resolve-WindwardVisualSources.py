"""Three-level serialized visual dependency/subresource audit. Mountain is read-only.
No Unity import, no copied controllers, no generated world/collision geometry.
"""
import bisect, hashlib, json, re, struct
from collections import Counter, defaultdict
from pathlib import Path
import yaml

ROOT=Path(__file__).resolve().parents[1]
SOURCE=Path('C:/Users/wuyu/My/Mountain')
OUT=ROOT/'Migration/Mountain'
HEAD=re.compile(r'^--- !u!(\d+) &(-?\d+)( stripped)?\r?$',re.M)
REF=re.compile(r'\{fileID: (-?\d+), guid: ([a-f0-9]{32}), type: (\d+)\}')
SERIAL={'.unity','.prefab','.asset','.controller','.overrideController','.anim','.mat'}
IMAGE={'.png','.jpg','.jpeg','.tga','.psd'}
SCENES={'prologue':'Assets/Level/Level-Prologue.unity','forest':'Assets/Level/Level-Forest/Level-Forest.unity','summit':'Assets/Level/Level-Top.unity'}
hashes={}; guids={}; cache={}; references={}
def sha(data): return hashlib.sha256(data).hexdigest()
def read(path):
    data=(SOURCE/path).read_bytes(); h=sha(data)
    assert path not in hashes or hashes[path]==h, 'Source changed: '+path
    hashes[path]=h; return data
def txt(path):
    if path not in cache: cache[path]=read(path).decode('utf-8-sig',errors='replace')
    return cache[path]
def parse(raw): return next(iter(yaml.load(raw,Loader=yaml.CSafeLoader).values()))
def blocks(path):
    raw=txt(path); heads=list(HEAD.finditer(raw)); line=1; last=0
    for n,h in enumerate(heads):
        line+=raw.count('\n',last,h.start()); last=h.start()
        yield int(h[1]),h[2],line,bool(h[3]),raw[h.end():heads[n+1].start() if n+1<len(heads) else len(raw)]
def refs(path):
    if path in references: return references[path]
    result=[]
    for kind,ident,line,stripped,body in blocks(path):
        offset=line; previous=0
        for m in REF.finditer(body):
            offset+=body.count('\n',previous,m.start());previous=m.start()
            context=body[max(0,body.rfind('\n',0,m.start()-1)-180):m.end()]
            prop=re.findall(r'propertyPath: ([^\r\n]+)',context)
            field=body[body.rfind('\n',0,m.start())+1:m.start()].strip().rstrip(':').strip()
            result.append({'source':path,'componentType':kind,'componentFileID':ident,'line':offset,'field':prop[-1] if prop else field,
                'targetGuid':m[2],'targetFileID':m[1],'targetPath':guids.get(m[2]),'referenceKind':'prefab-override-or-source' if kind==1001 else 'serialized-field'})
    references[path]=result;return result
def stage(path, suffix=''):
    data=read(path); dest=OUT/'Sources'/path
    if suffix:dest=Path(str(dest)+suffix)
    dest.parent.mkdir(parents=True,exist_ok=True)
    if dest.exists(): assert sha(dest.read_bytes())==sha(data),'Preserve divergent target: '+str(dest)
    else:dest.write_bytes(data)
    return {'source':path,'sha256':sha(data),'stagedPath':dest.relative_to(ROOT).as_posix(),'bytes':len(data)}
for meta in sorted((SOURCE/'Assets').rglob('*.meta')):
    match=re.search(r'^guid: (\w+)',meta.read_text(encoding='utf-8-sig'),re.M)
    if match:
        assert match[1] not in guids,'Duplicate GUID'
        guids[match[1]]=meta.relative_to(SOURCE).as_posix()[:-5]
reverse={p:g for g,p in guids.items()}
closures={}
for level,scene in SCENES.items():
    seen=set(); pending=[scene]
    while pending:
        path=pending.pop()
        if path in seen:continue
        seen.add(path)
        if (SOURCE/(path+'.meta')).exists():read(path+'.meta')
        for r in refs(path):
            target=r['targetPath']
            if target and Path(target).suffix in SERIAL and target not in seen:pending.append(target)
    closures[level]=seen
paths=sorted(set().union(*closures.values()))
allrefs=[r for p in paths for r in refs(p)]
image_refs=[r for r in allrefs if r['targetPath'] and Path(r['targetPath']).suffix.lower() in IMAGE]
images=sorted({r['targetPath'] for r in image_refs})
levels_for=lambda p:[k for k,v in closures.items() if p in v]

renderers=[];tilemaps=[];tiles=[];overrides=[]
for path in paths:
    units=list(blocks(path))
    names={ident:parse(body).get('m_Name') for kind,ident,line,stripped,body in units if kind==1 and not stripped}
    for kind,ident,line,stripped,body in units:
        if stripped:continue
        evidence={'source':path,'fileID':ident,'line':line,'levelSourceClosures':levels_for(path)}
        if kind in (212,483693784):
            d=parse(body)
            fields={k:v for k,v in d.items() if k in ('m_GameObject','m_Enabled','m_Sprite','m_Color','m_FlipX','m_FlipY','m_DrawMode','m_Size','m_SortingLayerID','m_SortingOrder','m_Materials','m_Mode','m_SortOrder')}
            renderers.append(dict(evidence,type=kind,name=names.get(str(d.get('m_GameObject',{}).get('fileID'))),configuration=fields))
        elif kind==1839735485:
            d=parse(body)
            tilemaps.append(dict(evidence,name=names.get(str(d.get('m_GameObject',{}).get('fileID'))),declaredCellCount=len(d.get('m_Tiles',[])),
                configuration={k:v for k,v in d.items() if k not in ('m_Tiles','m_TileColorArray','m_TileMatrixArray','m_AnimationFrameRate')},
                note='Source declaration only; scene prefab array overrides not applied; cells are not world geometry'))
        elif kind==1001 and ('m_TileAssetArray' in body or 'm_TileSpriteArray' in body or 'm_Sprite' in body):
            d=parse(body)
            mods=[m for m in d.get('m_Modification',{}).get('m_Modifications',[]) if any(s in m.get('propertyPath','') for s in ('m_TileAssetArray','m_TileSpriteArray','m_Sprite','m_Sorting','m_Color'))]
            overrides.append(dict(evidence,sourcePrefab=d.get('m_SourcePrefab'),modifications=mods))
        elif kind==114 and path.endswith('.asset'):
            d=parse(body)
            if 'm_Sprite' in d or 'm_TilingRules' in d or 'm_DefaultSprite' in d:
                staged=stage(path,'.source-yaml.txt'); meta=stage(path+'.meta','.source-meta.txt')
                tiles.append(dict(evidence,sourceGuid=reverse[path],configuration=d,kind='rule-tile' if 'm_TilingRules' in d else 'tile',stagedEvidence=staged,metaEvidence=meta,
                    targetPath=None,decision='Rebuild via new-project tile tooling; old YAML retained only as evidence'))

texture_records=[]; mappings=[]
for path in images:
    data=read(path);meta_path=path+'.meta';meta=yaml.load(read(meta_path),Loader=yaml.CSafeLoader)
    importer=meta.get('TextureImporter',{})
    width,height=struct.unpack('>II',data[16:24]) if data.startswith(b'\x89PNG\r\n\x1a\n') else (None,None)
    sheet=importer.get('spriteSheet',{});sprites=sheet.get('sprites',[])
    byid={};names=sheet.get('nameFileIdTable',{}) or {}
    for s in sprites:
        ids=set()
        if s.get('internalID'):ids.add(int(s['internalID']))
        if s.get('name') in names:ids.add(int(names[s['name']]))
        for entry in importer.get('internalIDToNameTable',[]):
            if entry.get('second')==s.get('name'):
                ids.update(int(v) for k,v in entry.get('first',{}).items() if str(k)=='213')
        for i in ids:
            assert i not in byid or byid[i]==s,'Ambiguous Sprite fileID'
            byid[i]=s
    uses=[r for r in image_refs if r['targetPath']==path]
    roles=[]
    if any(r['source'] in {t['source'] for t in tiles} or 'TileSpriteArray' in r['field'] or r['componentType']==1839735485 for r in uses): roles.append('tile-source-or-cache')
    if any(r['componentType']==212 for r in uses):roles.append('sprite-renderer-source')
    if any(r['source'].endswith('.anim') for r in uses):roles.append('animation-source')
    if Path(path).name in ('bg1.5.png','bg2-3.png','bg3-1.png'):roles.append('documented-background')
    texture_records.append(dict(stage(path),sourceGuid=meta['guid'],metaEvidence=stage(meta_path,'.source-meta.txt'),width=width,height=height,sourceRoles=roles,
        referencedByLevels=sorted({k for r in uses for k in levels_for(r['source'])}),sourceSliceCount=len(sprites),importerEvidence=importer,
        targetPath=None,decision='Source bytes staged; new GUID/slicing/binding not assigned in this static pass'))
    for fileid in sorted({int(r['targetFileID']) for r in uses}):
        used=[r for r in uses if int(r['targetFileID'])==fileid]
        value=byid.get(fileid);status='unresolved-source-subresource';reason='Referenced fileID absent from source meta; do not invent a slice'
        if value:
            status='resolved-multiple-sprite';reason='internalID/nameFileIdTable/internalIDToNameTable mapped to explicit slice'
        elif fileid==21300000 and importer.get('spriteMode')==1 and width is not None:
            value={'name':Path(path).stem,'rect':{'x':0,'y':0,'width':width,'height':height},'alignment':importer.get('alignment'),'pivot':importer.get('spritePivot'),'border':importer.get('spriteBorder')}
            status='resolved-single-sprite';reason='Single Sprite mode and conventional Sprite main fileID; runtime import still unverified'
        elif fileid==2800000:
            status='texture-reference';reason='Texture2D main object, not a Sprite slice'
        if value:
            rect=value['rect']
            assert rect['width']>0 and rect['height']>0 and rect['x']>=0 and rect['y']>=0
            if width is not None:assert rect['x']+rect['width']<=width and rect['y']+rect['height']<=height,(path,fileid,'Slice out of bounds')
        mappings.append({'source':path,'sourceGuid':meta['guid'],'sourceFileID':str(fileid),'status':status,'reason':reason,'slice':value,'pixelsPerUnit':importer.get('spritePixelsToUnits'),
            'targetGuid':None,'targetFileID':None,'references':used,'playerResliceScope':path.startswith('Assets/Art/temp/')})

unresolved=[m for m in mappings if m['status']=='unresolved-source-subresource']
tile_paths={t['source'] for t in tiles}
tile_refs=[r for r in allrefs if r['targetPath'] in tile_paths]
tile_identities={(t['source'],t['fileID']) for t in tiles}
assert all((r['targetPath'],r['targetFileID']) in tile_identities for r in tile_refs),'Tile source sub-fileID mismatch'
missing_visual=[]
for r in allrefs:
    if r['targetPath'] is None and ('Sprite' in r['field'] or 'TileAssetArray' in r['field'] or 'TileSpriteArray' in r['field']):missing_visual.append(r)
external_resources=[]
# Verified package-owned Square: resolve provenance without copying old Library/PackageCache.
package_sprites={'311925a002f4447b3a28927169b83ea6':'Library/PackageCache/com.unity.2d.sprite@1.0.0/Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/Square.png'}
for guid in sorted({r['targetGuid'] for r in missing_visual}):
    if guid not in package_sprites:continue
    path=package_sprites[guid]; meta=yaml.load(read(path+'.meta'),Loader=yaml.CSafeLoader)
    assert meta['guid']==guid
    read(path)
    slices={str(s['internalID']):s for s in meta['TextureImporter']['spriteSheet']['sprites']}
    uses=[r for r in missing_visual if r['targetGuid']==guid]
    assert all(r['targetFileID'] in slices for r in uses),'Package Sprite ID changed'
    candidates=[]
    for pkg in sorted((ROOT/'Library/PackageCache').glob('com.unity.2d.sprite@*')):
        target=pkg/'Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/Square.png'
        tm=Path(str(target)+'.meta')
        if not target.exists() or not tm.exists():continue
        current=yaml.load(tm.read_bytes(),Loader=yaml.CSafeLoader)
        ids=[str(s.get('internalID')) for s in current.get('TextureImporter',{}).get('spriteSheet',{}).get('sprites',[])]
        candidates.append({'path':target.relative_to(ROOT).as_posix(),'guid':current['guid'],'spriteFileIDs':ids,
            'sha256':sha(target.read_bytes()),'metaSha256':sha(tm.read_bytes()),'identityMatches':current['guid']==guid and all(r['targetFileID'] in ids for r in uses)})
    external_resources.append({'source':path,'sourceGuid':guid,'sha256':hashes[path],'slices':slices,'references':uses,'currentPackageCandidates':candidates,
        'decision':'Package-owned source; no Library bytes copied, current-package static identity only; Unity binding unverified'})
missing_visual=[r for r in missing_visual if r['targetGuid'] not in {x['sourceGuid'] for x in external_resources}]
project_evidence=[]
sprite_map=ROOT/'docs/implementation/evidence/s1-sprite-map.tsv'
if sprite_map.exists():project_evidence.append({'path':sprite_map.relative_to(ROOT).as_posix(),'sha256':sha(sprite_map.read_bytes()),'scope':'Existing player re-slice evidence; no guessed old-fileID to new-fileID conversion'})
# All source evidence remains stable across the scan; source files are never written.
for path,h in hashes.items():assert sha((SOURCE/path).read_bytes())==h,'Source drift: '+path
counts={'textures':len(texture_records),'tileAssets':len(tiles),'ruleTiles':sum(t['kind']=='rule-tile' for t in tiles),'spriteMappings':len(mappings),
    'resolvedSpriteMappings':sum(m['status'].startswith('resolved-') for m in mappings),'unresolvedSpriteMappings':len(unresolved),'textureObjectMappings':sum(m['status']=='texture-reference' for m in mappings),
    'rendererDeclarations':len(renderers),'tilemapDeclarations':len(tilemaps),'prefabVisualOverrideBlocks':len(overrides),'tileReferences':len(tile_refs),'imageReferences':len(image_refs),'missingVisualGuidReferences':len(missing_visual),
    'resolvedPackageSpriteIdentities':sum(len(x['slices']) for x in external_resources),'resolvedPackageSpriteReferences':sum(len(x['references']) for x in external_resources),'hashedSources':len(hashes)}
result={'schemaVersion':1,'scope':'Three formal levels explicit serialized dependency closure. Includes shared/inactive/player/effect dependencies; does not assert active placement, runtime reachability, Resources/string loads or effective prefab overrides.',
    'counts':counts,'levelSourceClosures':{k:sorted(v) for k,v in closures.items()},'textures':texture_records,'tileAssets':tiles,'tileReferences':tile_refs,'spriteMappings':mappings,
    'renderers':renderers,'tilemaps':tilemaps,'prefabVisualOverrides':overrides,'missingVisualGuidReferences':missing_visual,'externalPackageResources':external_resources,'projectEvidence':project_evidence,'sources':[{'path':p,'sha256':h} for p,h in sorted(hashes.items())],
    'pending':['Resolve declared vs effective inherited level instances and world geometry','Rebuild Tile assets and assign fresh Sprite target identities in Windward','Rebind migrated player subresources using S1 mapping, never stale old IDs','Visual layering/material/parallax and collision/reachability checks in Unity; S2 remains gated']}
(OUT/'visual-source-catalog.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
report=['# 三关背景、装饰与Tile静态来源证据','','计数为来源声明/引用，包含共享和未启用资源，不是关卡实例数量或Unity验收。','',json.dumps(counts,ensure_ascii=False),'',
    '| 图片 | 来源用途 | 关卡依赖 | 原图尺寸 | 切片声明 | 未解析引用ID |','| --- | --- | --- | --- | ---: | --- |']
for t in texture_records:
    ids=[m['sourceFileID'] for m in unresolved if m['source']==t['source']]
    report.append(f"| {t['source']} | {', '.join(t['sourceRoles'])} | {', '.join(t['referencedByLevels'])} | {t['width']}×{t['height']} | {t['sourceSliceCount']} | {', '.join(ids) or '无'} |")
report+=['','## 未解析子资源','','旧元数据缺项保持显式未解析，不自动猜切片。玩家图按既有S1重切流程处理。']
for m in unresolved:report.append(f"- {m['source']} / {m['sourceFileID']}：{m['references'][0]['source']}:{m['references'][0]['line']}")
(ROOT/'docs/implementation/evidence/visual-source-audit.md').write_text('\n'.join(report)+'\n',encoding='utf-8')
(ROOT/'docs/implementation/evidence/visual-source-audit.json').write_text(json.dumps(counts,indent=2)+'\n',encoding='utf-8')
# Compact machine-readable mapping avoids loading the full catalog for ordinary lookups.
columns=['source','sourceGuid','sourceFileID','status','spriteName','x','y','width','height','alignment','pivot','pixelsPerUnit','referenceCount','firstReference']
rows=['\t'.join(columns)]
for m in mappings:
    s=m['slice'] or {};r=s.get('rect',{});first=m['references'][0]
    row=[m['source'],m['sourceGuid'],m['sourceFileID'],m['status'],s.get('name',''),r.get('x',''),r.get('y',''),r.get('width',''),r.get('height',''),s.get('alignment',''),json.dumps(s.get('pivot'),ensure_ascii=False),m['pixelsPerUnit'],len(m['references']),f"{first['source']}:{first['line']}"]
    rows.append('\t'.join(str(x).replace('\t',' ').replace('\n',' ') for x in row))
(OUT/'visual-sprite-map.tsv').write_text('\n'.join(rows)+'\n',encoding='utf-8')
print(json.dumps(counts))
