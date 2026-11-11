"""Read-only verification of protected sources and approved Markdown mutations."""
import gzip
import hashlib
import json
import os
import runpy
import subprocess
from collections import Counter
from datetime import datetime
from pathlib import Path
from urllib.parse import unquote, urlsplit

root=Path.cwd();out=root/'docs/implementation/document-stage-cleanup-20261111'
load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda b:hashlib.sha256(b).hexdigest()
changes={r['path']:r for r in load(out/'document-edits.json')}
unexpected=[];missing=[];unchanged=0;evidence=0;original_suffix=0
for row in load(out/'before-markdown.json'):
    p=root/row['path']
    if not p.is_file():missing.append(row['path']);continue
    data=p.read_bytes()
    if '/evidence/' in row['path']:
        evidence+=1
        if sha(data)!=row['sha256']:unexpected.append(row['path'])
    if row['path'] in changes:
        edit=changes[row['path']];old=(root/edit['backup']).read_bytes()
        if sha(old)!=row['sha256'] or sha(data)!=edit['afterSHA256']:unexpected.append(row['path'])
        if row['path']!='AGENTS.md':
            if not data.endswith(old):unexpected.append(row['path'])
            else:original_suffix+=1
    elif sha(data)!=row['sha256']:unexpected.append(row['path'])
    else:unchanged+=1
old=(root/changes['AGENTS.md']['backup']).read_bytes();new=(root/'AGENTS.md').read_bytes()
start=b'<!-- EMBER:PROJECT-RULES:BEGIN -->';end=b'<!-- EMBER:PROJECT-RULES:END -->'
managed=lambda b:b[b.index(start):b.index(end)+len(end)]
managed_ok=managed(old)==managed(new)
gate_ok=old.split(end,1)[1]==new.split(end,1)[1]
project=json.loads(gzip.decompress((root/'docs/implementation/document-cleanup-20261111/protected-project-files.json.gz').read_bytes()))
project_bad=[]
for row in project:
    p=Path('\\\\?\\'+os.path.abspath(root/row['path']))
    if not p.is_file() or sha(p.read_bytes())!=row['sha256']:project_bad.append(row['path'])
local_links=runpy.run_path(str(root/'.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'))['local_links']
targeted=list(changes)+['docs/implementation/current-workflows.md','docs/implementation/stage-history-and-open-items.md','docs/implementation/document-stage-cleanup-20261111/README.md']
bad_links=[];link_count=0
for name in targeted:
    p=root/name
    for line,target in local_links(p.read_text(encoding='utf-8-sig')):
        if target.startswith(('#','//')) or urlsplit(target).scheme:continue
        local=unquote(target.split('#',1)[0].split('?',1)[0]).replace('\\','/')
        if not local:continue
        dest=root/local.lstrip('/') if local.startswith('/') else p.parent/local
        link_count+=1
        if not os.path.exists('\\\\?\\'+os.path.abspath(dest)):bad_links.append({'path':name,'line':line,'target':target})
audit=root/'.utmp/ember-doc-maintenance'
before=load(audit/'stage-docs-before-20261111.json');after=load(audit/'stage-docs-after-20261111.json')
key=lambda r:Counter((i['path'],i['target'],i['kind']) for i in r['issues'])
introduced=list((key(after)-key(before)).elements());resolved=list((key(before)-key(after)).elements())
result={'existingMarkdownEdited':len(changes),'unchangedOriginalMarkdown':unchanged,'evidenceMarkdownUnchanged':evidence,
        'missingOriginalMarkdown':missing,'unexpectedChanges':unexpected,'editedDocsWithEntireOriginalByteSuffix':original_suffix,
        'agentsManagedRulesByteUnchanged':managed_ok,'agentsManualCompilationGateByteUnchanged':gate_ok,
        'projectFilesComparedToPreviousVerifiedBaseline':len(project),'changedProjectFiles':project_bad,
        'beforeMissingLocalTargets':len(before['issues']),'afterMissingLocalTargets':len(after['issues']),
        'introducedIssues':introduced,'resolvedIssues':resolved,'strictExitCode':1 if after['issues'] else 0,
        'strictMeaning':'Existing historical issues remain; no assertion of zero project-wide broken links.',
        'targetedMarkdown':len(targeted),'targetedLocalLinksChecked':link_count,'targetedMissingTargets':bad_links,
        'actualDeletes':0,'physicalMoves':0,'unityOperations':False,
        'limitations':['No external URL, all heading anchor, runtime/API acceptance or full semantic review of 170 stage documents.']}
(out/'verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
assert not(missing or unexpected or project_bad or introduced or bad_links) and managed_ok and gate_ok and original_suffix==18 and evidence==207
state=load(out/'state.json');state.update(status='completed; physical archives not executed',completedLocal=datetime.now().astimezone().isoformat(),validation='verification.json')
(out/'state.json').write_text(json.dumps(state,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
with gzip.open(out/'git-status-after.txt.gz','wb') as f:
    f.write(subprocess.run(['git','status','--porcelain=v1','-uall'],capture_output=True,check=True).stdout)
print(json.dumps(result,ensure_ascii=True))
