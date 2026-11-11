"""Distinguish literal users from generic folder hints and preserve evidence copies."""
from pathlib import Path
from collections import Counter,defaultdict
import json,gzip,re,hashlib,os
O=Path(__file__).resolve().parent;R=O.parents[2]
def load(n):
 p=O/n;j=json.loads(p.read_text(encoding='utf-8-sig'))
 if isinstance(j,dict) and 'compressed' in j:
  with gzip.open(p.parent/j['compressed'],'rt',encoding='utf-8') as z:return json.load(z)
 return j
def save(n,v):(O/n).write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def disk(p):return Path('\\\\?\\'+str(R/p)) if os.name=='nt' else R/p
def sha(p):return hashlib.sha256(disk(p).read_bytes()).hexdigest()
entries=load('delete-manifest.json');holds=load('evidence-linked-hold.json');roots=load('roots.json');by={r['path']:r for r in entries+holds if r.get('guid')};candidates=set(by)
pathpat=re.compile(r"Assets/[^\"'\r\n<>]*?\.(?:asset|png|prefab|unity|mat|anim|controller|psd|jpg|jpeg|tga|spriteatlas)\b")

# Add evidence links from asset-side adoption/mapping JSON. They are records, not
# AssetDatabase object references, and remain physically untouched.
asset_records=defaultdict(set)
for p in R.joinpath('Assets/Game/Development/Windward').rglob('*.json'):
 try:s=p.read_text(encoding='utf-8-sig',errors='replace').replace('\\\\','/').replace('\\','/')
 except OSError:continue
 for target in set(pathpat.findall(s))&candidates:asset_records[target].add(p.relative_to(R).as_posix())

# A preserved byte-identical copy can retain historical image evidence without
# requiring the obsolete imported preview itself to stay in Assets forever.
previews=[r for r in by.values() if '/RoomPreviews/' in r['path']]
need={r['sha256'] for r in previews};sizes={r['bytes'] for r in previews};replicas=defaultdict(list)
with gzip.open(R/'docs/implementation/map-inventory-20261110/files.json.gz','rt',encoding='utf-8') as z:files=json.load(z)
for f in files:
 p=f['path']
 if f['bytes'] not in sizes or not p.lower().endswith('.png') or not p.startswith(('docs/implementation/evidence/','.utmp/')):continue
 if '/art-cleanup-20261110/' in p:continue
 try:
  if not disk(p).is_file():continue
  h=sha(p)
 except OSError:continue
 if h in need and len(replicas[h])<3:replicas[h].append(p)

newholds=[];newentries=[r for r in entries if not r.get('guid')]
for p,r in sorted(by.items()):
 exact={x['source'] for x in roots['literalCodePaths'] if x['literal']==p}
 # All-Assets/Development/LevelAuthoring roots are enumerations, not per-file dependencies.
 hints=[x for x in roots['literalCodePaths'] if len(x['literal'].split('/'))>=6 and disk(x['literal']).is_dir() and p.startswith(x['literal']+'/')]
 specific={x['source'] for x in hints} if '/RoomPreviews/' not in p else set()
 tools={x for x in r.get('codeUsers',[]) if x.startswith('Tools/')}
 r['codeExactUsers']=sorted(exact|tools);r['codePrefixHints']=hints;r['genericPrefixHintCount']=len(set(r.get('codeUsers',[]))-exact-tools-specific);r.pop('genericPrefixOnlyUsers',None);r['codeUsers']=sorted(exact|tools|specific)
 oldrecords=r.get('documentRecordUsers',[]);r['assetSideRecordUsers']=sorted(asset_records[p]);r['documentRecordUsers']=sorted(set(oldrecords)|asset_records[p])
 links=[x for x in oldrecords if Path(x).suffix.lower() in {'.md','.html'}];r['documentLinkUsers']=links
 r['preservedIdenticalEvidenceCopies']=replicas[r['sha256']] if '/RoomPreviews/' in p else []
 if r['incomingOutsideProposal'] or r['webSourceUsers'] or r['codeUsers']:
  r['status']='conditional-not-ready';r['reason']='有提案外资产/网页/精确代码路径或特定旧工具目录线索；需先核对和退役对应入口'
 elif links:
  r['status']='evidence-linked-hold';r['reason']='Markdown/HTML直接指向资产文件，先保全副本和修复导航，不能直接删'
 elif r['documentRecordUsers'] and not r['preservedIdenticalEvidenceCopies']:
  r['status']='evidence-linked-hold';r['reason']='历史/采用记录仍记录此资产，未找到保留的逐字节相同证据副本；暂不删'
 elif r['incomingWithinProposal']:
  r['status']='batch-only';r['reason']='只被提案内旧资产引用；若有记录引用，已有原处保留的同SHA图片副本及本轮对应表；须成组退役'
 else:
  r['status']='isolated-candidate';r['reason']='无保留入口依赖及当前识别的实际调用；泛用目录枚举不是每个文件的依赖；如有历史图片记录，已定位同SHA保留副本'
 if '/RoomPreviews/' in p:r['group']='D3-obsolete-preview'
 (newholds if r['status']=='evidence-linked-hold' else newentries).append(r)

save('delete-manifest.json',newentries);save('evidence-linked-hold.json',newholds)
save('preview-evidence-copies.json',[{'asset':r['path'],'sha256':r['sha256'],'preservedCopies':r['preservedIdenticalEvidenceCopies'],'status':r['status'],'recordUsers':r['documentRecordUsers'],'linkUsers':r['documentLinkUsers']} for r in by.values() if '/RoomPreviews/' in r['path']])
s=load('summary.json');assets=[r for r in newentries if r.get('guid')]
s.update({'candidateAssetGroups':dict(Counter(r['group'] for r in assets)),'candidateStatuses':dict(Counter(r['status'] for r in assets)),'evidenceLinkedHolds':len(newholds),'proposedAssets':len(assets),'assetMetaPairs':sum(bool(r.get('metaPath')) for r in assets),'proposalBytesIncludingMeta':sum(r['bytes']+r.get('metaBytes',0) for r in newentries),'importedPreviewFiles':323,'nonRetainedPreviewFiles':len(previews),'previewWithPreservedIdenticalCopy':sum(bool(r['preservedIdenticalEvidenceCopies']) for r in previews),'groupStats':{}})
for g in sorted({r['group'] for r in newentries}):
 rs=[r for r in newentries if r['group']==g];s['groupStats'][g]={'files':len(rs),'metaFiles':sum(bool(r.get('metaPath')) for r in rs),'bytesIncludingMeta':sum(r['bytes']+r.get('metaBytes',0) for r in rs),'statuses':dict(Counter(r['status'] for r in rs))}
save('summary.json',s)
print({'groups':s['groupStats'],'evidenceHolds':len(newholds),'previewCopies':s['previewWithPreservedIdenticalCopy']})
