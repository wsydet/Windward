"""Move fully preserved retired web roots into history; rewrite six mutable incoming links."""
import ast,hashlib,json,os,re
from pathlib import Path
from urllib.parse import unquote,urlsplit

R=Path.cwd();O=R/'docs/implementation/local-closeout-execution-20261111'
load=lambda p:json.loads(p.read_text(encoding='utf-8'))
H=lambda b:hashlib.sha256(b).hexdigest()
state=load(O/'state.json');B=R/state['backupRoot'];backups=load(O/'backup-manifest.json');known={x['path']:x for x in backups}
actions=load(O/'document-actions.json');web=load(O/'web-preservation.json')
moves={f'docs/Tools/{n}':f'docs/archive/web-sources/{n}' for n in ['RoomTerrainLab','RoomOverlapLab']}
for old,new in moves.items():
    assert (R/old).is_dir() and not (R/new).exists()
    for path in [R/old,R/new]:Path(os.path.abspath(path)).relative_to(R)
    assert not (R/old).is_symlink() and not os.path.isjunction(R/old)
assert load(O/'miaoda-old-source-readers.json')==[]
assert not any(x['frozenEvidence'] for x in load(O/'web-remaining-markdown-references.json'))

# Reuse only parsed pure URL helper definitions; do not import or execute the cleanup script.
tree=ast.parse((O/'execute.py').read_text(encoding='utf-8'))
helpers=ast.Module(body=[x for x in tree.body if isinstance(x,ast.FunctionDef) and x.name in ('mask','spans','resolve')],type_ignores=[])
env={'R':R,'re':re,'os':os,'urlsplit':urlsplit,'unquote':unquote}
exec(compile(helpers,'archive-url-helpers','exec'),env)
spans=env['spans'];resolve=env['resolve']
def remap(path):
    for old,new in moves.items():
        if path==old or path.startswith(old+'/'):return new+path[len(old):]
    return path
def rewrite(name,newname,data):
    text=data.decode('utf-8');patches=[]
    for start,end,raw in spans(text):
        t=raw.strip('<>')
        if t.startswith(('#','//')) or urlsplit(t).scheme:continue
        dest=resolve(name,t)
        if not dest:continue
        target=remap(dest)
        # The current preview page should launch the maintained public entry directly.
        if name=='docs/implementation/room-terrain-edge-preview-20261102.md' and dest.endswith('RoomTerrainLab/Start-Lab.cmd'):
            target='docs/Tools/RoomTerrainLabMiaoda/Start-Lab.cmd'
        if target==dest and newname==name:continue
        base=re.split(r'[#?]',t,maxsplit=1)[0];suffix=t[len(base):]
        value=('/'+target if t.startswith('/') else os.path.relpath(R/target,(R/newname).parent).replace('\\','/')).replace(' ','%20')+suffix
        replacement='<'+value+'>' if raw.startswith('<') else value
        if replacement!=raw:patches.append({'start':start,'end':end,'old':raw,'new':replacement})
    for x in sorted(patches,key=lambda x:x['start'],reverse=True):text=text[:x['start']]+x['new']+text[x['end']:]
    return text.encode('utf-8'),patches
plans=[]
for p in (R/'docs').rglob('*.md'):
    name=p.relative_to(R).as_posix()
    if '/.git/' in name or '/evidence/' in name or name.endswith('historical-progress-index-20261111.md') or O in p.parents:continue
    if name.startswith('docs/Tools/') and not any(name.startswith(x+'/') for x in moves):continue
    data=p.read_bytes();newname=remap(name);new,patches=rewrite(name,newname,data)
    if patches:
        if name not in known:
            backup=B/name;backup.parent.mkdir(parents=True,exist_ok=True);backup.write_bytes(data);assert backup.read_bytes()==data
            record={'path':name,'backup':backup.relative_to(R).as_posix(),'sha256':H(data),'bytes':len(data)};backups.append(record);known[name]=record
        plans.append({'source':name,'destination':newname,'beforeSHA256':H(data),'afterSHA256':H(new),'patches':patches,'data':new})

move_log=[]
for old,new in moves.items():
    name=Path(old).name;manifest=load(O/(name+'-source-manifest.json'))
    for x in manifest['files']:
        assert H((R/old/x['path']).read_bytes())==x['sha256'],x['path']
    dest=R/new;dest.parent.mkdir(parents=True,exist_ok=True)
    # Both absolute paths checked within project; one same-volume rename, no recursive deletion.
    os.rename(R/old,dest)
    for x in manifest['files']:assert H((dest/x['path']).read_bytes())==x['sha256']
    move_log.append({'source':old,'destination':new,'files':len(manifest['files']),'originalBytes':sum(x['bytes'] for x in manifest['files']),
                     'includesNestedGit':manifest['includesNestedGit'],'verifiedBeforeAndAfterMove':True})
    (O/'web-move-journal.json').write_text(json.dumps(move_log,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
for p in plans:
    path=R/p['destination'];assert H(path.read_bytes())==p['beforeSHA256'];path.write_bytes(p['data'])
    actions.append({'path':p['destination'],'action':'web archive path links only','beforeSHA256':p['beforeSHA256'],'afterSHA256':p['afterSHA256']})
for x in plans:x.pop('data')
(O/'web-link-rewrites.json').write_text(json.dumps(plans,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
(O/'backup-manifest.json').write_text(json.dumps(backups,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
(O/'document-actions.json').write_text(json.dumps(actions,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
web.update(webSourceRemovedFromDailyTools=True,webSourceRemoved=False,retiredWebRootsArchived=True,archiveRoots=moves,oldLauncherRetainedForCompatibility=False,
           oldLauncherPreservedInArchive=True,sourceStillAtOriginalPath=False,onlyMiaodaRemainsUnderDocsTools=True)
for x in web['sourceArchives']:x.update(sourceStillInPlace=False,archiveSourceRoot=moves[x['source']])
(O/'web-preservation.json').write_text(json.dumps(web,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
state.update(status='C1, Markdown archives and retired web root archives executed; final verification pending',retiredWebRootsArchived=2)
(O/'state.json').write_text(json.dumps(state,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'webRootsMoved':len(move_log),'filesMoved':sum(x['files'] for x in move_log),'markdownLinkEdits':len(plans),'remainingToolsRoots':[x.name for x in (R/'docs/Tools').iterdir() if x.is_dir()]},ensure_ascii=True))
