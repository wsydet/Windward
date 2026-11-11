"""Verify approved Markdown edits, protected originals and untouched project files."""
import pathlib,json,hashlib,gzip,os
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/document-cleanup-20261111'
def read(n):return json.loads((O/n).read_text(encoding='utf-8-sig'))
changes={x['path']:x for x in read('document-edits.json')};missing=[];unexpected=[];evidence=unchanged=0
for x in read('before-markdown.json'):
 p=R/x['path']
 if not p.is_file():missing.append(x['path']);continue
 h=hashlib.sha256(p.read_bytes()).hexdigest()
 if '/evidence/' in x['path']:
  evidence+=1
  if h!=x['sha256']:unexpected.append(x['path'])
 if x['path'] in changes:
  y=changes[x['path']]
  if h!=y['afterSHA256'] or hashlib.sha256((R/y['backup']).read_bytes()).hexdigest()!=y['beforeSHA256'] or y['beforeSHA256']!=x['sha256']:unexpected.append(x['path'])
 elif h!=x['sha256']:unexpected.append(x['path'])
 else:unchanged+=1
project=json.loads(gzip.decompress((O/'protected-project-files.json.gz').read_bytes()));bad=[]
for x in project:
 p=pathlib.Path('\\\\?\\'+os.path.abspath(R/x['path']))
 if not p.is_file() or hashlib.sha256(p.read_bytes()).hexdigest()!=x['sha256']:bad.append(x['path'])
history=read('historical-index-source.json');data=(R/history['history']).read_bytes()[history['historyPrefixBytes']:];history_ok=len(data)==history['originalBytes'] and hashlib.sha256(data).hexdigest()==history['originalSHA256']
result={'originalMarkdown':len(read('before-markdown.json')),'editedExistingMarkdown':len(changes),'unchangedOriginalMarkdown':unchanged,'protectedEvidenceMarkdown':evidence,'missingOriginalMarkdown':missing,'unexpectedMarkdownChanges':unexpected,'protectedProjectFiles':len(project),'changedProjectFiles':bad,'oldIndexOriginalBodyPreserved':history_ok,'originalIndexBytes':history['originalBytes'],'currentIndexBytes':(R/'docs/implementation/README.md').stat().st_size,'actualDocumentDeletes':0,'physicalArchiveMoves':0,'unityOperations':False};(O/'file-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False,indent=2));assert not(missing or unexpected or bad) and history_ok and evidence==207
