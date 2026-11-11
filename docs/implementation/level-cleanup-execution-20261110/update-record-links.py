"""Preserve historical statements while pointing file links to current assets or backups."""
import pathlib,json,gzip,re,os,urllib.parse,hashlib,shutil
ROOT=pathlib.Path.cwd().resolve();O=ROOT/'docs/implementation/level-cleanup-execution-20261110';P=ROOT/'docs/implementation/level-cleanup-manifest-20261110'
s=json.loads((O/'execution-state.json').read_text(encoding='utf-8'));backup=ROOT/s['backupRoot'];deletes=json.loads((O/'approved-delete-assets.json').read_text(encoding='utf-8'));moves=json.loads((O/'approved-shared-moves.json').read_text(encoding='utf-8'));targets={str((ROOT/x['path']).resolve()).lower():backup/x['path'] for x in deletes};targets.update({str((ROOT/x['metaPath']).resolve()).lower():backup/x['metaPath'] for x in deletes});targets.update({str((ROOT/x['source']).resolve()).lower():ROOT/x['target'] for x in moves});targets.update({str((ROOT/x['metaSource']).resolve()).lower():ROOT/x['metaTarget'] for x in moves})
for x in json.loads((O/'actual-cache-deletions.json').read_text(encoding='utf-8-sig')):targets[str((ROOT/x['path']).resolve()).lower()]=backup/x['path']
for p in json.loads((O/'actual-empty-folder-deletions.json').read_text(encoding='utf-8'))['deleted']:
 targets[str((ROOT/p).resolve()).lower()]=backup/p
 targets[str((ROOT/(p+'.meta')).resolve()).lower()]=backup/(p+'.meta')
editbackup=ROOT/'.utmp/level-cleanup-execution-20261110/document-before';records=[]
def ph(p):return pathlib.Path('\\\\?\\'+str(p.resolve()))
guidby={x['path']:x['guid'] for x in deletes};shortcopies=[]
mdlink=re.compile(r'(?P<prefix>\]\()(?P<url><[^>\n]+>|[^)\n]+)(?P<suffix>\))')
htmlink=re.compile(r'(?P<prefix>\b(?:href|src)\s*=\s*["\'])(?P<url>[^"\']+)(?P<suffix>["\'])',re.I)
def change(p,match):
 raw=match['url'];angled=raw.startswith('<') and raw.endswith('>');u=raw[1:-1] if angled else raw
 if '://' in u or u.startswith(('#','data:')):return match.group(0)
 fragment='';base=u
 if '#' in u:base,frag=u.split('#',1);fragment='#'+frag
 if '?' in base:return match.group(0)
 try:t=(p.parent/urllib.parse.unquote(base)).resolve()
 except (OSError,ValueError):return match.group(0)
 dest=targets.get(str(t).lower())
 if not dest:return match.group(0)
 if not ph(dest).exists():raise RuntimeError('Preserved link target missing: '+str(dest))
 if len(str(dest))>=240:
  original=dest;row=next(x for x in deletes if (backup/x['path'])==dest or (backup/x['metaPath'])==dest);source=row['path'];alias=backup.parent/'link-targets'/(guidby[source]+pathlib.Path(source).suffix);alias.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ph(backup/source),alias);shutil.copy2(ph(backup/row['metaPath']),pathlib.Path(str(alias)+'.meta'));dest=pathlib.Path(str(alias)+'.meta') if original==(backup/row['metaPath']) else alias
  shortcopies.append({'original':original.relative_to(ROOT).as_posix(),'alias':dest.relative_to(ROOT).as_posix(),'sha256':hashlib.sha256(dest.read_bytes()).hexdigest()})
 rel=os.path.relpath(dest,p.parent).replace('\\','/')+fragment
 return match['prefix']+('<'+rel+'>' if angled or ' ' in rel else rel)+match['suffix']
for root,dirs,files in os.walk(ROOT/'docs'):
 dirs[:]=[d for d in dirs if d not in ['node_modules','dist','.git','.next']]
 for name in files:
  p=pathlib.Path(root)/name
  if p.suffix.lower() not in ['.md','.html','.htm'] or p.is_relative_to(O):continue
  raw=p.read_bytes()
  try:t=raw.decode('utf-8-sig')
  except UnicodeError:continue
  pattern=mdlink if p.suffix=='.md' else htmlink;new=pattern.sub(lambda m:change(p,m),t)
  if t==new:continue
  rel=p.relative_to(ROOT);dest=editbackup/rel;dest.parent.mkdir(parents=True,exist_ok=True)
  if not dest.exists():dest.write_bytes(raw)
  p.write_bytes(new.encode('utf-8'))
  records.append({'path':rel.as_posix(),'backup':dest.relative_to(ROOT).as_posix(),'beforeSHA256':hashlib.sha256(raw).hexdigest(),'afterSHA256':hashlib.sha256(p.read_bytes()).hexdigest(),'action':'只调整实际文件链接：活共享资源指向新位置，历史已删资产指向本批原件备份；历史结论与JSON不改'})
records=[]
for dest in editbackup.rglob('*'):
 if not dest.is_file():continue
 rel=dest.relative_to(editbackup);p=ROOT/rel
 records.append({'path':rel.as_posix(),'backup':dest.relative_to(ROOT).as_posix(),'beforeSHA256':hashlib.sha256(dest.read_bytes()).hexdigest(),'afterSHA256':hashlib.sha256(p.read_bytes()).hexdigest(),'action':'仅文档文件链接转向当前共享位置或清理原件备份；历史文字/JSON不改'})
(O/'historical-document-link-edits.json').write_text(json.dumps(records,ensure_ascii=False,indent=2),encoding='utf-8');(O/'long-path-archive-link-aliases.json').write_text(json.dumps(shortcopies,ensure_ascii=False,indent=2),encoding='utf-8');print('updated link files',len(records))
