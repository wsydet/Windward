"""Static audio provenance only; never imports Unity assets or writes Mountain."""
import hashlib, json, re
from pathlib import Path
import yaml

ROOT = Path(__file__).resolve().parents[1]
SOURCE = Path('C:/Users/wuyu/My/Mountain')
OUT = ROOT / 'Migration/Mountain'
HEAD = re.compile(r'^--- !u!(\d+) &(-?\d+)( stripped)?\r?$', re.M)
MISSING = 'fbc9534f630b414458503889e9c636b5'
hashes, guids, texts = {}, {}, {}

def digest(data): return hashlib.sha256(data).hexdigest()
def read(path):
    data = (SOURCE / path).read_bytes()
    hashes[path] = digest(data)
    return data.decode('utf-8-sig', errors='replace')
def text(path):
    if path not in texts: texts[path] = read(path)
    return texts[path]
def blocks(path):
    raw = text(path); heads = list(HEAD.finditer(raw))
    for i, h in enumerate(heads):
        yield int(h[1]), h[2], raw.count('\n', 0, h.start()) + 1, raw[h.end():heads[i+1].start() if i+1 < len(heads) else len(raw)]
def parse(raw): return next(iter(yaml.load(raw, Loader=yaml.CSafeLoader).values()))
for meta in sorted((SOURCE / 'Assets').rglob('*.meta')):
    match = re.search(r'^guid: (\w+)', meta.read_text(encoding='utf-8-sig'), re.M)
    if match:
        assert match[1] not in guids, 'Duplicate source GUID'
        guids[match[1]] = meta.relative_to(SOURCE).as_posix()[:-5]
audio = {g:p for g,p in guids.items() if Path(p).suffix.lower() in ('.wav','.mp3','.ogg','.aif','.aiff')}
scenes = {'prologue':'Assets/Level/Level-Prologue.unity', 'forest':'Assets/Level/Level-Forest/Level-Forest.unity', 'summit':'Assets/Level/Level-Top.unity'}
closures = {}
for level, scene in scenes.items():
    seen, pending = set(), [scene]
    while pending:
        path = pending.pop()
        if path in seen: continue
        seen.add(path)
        pending.extend(guids[g] for g in set(re.findall(r'guid: ([a-f0-9]{32})', text(path))) if g in guids and guids[g].endswith('.prefab'))
    closures[level] = sorted(seen)
paths = sorted(set().union(*map(set, closures.values()), {'Assets/Prefab/Wind.prefab'}))
for path in paths:
    if (SOURCE/(path+'.meta')).exists(): read(path+'.meta')
references, sources, components, overrides = [], [], [], []
for path in paths:
    units = list(blocks(path))
    names = {ident:parse(raw).get('m_Name') for kind,ident,line,raw in units if kind == 1}
    for kind, ident, line, raw in units:
        if kind not in (82,114,1001): continue
        found = set(re.findall(r'guid: ([a-f0-9]{32})', raw)) & (set(audio) | {MISSING})
        if kind != 82 and not found: continue
        data = parse(raw)
        evidence = {'path':path,'fileID':ident,'line':line,'sourceGameObjectName':names.get(str(data.get('m_GameObject',{}).get('fileID'))), 'sourceLevelClosures':[k for k,v in closures.items() if path in v]}
        if kind == 82:
            clip_guid = data.get('m_audioClip',{}).get('guid')
            assert not clip_guid or clip_guid in audio or clip_guid == MISSING, f'Unknown AudioSource clip: {path} {ident} {clip_guid}'
            sources.append(dict(evidence, configuration=data))
        elif kind == 114:
            script = guids.get(data.get('m_Script',{}).get('guid'))
            if script: read(script); read(script+'.meta')
            components.append(dict(evidence, script=script, configuration=data))
        else:
            overrides.append(dict(evidence, modifications=data.get('m_Modification',{})))
        def visit(value, prop=''):
            if isinstance(value,dict):
                if value.get('guid') in found:
                    references.append(dict(evidence, property=prop, guid=value['guid'], clipPath=audio.get(value['guid']), clipFileID=value.get('fileID'), declarationKind='prefab-override' if kind==1001 else 'component'))
                for key,val in value.items(): visit(val, prop+'.'+key if prop else key)
            elif isinstance(value,list):
                for n,val in enumerate(value): visit(val, f'{prop}[{n}]')
        visit(data)

# Preserve audio settings overrides even when they do not contain an AudioClip GUID.
audio_targets = set()
reverse = {p:g for g,p in guids.items()}
for item in sources+components:
    if item['path'] in reverse: audio_targets.add((reverse[item['path']], int(item['fileID'])))
setting_overrides = []
for path in paths:
    for kind,ident,line,raw in blocks(path):
        if kind != 1001 or not any(g in raw for g,i in audio_targets): continue
        data = parse(raw)
        for mod in data.get('m_Modification',{}).get('m_Modifications',[]):
            target=mod.get('target',{})
            if (target.get('guid'),target.get('fileID')) in audio_targets:
                setting_overrides.append({'path':path,'instanceFileID':ident,'line':line,'modification':mod})

events = []
for file in sorted((SOURCE/'Assets').rglob('*.anim')):
    path = file.relative_to(SOURCE).as_posix()
    raw = file.read_text(encoding='utf-8-sig')
    if not re.search(r'functionName: Audio\w+', raw): continue
    for kind,ident,line,body in blocks(path):
        data = parse(body)
        for event in data.get('m_Events',[]):
            if event.get('functionName','').startswith('Audio'):
                events.append({'path':path,'fileID':ident,'line':line,'clipName':data.get('m_Name'),'event':event,'bindingStatus':'Source clip declaration; runtime controller reachability not asserted'})

scripts = []
for file in sorted((SOURCE/'Assets/Script').rglob('*.cs')):
    raw=file.read_text(encoding='utf-8-sig',errors='replace')
    hits=[{'line':i,'text':s.strip()} for i,s in enumerate(raw.splitlines(),1) if re.search(r'Audio\w*\s*\(|PlayOneShot|ads\.Play\(|audioSource\.(Play|Stop)|Fade(In|Out)\(|Instantiate\(effect',s)]
    if hits:
        path=file.relative_to(SOURCE).as_posix();read(path)
        scripts.append({'path':path,'callsAndDeclarations':hits})

manifest=json.loads((OUT/'source-manifest.json').read_text(encoding='utf-8-sig'))
existing={x['source']:x for x in manifest['assets']}
target_audio={}
for target in (ROOT/'Assets/GameResource').rglob('*'):
    if target.is_file() and target.suffix.lower() in ('.mp3','.ogg','.wav','.aif','.aiff'):
        target_audio.setdefault(digest(target.read_bytes()),[]).append(target)
clips=[]
for guid in sorted({r['guid'] for r in references}):
    if guid == MISSING: continue
    path=audio[guid]; data=(SOURCE/path).read_bytes(); hashes[path]=digest(data)
    meta=read(path+'.meta')
    staged=OUT/'Sources'/path; staged.parent.mkdir(parents=True,exist_ok=True)
    if staged.exists(): assert digest(staged.read_bytes())==digest(data),f'Preserve divergent staging: {staged}'
    else: staged.write_bytes(data)
    meta_evidence=Path(str(staged)+'.source-meta.txt')
    if meta_evidence.exists(): assert digest(meta_evidence.read_bytes())==digest((SOURCE/(path+'.meta')).read_bytes()),f'Stale meta evidence: {path}'
    else: meta_evidence.write_bytes((SOURCE/(path+'.meta')).read_bytes())
    imports=[]
    for target in target_audio.get(digest(data),[]):
        if target.is_file():
            tm=Path(str(target)+'.meta')
            tg=re.search(r'^guid: (\w+)',tm.read_text(encoding='utf-8-sig'),re.M) if tm.exists() else None
            imports.append({'path':target.relative_to(ROOT).as_posix(),'guid':tg[1] if tg else None,'status':'Bytes matched only; binding/listening unverified here'})
    clips.append({'source':path,'sourceGuid':guid,'sha256':digest(data),'bytes':len(data),'stagedPath':staged.relative_to(ROOT).as_posix(),'alreadyInPrimaryManifest':path in existing,'importerEvidence':yaml.safe_load(meta).get('AudioImporter'),'unityByteMatches':imports})

assert MISSING not in guids, 'Q08 missing source changed; inspect decision'
assert any(r['guid']==MISSING and r['path']=='Assets/Prefab/Wind.prefab' for r in references)
assert len(clips)==16, f'Audio closure changed: {len(clips)}'
assert len([x for x in clips if not x['alreadyInPrimaryManifest']])==6, 'Expected six footstep/landing additions'
effect_links=[]
effect_guid=reverse['Assets/Prefab/shine_0.prefab']
for path in paths:
    for i,line in enumerate(text(path).splitlines(),1):
        if effect_guid in line: effect_links.append({'path':path,'line':i,'text':line.strip()})
result={'schemaVersion':1,'scope':'Static three-level prefab source closure plus Wind; declarations are not resolved scene instances. No Unity import/runtime/listening acceptance.',
    'levelSourceClosures':closures,'clips':clips,'references':references,'audioSources':sources,'audioClipComponents':components,'clipReferenceOverrides':overrides,'audioSettingOverrides':setting_overrides,'animationEvents':events,'scriptEvidence':scripts,
    'pickupEffectReferences':effect_links,
    'acceptedMissing':{'guid':MISSING,'decision':'Q08: extra wind field audio disabled; never replace with player flag sound','unityTarget':None},
    'sources':[{'path':p,'sha256':h} for p,h in sorted(hashes.items())],
    'pending':['Resolve effective per-instance inherited audio settings before level wiring','Map source animation events to new actions without duplicate callbacks','Formal Ember audio lifecycle binding and pause/exit handling','Runtime controller reachability, actual playback/listening and Windows build']}
for p,h in hashes.items(): assert digest((SOURCE/p).read_bytes())==h, f'Source changed during scan: {p}'
(OUT/'audio-source-catalog.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
summary={'clips':len(clips),'newStagedClips':6,'references':len(references),'audioSourceDeclarations':len(sources),'audioSettingOverrides':len(setting_overrides),'audioAnimationEvents':len(events),'hashedSources':len(hashes),'status':'STATIC PASS; not runtime acceptance'}
(ROOT/'docs/implementation/evidence/audio-source-audit.json').write_text(json.dumps(summary,indent=2)+'\n',encoding='utf-8')
lines=['# 静态声音来源证据', '', '由 Tools/Resolve-WindwardAudioSources.py 生成。仅来源声明，不计实例数量或运行验收。', '',
       '| 来源音频 | GUID | 引用定位（文件:头行 / 对象 / 字段） | 暂存 |', '| --- | --- | --- | --- |']
for clip in clips:
    refs=[f"{r['path']}:{r['line']} / {r['sourceGameObjectName']} / {r['property']}" for r in references if r['guid']==clip['sourceGuid']]
    lines.append(f"| {clip['source']} | {clip['sourceGuid']} | {'<br>'.join(refs)} | {'新增' if not clip['alreadyInPrimaryManifest'] else '已有且哈希匹配'} |")
lines += ['', '| 源动画 | 时间（秒） | 事件 |', '| --- | ---: | --- |']
for event in events: lines.append(f"| {event['path']} | {event['event']['time']} | {event['event']['functionName']} |")
lines += ['', '完整组件配置、音频导入设置、覆盖、脚本定位、源哈希及目标字节匹配见 Migration/Mountain/audio-source-catalog.json。',
          '额外风场音频缺失 GUID '+MISSING+' 按Q08静音。事件声明不证明对应控制器运行可达；有效实例配置及听感待后续阶段。']
(ROOT/'docs/implementation/evidence/audio-source-audit.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
print(json.dumps(summary))
