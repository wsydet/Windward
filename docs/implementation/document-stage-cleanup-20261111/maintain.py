"""Second documentation batch: preserve originals, label history, build dependency lists."""
import csv
import gzip
import hashlib
import json
import os
import re
import runpy
import subprocess
from datetime import datetime
from pathlib import Path
from urllib.parse import unquote, urlsplit

root = Path.cwd()
out = root / 'docs/implementation/document-stage-cleanup-20261111'
out.mkdir(parents=True, exist_ok=True)
backup = root / '.utmp/ember-doc-maintenance/before' / ('stage-docs-20261111-' + datetime.now().strftime('%H%M%S'))
backup.mkdir(parents=True, exist_ok=False)
sha = lambda b: hashlib.sha256(b).hexdigest()
def write_json(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
def write_csv(path, rows, fields):
    with path.open('w', encoding='utf-8-sig', newline='') as f:
        w=csv.DictWriter(f,fieldnames=fields);w.writeheader();w.writerows(rows)

notes = {
 'S3-manual-and-S4-handoff-20261022.md': 'S3键盘人工范围已由文末用户确认收束。旧五房候选/现场不是当前入口；文末“最多3次、总计60秒”条款已被根AGENTS指向的包内正式规则替代，不再执行。保留原保护要求、人工范围及所有失败。',
 'S4-final-and-S5-handoff-20261023.md': 'S4收束及S5准备属于当时版本。S5拾取/编辑和只读视图、S6业务已有后续收束；不再按本页“首个实施步骤”创建。原保存/安全区/手感保护和未覆盖限制继续保留。',
 'S5-manual-signoff-and-remaining-gates-20261024.md': '只读旗面视图的旧缺口已由S5-readonly-flag-view文末17项通过关闭；本页前后待验段落保留历史。手柄及验收范围限制没有被本轮关闭。',
 'S5-readonly-flag-view-20261024.md': '结论取文末“恢复后的实际验证与收束”：只读视图17项通过。中段未编译/断连/请用户手动编译是此前现场，不能重新启动旧专项或重复Create；今后编译按AGENTS当前规范主动完成。',
 'S6-closeout-and-S7-handoff-20261024.md': '保留当时键盘/编辑器业务收束、退出/保存事务和未覆盖时序。旧“首个可执行步骤”不再是当前队列，当前32房采用后的连续流程仍未签收，旧S7准备不应重放。',
 'S7-closeout-and-S8-handoff-20261026.md': '这是旧原图的分段物理路线、转场和自然结尾组合证据，不能证明当前地图全通。当前FlyingMantis/TravelWithMantis不可通过并暂缓；旧Flying→Lonely成功原件保留，不覆盖11月10日决定。',
 'S8-delta-closeout-20261026.md': '07包仅是当时本地构建和有限核心增量通过，不是当前32房产物。Builds展开目录已按批准范围清理，复现先读构建清理执行回执及档案索引，不能直接执行本页旧启动命令。完整A01—A19/手柄等限制仍保留。',
 'stage2-0243-handoff-20261028.md': '这是0.24.3历史接续；B03、迁移后字体保护和本地退出超时已有后续复验，不再照旧表重开。UIA原生AV独立待证据。旧候选/构建目录为历史身份，不按原路径重新创建；阶段整体资格不由包升级推定。',
 'stage2-0243-followup-20261028.md': '这是已迁移字体34文件保护及三次正常退出0的历史消费证据，保留迁移前源变化负例、UIA原生AV和阶段整体未签收边界。当前包版本与现场须重新核对，不由旧构建路径启动或宣布现行问题销项。',
 'stage2-connection-closure-20261031.md': '本页是旧独立候选的制作/预检与暂停矩阵，候选资源已在后续批准清理中处理。正式32房路线后来已采用；不恢复ConnectionClosure副本、旧25项测试或复制/Wire脚本，不把旧评级/X规划自动升级为当前任务。',
 'level-authoring-20261027.md': '本页保存0.24.0—0.24.2首次适配、W矩阵、失败与保护来源，后续B01/B02/B03及字体/退出复验按新记录读取。旧AuthoringCandidate、旧素材/构建表不是现行地图入口；仍存在的通用适配源码不等于旧验证资源全都保留。',
 'room-web-local-service-20261103.md': '本机8794常驻服务是迁移前方案。后续Start-Lab.cmd改为打开妙搭网址，旧站dist已按批准范围归档清理。本轮仅核对启动器文件，没有查询或修改计划任务，不宣称任务已卸载，也不恢复/重装本机服务。',
 'integer-grid-v6-20261102.md': '本页42×24整数外框规范继续适用；接口默认代码已为v7，顶底8格槽内实际单口收为4格，并有专用Opening。不能按本页历史森林19房/33活动房或旧8格净口重新绑定/切图；当前32活动房+独立Approach，已实施位移不重复。',
 'miaoda-migration-20261103.md': '本页包含11月4日实际发布闭环，早期“待最终补充”不再是待发布命令。当前维护源仍为RoomTerrainLabMiaoda；旧本机常驻服务不恢复。网页依赖/旧dist/日志已另行归档，线上实时状态本轮未查询，历史账号/发布授权不扩展到本次。',
}
targets = ['docs/implementation/'+n for n in notes] + ['AGENTS.md', 'docs/README.md', 'docs/implementation/README.md', 'docs/implementation/current-state.md', 'docs/implementation/document-cleanup-20261111/history-catalog.md']
originals={}
for name in targets:
    data=(root/name).read_bytes(); originals[name]=data
    p=backup/name;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(data)
    assert p.read_bytes()==data

snapshot=[]
for p in [root/'AGENTS.md', root/'CLAUDE.md'] + list((root/'docs').rglob('*.md')):
    name=p.relative_to(root).as_posix()
    if name.startswith('docs/Tools/') or name.startswith('docs/implementation/document-stage-cleanup-20261111/') or name in ('docs/implementation/current-workflows.md','docs/implementation/stage-history-and-open-items.md'):
        continue
    data=p.read_bytes();snapshot.append({'path':name,'sha256':sha(data),'bytes':len(data)})
write_json(out/'before-markdown.json',snapshot)
with gzip.open(out/'git-status-before.txt.gz','wb') as f:
    f.write(subprocess.run(['git','status','--porcelain=v1','-uall'],capture_output=True,check=True).stdout)

stages=sorted(list((root/'docs/implementation').glob('S[1-8]*.md'))+list((root/'docs/implementation').glob('stage2-*.md')))
links=runpy.run_path(str(root/'.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'))['local_links']
incoming={p.relative_to(root).as_posix():[] for p in stages}
# Document and local repository-rule references, with original line locations.
for record in snapshot:
    path=root/record['path']
    for line,target in links(path.read_text(encoding='utf-8-sig')):
        if target.startswith(('#','//')) or urlsplit(target).scheme:continue
        local=unquote(target.split('#',1)[0].split('?',1)[0]).replace('\\','/')
        if not local:continue
        resolved=os.path.relpath(os.path.abspath(root/local.lstrip('/') if local.startswith('/') else path.parent/local),root).replace('\\','/')
        if resolved in incoming:incoming[resolved].append({'source':record['path'],'line':line,'target':target})
tool_refs=[]
for base in ['Tools','Assets/Game/Module']:
    for p in (root/base).rglob('*'):
        if not p.is_file() or p.suffix.lower() not in ('.py','.ps1','.cs','.cmd','.json'):continue
        text=p.read_text(encoding='utf-8-sig',errors='replace')
        for stage in stages:
            if stage.name not in text:continue
            for i,line in enumerate(text.splitlines(),1):
                if stage.name in line:
                    tool_refs.append({'source':p.relative_to(root).as_posix(),'line':i,'stage':stage.relative_to(root).as_posix(),'text':line[:700]})
write_json(out/'tool-references.json',tool_refs)
write_json(out/'document-inbound-references.json',incoming)
rows=[]
for p in stages:
    name=p.relative_to(root).as_posix();text=p.read_text(encoding='utf-8-sig')
    rows.append({'path':name,'group':'stage2' if p.name.startswith('stage2-') else p.name.split('-')[0],
                 'bytes':p.stat().st_size,'sha256':sha(p.read_bytes()),
                 'review':'focused-body-and-later-evidence' if p.name in notes else 'inventory-and-references-only; semantic-review-pending',
                 'documentInboundCount':len(incoming[name]),'toolLiteralReferences':sum(r['stage']==name for r in tool_refs),
                 'action':'retain-original-location; historical-role-note' if p.name in notes else 'retain; do not infer obsolete from filename/date',
                 'reason':notes.get(p.name,'未逐份完成业务语义核查；保留独有规则、待办、失败和成功来源。')})
write_csv(out/'stage-document-catalog.csv',rows,list(rows[0]))

edits=[]
for name in targets:
    old=originals[name]
    if name.startswith('docs/implementation/') and Path(name).name in notes:
        prefix=('> **历史用途与当前入口校正 · 2026-11-11**\n> '+notes[Path(name).name]+'\n> 当前操作见[规范与操作入口](current-workflows.md)，阶段结论/待办见[历史对账](stage-history-and-open-items.md)。下方原文完整保留，原“当前/下一步/等待”仅表示记录时点。\n\n').encode('utf-8')
        new=prefix+old;method='prefix-only; entire original byte suffix retained'
    elif name=='AGENTS.md':
        oldline='当前阶段与保护边界见 `docs/implementation/S4-implementation-20261022.md`，S3 接续入口见 `docs/implementation/S3-manual-and-S4-handoff-20261022.md`。'.encode('utf-8')
        assert old.count(oldline)==1
        newline=('当前内容、采用版本和验收边界先读 [当前状态](docs/implementation/current-state.md)，实际操作与版本规范见 [当前规范入口](docs/implementation/current-workflows.md)，历史阶段待办的后续结论见 [阶段对账](docs/implementation/stage-history-and-open-items.md)。\n\n'
                 '已确认的保护边界继续保留在 `docs/implementation/S4-implementation-20261022.md`；`docs/implementation/S3-manual-and-S4-handoff-20261022.md` 是S3/S4历史交接与证据来源，不再作为当前阶段或旧现场恢复指令。以上导航不扩展测试、制作、归档或发布授权。').encode('utf-8')
        new=old.replace(oldline,newline);method='replace only custom current-stage navigation; managed Ember block and manual gate byte-preserved'
    else:
        rel=os.path.relpath(root/'docs/implementation', (root/name).parent).replace('\\','/')
        prefix=(f'> **后续文档整理 · 2026-11-11**：当前操作及几何/接口版本区分见[规范入口]({rel}/current-workflows.md)；S阶段与stage2的历史结论、仍需保留事项见[阶段对账]({rel}/stage-history-and-open-items.md)；[第二批回执]({rel}/document-stage-cleanup-20261111/README.md)。\n\n').encode('utf-8')
        new=prefix+old;method='navigation prefix; original byte suffix retained'
    assert (root/name).read_bytes()==old
    (root/name).write_bytes(new)
    edits.append({'path':name,'backup':(backup/name).relative_to(root).as_posix(),'beforeSHA256':sha(old),'afterSHA256':sha(new),'method':method})
write_json(out/'document-edits.json',edits)

candidate_names=['S4-final-and-S5-handoff-20261023.md','S5-manual-signoff-and-remaining-gates-20261024.md','S5-readonly-flag-view-20261024.md','S6-closeout-and-S7-handoff-20261024.md','S7-closeout-and-S8-handoff-20261026.md','S8-delta-closeout-20261026.md','stage2-0243-handoff-20261028.md','stage2-0243-followup-20261028.md','stage2-connection-closure-20261031.md']
candidates=[]
for n in candidate_names:
    name='docs/implementation/'+n
    candidates.append({'source':name,'proposedTarget':'docs/archive/stages/'+n,
                       'purpose':notes[n],'currentNavigation':'docs/implementation/stage-history-and-open-items.md',
                       'documentInboundBefore':len(incoming[name]),'toolLiteralReferences':sum(r['stage']==name for r in tool_refs),
                       'dependencyDetails':'document-inbound-references.json and tool-references.json',
                       'precondition':'User confirmation; preserve full original; recheck all references and anchors; rewrite source-relative links and tool readers; keep evidence in place',
                       'rollback':'Restore per-file byte backup and original path; revert only this batch reference edits; never overwrite later work',
                       'status':'candidate only; not moved; not a deletion list'})
write_csv(out/'archive-candidates.csv',candidates,list(candidates[0]))

write_json(out/'state.json',{'status':'documentation edits complete; final checks pending','backupRoot':backup.relative_to(root).as_posix(),
                            'existingDocsEdited':len(edits),'stageInventory':len(rows),'stageBodyReviewed':sum(p.name in notes for p in stages),
                            'physicalArchiveCandidates':len(candidates),'actualDeletes':0,'physicalMoves':0,'unityOperations':False})
write_json(out/'environment.json',{'unity':(root/'ProjectSettings/ProjectVersion.txt').read_text(encoding='utf-8-sig'),
                                  'manifestSHA256':sha((root/'Packages/manifest.json').read_bytes()),
                                  'lockSHA256':sha((root/'Packages/packages-lock.json').read_bytes()),
                                  'emberDeclared':json.loads((root/'Packages/manifest.json').read_text(encoding='utf-8-sig'))['dependencies'].get('com.ember'),
                                  'resolvedPackageVersions':[{'path':p.as_posix(),'version':json.loads(p.read_text(encoding='utf-8-sig'))['version']} for p in (root/'Library/PackageCache').glob('com.ember@*/package.json')],
                                  'mode':'consumer; static documentation and source reading only; no Unity or website calls'})
print(json.dumps({'edited':len(edits),'stageInventory':len(rows),'stageReviewed':sum(p.name in notes for p in stages),'archiveCandidates':len(candidates),'backupRoot':str(backup)},ensure_ascii=True))
