"""Retarget actual Markdown file links; preserve historical prose, frozen data and evidence."""
import pathlib,json,os,re,urllib.parse,hashlib,runpy
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/development-layout-execution-20261110';state=json.loads((O/'state.json').read_text(encoding='utf-8'));B=R/state['backupRoot'];ms=json.loads((O/'approved-root-moves.json').read_text(encoding='utf-8'));baseline=json.loads((R/'.utmp/ember-doc-maintenance/development-layout-before.json').read_text(encoding='utf-8'));edits=[]
def remap(p):
 for x in ms:
  if p==x['source'] or p.startswith(x['source']+'/'):return x['target']+p[len(x['source']):]
 return p
def write(p,old,new,reason):
 dest=B/'document-before'/p.relative_to(R);dest.parent.mkdir(parents=True,exist_ok=True)
 if not dest.exists():dest.write_bytes(old)
 p.write_bytes(new);edits.append({'path':p.relative_to(R).as_posix(),'backup':dest.relative_to(R).as_posix(),'reason':reason,'beforeSHA256':hashlib.sha256(dest.read_bytes()).hexdigest(),'afterSHA256':hashlib.sha256(new).hexdigest()})
pattern=re.compile(r'(!?\[[^\]\n]*\]\(\s*)(<[^>\n]+>|[^\s)]+)')
for doc in baseline['documents']:
 name=doc['path']
 if not name.startswith('docs/') or not name.endswith(('.md','.mdx')) or '/Tools/' in name:continue
 p=R/name
 if not p.exists():continue
 old=p.read_bytes();text=old.decode('utf-8-sig');count=[0]
 def replace(m):
  target=m[2].strip('<>')
  if urllib.parse.urlsplit(target).scheme or target.startswith(('#','//')):return m[0]
  bare=target.split('#',1)[0].split('?',1)[0];suffix=target[len(bare):];absolute=os.path.abspath(R/bare.lstrip('/') if bare.startswith('/') else p.parent/urllib.parse.unquote(bare).replace('\\','/'))
  try:local=pathlib.Path(absolute).relative_to(R).as_posix()
  except ValueError:return m[0]
  mapped=remap(local)
  if mapped==local:return m[0]
  assert (R/mapped).exists(),mapped
  new=os.path.relpath(R/mapped,p.parent).replace('\\','/')+suffix;count[0]+=1;return m[1]+('<'+new+'>' if ' ' in new else new)
 new=pattern.sub(replace,text)
 if count[0]:write(p,old,new.encode('utf-8'),'retarget '+str(count[0])+' actual Unity asset links')
notice='> 2026-11-10 最新目录接续：已按确认方案完成18个目录迁移，正式内容位于 `Assets/Game/Levels/Windward`；美术、Review、参考与制作来源已按用途归类。原记录的布局/身份/资格不变，历史路径及早期待执行状态以[目录整理执行记录](../development-layout-execution-20261110/README.md)和逐项迁移日志接续。\n\n'
for name in ['docs/implementation/project-file-view-20261110/README.md','docs/implementation/level-cleanup-execution-20261110/README.md','docs/implementation/development-layout-proposal-20261110/README.md']:
 p=R/name;old=p.read_bytes();text=old.decode('utf-8-sig');first,rest=text.split('\n',1);write(p,old,(first+'\n\n'+notice+rest.lstrip('\n')).encode('utf-8'),'append authoritative layout handoff')
# Keep one row per changed document, including its original pre-task backup.
unique={x['path']:x for x in edits};(O/'document-edits.json').write_text(json.dumps(list(unique.values()),ensure_ascii=False,indent=2),encoding='utf-8');print('Backed up and updated '+str(len(unique))+' documents')
