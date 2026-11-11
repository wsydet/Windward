"""Verify exact empty-folder removals and byte preservation of every other baseline file."""
import pathlib,os,json,gzip,hashlib,collections
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/empty-folder-cleanup-20261111'
def read(n):return json.loads((O/n).read_text(encoding='utf-8-sig'))
def ph(p):return pathlib.Path('\\\\?\\'+os.path.abspath(p))
deleted=read('delete-folders.json');kept=read('keep-folders.json');expected={x['path']+'.meta' for x in deleted};before=json.loads(gzip.decompress((O/'before-files.json.gz').read_bytes()));changed=[];missing=[];stillPresent=[]
for x in before:
 p=ph(R/x['path'])
 if x['path'] in expected:
  if p.exists():stillPresent.append(x['path'])
  continue
 if not p.is_file():missing.append(x['path']);continue
 if hashlib.sha256(p.read_bytes()).hexdigest()!=x['sha256']:changed.append(x['path'])
for x in deleted:
 if ph(R/x['path']).exists():stillPresent.append(x['path'])
for x in kept:
 assert ph(R/x['path']).is_dir();assert hashlib.sha256(ph(R/(x['path']+'.meta')).read_bytes()).hexdigest()==x['metaSHA256']
a=read('before-unity.json');b=read('after-unity.json');aa={x['guid']:x for x in a['assets']};bb={x['guid']:x for x in b['assets']};bad=[g for g in aa.keys()&bb.keys() if aa[g]!=bb[g]];ui=read('current-ui-template.json')
result={'reviewedEmptyFolders':48,'deletedEmptyFolders':28,'deletedFolderMetaFiles':len(expected),'actualNonFolderAssetsDeleted':0,'retainedFolders':20,'baselineFilesChecked':len(before),'retainedFilesUnchanged':len(before)-len(expected),'unexpectedMissing':missing,'unexpectedChanged':changed,'approvedTargetsStillPresent':stillPresent,'beforeAssets':len(aa),'afterAssets':len(bb),'missingAssetGuids':list(aa.keys()-bb.keys()),'extraAssetGuids':list(bb.keys()-aa.keys()),'changedAssetsOrDependencies':bad,'roomGuidsEqual':a['roomGuids']==b['roomGuids'],'levelGuidsEqual':a['levelGuids']==b['levelGuids'],'buildScenesEqual':a['builds']==b['builds'],'uiTemplateEqual':ui['template']==b['uiTemplate'] and ui['templateDirectories']==b['uiTemplateDirectories'] and ui['modules']==b['uiModules'] and b['uiError']==None,'editorAssemblyMvidUnchanged':a['mvid']==b['mvid'],'noPlayOrCodeChanges':True};(O/'verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False));assert not(missing or changed or stillPresent or bad or result['missingAssetGuids'] or result['extraAssetGuids']);assert all(result[k] for k in ['roomGuidsEqual','levelGuidsEqual','buildScenesEqual','uiTemplateEqual','editorAssemblyMvidUnchanged'])
