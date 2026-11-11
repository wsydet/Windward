"""Verify closeout report links and that the review did not mutate project content."""
import gzip,hashlib,json,os,runpy,subprocess
from collections import Counter
from datetime import datetime
from pathlib import Path
from urllib.parse import unquote,urlsplit

root=Path.cwd();out=root/'docs/implementation/local-closeout-audit-20261111'
load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda b:hashlib.sha256(b).hexdigest()
edits={x['path']:x for x in load(out/'document-edits.json')}
bad_text=[];textrows=load(out/'protected-text-before.json')
for x in textrows:
    p=root/x['path']
    if not p.is_file():bad_text.append(x['path']);continue
    data=p.read_bytes()
    if x['path'] in edits:
        e=edits[x['path']];old=(root/e['backup']).read_bytes()
        if sha(old)!=x['sha256'] or not data.endswith(old) or sha(data)!=e['afterSHA256']:bad_text.append(x['path'])
    elif sha(data)!=x['sha256']:bad_text.append(x['path'])
project=load_project=json.loads(gzip.decompress((root/'docs/implementation/document-cleanup-20261111/protected-project-files.json.gz').read_bytes()))
changed=[]
for x in project:
    p=Path('\\\\?\\'+os.path.abspath(root/x['path']))
    if not p.is_file() or sha(p.read_bytes())!=x['sha256']:changed.append(x['path'])
targets=list(edits)+['docs/implementation/web-maintenance-scope.md','docs/implementation/local-closeout-audit-20261111/README.md']
links=runpy.run_path(str(root/'.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'))['local_links']
bad_links=[];link_count=0
for name in targets:
    p=root/name
    for line,target in links(p.read_text(encoding='utf-8-sig')):
        if target.startswith(('#','//')) or urlsplit(target).scheme:continue
        local=unquote(target.split('#',1)[0].split('?',1)[0]).replace('\\','/')
        if not local:continue
        dest=root/local.lstrip('/') if local.startswith('/') else p.parent/local
        link_count+=1
        if not os.path.exists('\\\\?\\'+os.path.abspath(dest)):bad_links.append({'path':name,'line':line,'target':target})
audit=root/'.utmp/ember-doc-maintenance'
before=load(audit/'closeout-before-20261111.json');after=load(audit/'closeout-after-20261111.json')
key=lambda r:Counter((x['path'],x['target'],x['kind']) for x in r['issues'])
new=list((key(after)-key(before)).elements());resolved=list((key(before)-key(after)).elements())
result={'textFilesFingerprinted':len(textrows),'expectedDocumentUpdates':len(edits),'unexpectedTextChanges':bad_text,
        'projectFilesComparedToPreviousVerifiedBaseline':len(project),'changedProjectFiles':changed,
        'targetedMarkdown':len(targets),'localFileLinksChecked':link_count,'missingFileLinks':bad_links,
        'beforeLocalTargetIssues':len(before['issues']),'afterLocalTargetIssues':len(after['issues']),
        'newIssues':new,'resolvedIssues':resolved,'strictExitCode':1 if after['issues'] else 0,
        'actualFileDeletes':0,'actualMoves':0,'unityOperations':False,
        'limitations':['Metadata scan excludes Git internals and report output; not a disk allocation measurement.',
                       'Duplicate check covers specified text only, not all binary assets/backups.',
                       'No external URLs, all heading anchors, Unity current state or runtime acceptance checked.',
                       'Current website retirement references are text clues, not complete dynamic-dependency clearance.']}
(out/'verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
assert not (bad_text or changed or bad_links or new), result
state=load(out/'state.json');state.update(status='completed: closeout inventory and latest web scope; cleanup not executed',completedLocal=datetime.now().astimezone().isoformat(),validation='verification.json')
(out/'state.json').write_text(json.dumps(state,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
with gzip.open(out/'git-status-after.txt.gz','wb') as f:
    f.write(subprocess.run(['git','status','--porcelain=v1','-uall'],capture_output=True,check=True).stdout)
print(json.dumps(result,ensure_ascii=True))
