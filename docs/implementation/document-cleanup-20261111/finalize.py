"""Finalize documentation-only checks and the batch receipt; no asset operations."""
import gzip
import json
import os
import runpy
import subprocess
from collections import Counter
from datetime import datetime
from pathlib import Path
from urllib.parse import unquote, urlsplit

root = Path.cwd()
out = root / 'docs/implementation/document-cleanup-20261111'
audit = root / '.utmp/ember-doc-maintenance'
before = json.loads((audit / 'document-cleanup-before-20261111.json').read_text(encoding='utf-8'))
after = json.loads((audit / 'document-cleanup-after-20261111.json').read_text(encoding='utf-8'))
key = lambda r: Counter((i['path'], i['target'], i['kind']) for i in r['issues'])
new = list((key(after) - key(before)).elements())
resolved = list((key(before) - key(after)).elements())
verification = {
    'beforeMissingFileTargets': len(before['issues']),
    'afterMissingFileTargets': len(after['issues']),
    'newIssues': new, 'resolvedIssues': resolved,
    'strictResult': 'Existing missing targets remain; strict returns 1. No newly introduced issues.',
    'limitations': ['File destinations only; heading anchors, external URLs and business acceptance are not verified.',
                    'Historical evidence has not been rewritten. Candidate addresses are recorded separately.'],
}
receipt = out / 'README.md'
body = receipt.read_text(encoding='utf-8')
body = body.replace('最终consumer及新页面链接核查另见document-verification.json。',
                    '最终consumer及新页面链接核查另见[链接验证记录](document-verification.json)。')
if '## 最终核对结果' not in body:
    body += '''
## 最终核对结果

- [文件完整性验证](file-verification.json)：555份原有Markdown中14份按清单更新、其余541份不变；207份证据原件不变；19,470个Assets/Packages/Tools/ProjectSettings文件不变，旧首页正文完整保留。
- [链接验证](document-verification.json)：整理前后均为2,445条既有缺失文件目标，新增0、消除0；strict因既有问题返回1，不能视为全项目链接通过。全部本批新建/编辑Markdown另做文件目标检查。
- 文档实际删除0、物理归档0；未执行Unity操作或编译。本批完成入口和角色整理，11份物理归档候选等待确认。
'''
receipt.write_text(body, encoding='utf-8')
# Create the report before checking links to the report itself.
report = out / 'document-verification.json'
report.write_text(json.dumps(verification, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
previous = {i['path'] for i in json.loads((out / 'before-markdown.json').read_text(encoding='utf-8'))}
edited = {i['path'] for i in json.loads((out / 'document-edits.json').read_text(encoding='utf-8'))}
owned_now = {p.relative_to(root).as_posix()
             for base in ('docs/design', 'docs/implementation')
             for p in (root / base).rglob('*.md')}
owned_now.add('docs/README.md')
new_markdown = owned_now - previous
targets = sorted(new_markdown | edited)
local_links = runpy.run_path(str(root / '.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'))['local_links']
missing = []
checked = 0
for name in targets:
    path = root / name
    for line, target in local_links(path.read_text(encoding='utf-8-sig')):
        if target.startswith(('#', '//')) or urlsplit(target).scheme:
            continue
        local = unquote(target.split('#', 1)[0].split('?', 1)[0]).replace('\\', '/')
        if not local:
            continue
        destination = root / local.lstrip('/') if local.startswith('/') else path.parent / local
        checked += 1
        if not os.path.exists('\\\\?\\' + os.path.abspath(destination)):
            missing.append({'path': name, 'line': line, 'target': target})
verification.update(targetedMarkdown=targets, targetedLocalLinksChecked=checked, targetedMissingFileTargets=missing)
report.write_text(json.dumps(verification, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
assert not new and not missing, verification
state = json.loads((out / 'state.json').read_text(encoding='utf-8'))
state.update(status='completed: navigation and historical-role cleanup; physical archive pending confirmation',
             existingDocsEdited=14, unchangedOriginalMarkdown=541, protectedEvidenceUnchanged=207,
             protectedProjectFilesUnchanged=19470, actualDeletes=0, physicalArchiveMoves=0,
             archiveCandidatesAwaitingConfirmation=11, newDocIssues=0, unityOperations=False,
             completedLocal=datetime.now().astimezone().isoformat())
(out / 'state.json').write_text(json.dumps(state, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
status = subprocess.run(['git', 'status', '--porcelain=v1', '-uall'], check=True, capture_output=True).stdout
with gzip.open(out / 'git-status-after.txt.gz', 'wb') as stream:
    stream.write(status)
print(json.dumps({'beforeIssues':len(before['issues']), 'afterIssues':len(after['issues']),
                  'newIssues':len(new), 'targetedMarkdown':len(targets), 'localLinksChecked':checked,
                  'targetedMissing':len(missing), 'status':state['status']}, ensure_ascii=False))
