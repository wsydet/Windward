"""Compare document audit baselines and finalize the receipt, without touching game/source files."""
import pathlib,json,collections,hashlib,gzip,subprocess,runpy,urllib.parse,os
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/build-web-cleanup-execution-20261110';D=R/'.utmp/ember-doc-maintenance'
before=json.loads((D/'build-web-execution-before.json').read_text(encoding='utf-8'));after=json.loads((D/'build-web-execution-after.json').read_text(encoding='utf-8'))
key=lambda x:(x['path'],x['target'],x['kind']);a=collections.Counter(key(x) for x in before['issues']);b=collections.Counter(key(x) for x in after['issues']);new=list((b-a).elements());resolved=list((a-b).elements())
result={'mode':'consumer','beforeDocuments':len(before['documents']),'afterDocuments':len(after['documents']),'beforeIssues':len(before['issues']),'afterIssues':len(after['issues']),'newIssues':new,'resolvedIssues':resolved,'strictExitCode':1 if after['issues'] else 0,'baseline':'.utmp/ember-doc-maintenance/build-web-execution-before.json','after':'.utmp/ember-doc-maintenance/build-web-execution-after.json','limitations':'Local Markdown destinations only; no anchor or network check. Existing unrelated issues retained.'}
(O/'document-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');assert not new,'New document link issues: '+repr(new[:20])
p=O/'README.md';t=p.read_text(encoding='utf-8');t+='\n## 文档最终核查\n\n按 ember-doc-maintenance 的 consumer 流程完成前后本地链接核查：原有 '+str(len(before['issues']))+' 项，完成后 '+str(len(after['issues']))+' 项，新增0。strict 因既有问题返回非零，未扩大范围清理这些历史问题；见[文档验证](document-verification.json)。本轮只改3份既有文档，均保留原字节备份；新建本目录的索引、恢复脚本和执行证据。\n';p.write_text(t,encoding='utf-8')
# Check every new final Markdown destination, including this just-appended validation link.
helper=runpy.run_path(str(R/'.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'));bad=[];checked=0
for p in O.glob('*.md'):
 for line,target in helper['local_links'](p.read_text(encoding='utf-8')):
  if target.startswith('#') or urllib.parse.urlsplit(target).scheme:continue
  q=pathlib.Path(os.path.abspath(p.parent/urllib.parse.unquote(target.split('#')[0]).replace('\\','/')));checked+=1
  if not q.exists():bad.append({'path':p.name,'line':line,'target':target})
assert not bad,repr(bad);result.update(newMarkdownLocalLinksChecked=checked,newMarkdownMissingTargets=bad);(O/'document-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
state=json.loads((O/'state.json').read_text(encoding='utf-8-sig'));state.update(status='complete; approved cleanup, archive restores, protected-source and document checks passed',documentationVerified=True);(O/'state.json').write_text(json.dumps(state,ensure_ascii=False,indent=2),encoding='utf-8')
out=subprocess.run(['git','status','--short','--untracked-files=all'],capture_output=True,check=True).stdout;(O/'git-status-after.txt.gz').write_bytes(gzip.compress(out));print(json.dumps(result,ensure_ascii=False,indent=2))
