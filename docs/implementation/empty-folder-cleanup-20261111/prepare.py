"""Classify approved empty folders, preserve exact meta bytes and snapshot all retained files."""
import pathlib,os,json,hashlib,shutil,datetime,gzip,csv
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/empty-folder-cleanup-20261111';a=json.loads((O/'audit.json').read_text(encoding='utf-8'));ui=json.loads((O/'current-ui-template.json').read_text(encoding='utf-8'));assert not ui['error']
def ph(p):return pathlib.Path('\\\\?\\'+os.path.abspath(p))
stamp=datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).strftime('%Y%m%d-%H%M%S');B=R/'.utmp'/('empty-folder-cleanup-approved-'+stamp);assert not B.exists();B.mkdir(parents=True);rows=[]
for x in a['folders']:
 p=x['path'];reason=None
 if p=='Assets/Plugins' or p.startswith('Assets/Plugins/'):reason='OdinVisualDesignerConfig.savePath points to Saved; retain target and ancestors'
 elif p.startswith(ui['modulesRoot']+'/'):reason='Current EUI module/template directory schema, validated by EUIModuleTemplateService.Scan'
 elif p=='Assets/Game/UI/Runtime/DevCenterSmoke' or p.startswith('Assets/Game/UI/Runtime/DevCenterSmoke/'):reason='Code output counterpart for currently discovered DevCenterSmoke UI module under configured businessCodeRoot'
 elif p=='Assets/Game/Development/Windward/LevelAuthoring':reason='Current WindwardAuthoringAssets.Root and RoomCreator accepted creation root; retain the root, remove retired child shells'
 else:reason=None
 row=dict(x,decision='keep' if reason else 'delete',reason=reason or ('Retired Windward input/source alias; real assets moved, no current folder object dependency' if '/Development/Windward/' in p or p=='Assets/GameResource/Levels' else 'No current folder GUID dependency or configured output purpose; only template snapshots/history or no references'))
 meta=ph(R/(p+'.meta'));assert meta.is_file();data=meta.read_bytes();row['metaSHA256']=hashlib.sha256(data).hexdigest();dest=ph(B/'before'/(p+'.meta'));dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(meta,dest);assert dest.read_bytes()==data;rows.append(row)
deletes=[x for x in rows if x['decision']=='delete'];assert len(rows)==48 and len(deletes)==28,(len(rows),len(deletes))
nonmeta=[]
for base in ['Assets','ProjectSettings','Packages','Tools']:
 for p in ph(R/base).rglob('*'):
  if not p.is_file():continue
  # No package cache; direct manifests and current project settings/tool source protected.
  rel=pathlib.Path(os.path.relpath(p,ph(R))).as_posix();nonmeta.append({'path':rel,'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
(O/'before-files.json.gz').write_bytes(gzip.compress(json.dumps(nonmeta,ensure_ascii=False).encode()));(O/'decisions.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8');(O/'delete-folders.json').write_text(json.dumps(sorted(deletes,key=lambda x:(-x['path'].count('/'),x['path'])),ensure_ascii=False,indent=2),encoding='utf-8');(O/'keep-folders.json').write_text(json.dumps([x for x in rows if x['decision']=='keep'],ensure_ascii=False,indent=2),encoding='utf-8')
with (O/'decisions.csv').open('w',encoding='utf-8-sig',newline='') as f:
 w=csv.DictWriter(f,fieldnames=['path','guid','decision','reason','metaSHA256']);w.writeheader();w.writerows({k:x[k] for k in w.fieldnames} for x in rows)
s={'status':'backed up; current Unity dependency gate pending','backupRoot':B.relative_to(R).as_posix(),'reviewedFolders':48,'plannedFolderDeletes':28,'keptFolders':20,'protectedFiles':len(nonmeta),'deletionStarted':False};(O/'state.json').write_text(json.dumps(s,ensure_ascii=False,indent=2),encoding='utf-8');(B/'decisions.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(s,ensure_ascii=False))
