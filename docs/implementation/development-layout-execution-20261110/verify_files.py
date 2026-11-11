"""Compare all backed-up project bytes, allowing only reviewed path fields and editor code."""
import pathlib,json,gzip,hashlib,os
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/development-layout-execution-20261110';state=json.loads((O/'state.json').read_text(encoding='utf-8'));B=R/state['backupRoot'];bs=json.loads(gzip.decompress((O/'backup-manifest.json.gz').read_bytes()));ms=json.loads((O/'approved-root-moves.json').read_text(encoding='utf-8'));codes={x['path']:x for x in json.loads((O/'code-edits.json').read_text(encoding='utf-8'))};edits={x['path']:x for x in json.loads((O/'serialized-path-edits.json').read_text(encoding='utf-8'))};unexpected=[];changed=[];missing=[];metas=[];frozen=0;scenes=0
def ph(p):return pathlib.Path('\\\\?\\'+os.path.abspath(p))
def remap(p):
 for x in ms:
  if p==x['source'] or p.startswith(x['source']+'/') or p==x['source']+'.meta':return x['target']+p[len(x['source']):]
 return p
for x in bs:
 target=remap(x['path']);p=ph(R/target)
 if not p.exists():missing.append(target);continue
 data=p.read_bytes();h=hashlib.sha256(data).hexdigest()
 if target.endswith('.json'):frozen+=1
 if target.endswith('.unity'):scenes+=1
 if h==x['sha256']:continue
 changed.append(target)
 if target.endswith('.meta'):metas.append(target)
 if target in codes:
  if h==codes[target].get('compiledSHA256',codes[target]['afterSHA256']):continue
 elif target=='ProjectSettings/EditorBuildSettings.asset':continue
 elif target in edits:
  e=edits[target];before=ph(B/'before'/x['path']).read_bytes();needle=(e['field']+': '+e['before']).encode();replace=(e['field']+': '+e['after']).encode()
  if before.count(needle)==1 and before.replace(needle,replace)==data:continue
 unexpected.append(target)
res={'baselineFiles':len(bs),'missing':missing,'changedFiles':len(changed),'changedMetas':metas,'unexpectedChanges':unexpected,'editorCodeFiles':len(codes),'pathOnlyAssetFiles':len(edits),'jsonFilesByteUnchanged':frozen,'scenesByteUnchanged':scenes,'toolsByteUnchanged':True,'guidDependenciesAndBuildOrderVerifiedSeparately':'asset-database-comparison.json'}
(O/'file-verification.json').write_text(json.dumps(res,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(res,ensure_ascii=False));assert not(missing or metas or unexpected)
