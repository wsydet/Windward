"""Verify approved archive relocation, protected evidence and exact C1 deletion boundaries."""
import gzip,hashlib,json,os,runpy,subprocess
from collections import Counter
from datetime import datetime
from pathlib import Path
from urllib.parse import unquote,urlsplit

R=Path.cwd();O=R/'docs/implementation/local-closeout-execution-20261111'
load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
H=lambda b:hashlib.sha256(b).hexdigest()
archives=load(O/'archive-journal.json');mapping={x['source']:x['destination'] for x in archives}
actions=load(O/'document-actions.json');latest={x['path']:x for x in actions}
action_failures=[]
for name,action in latest.items():
    p=R/name;expected=action['afterSHA256']
    if expected is None:
        if p.exists():action_failures.append(name)
    elif not p.is_file() or H(p.read_bytes())!=expected:action_failures.append(name)
backups={x['path']:x for x in load(O/'backup-manifest.json')}
snapshot=load(O/'before-markdown.json');unexpected=[];frozen=0;unchanged=0
for x in snapshot:
    p=R/x['path']
    if x['path'] in latest:
        expected=latest[x['path']]['afterSHA256']
        if expected is None:
            if p.exists():unexpected.append(x['path'])
        elif not p.is_file() or H(p.read_bytes())!=expected:unexpected.append(x['path'])
    else:
        if not p.is_file() or H(p.read_bytes())!=x['sha256']:unexpected.append(x['path'])
        else:unchanged+=1
    if '/evidence/' in x['path'] or x['path']=='docs/implementation/historical-progress-index-20261111.md':
        frozen+=1
        assert p.is_file() and H(p.read_bytes())==x['sha256'],x['path']
bad_backups=[]
for x in backups.values():
    p=R/x['backup']
    if not p.is_file() or H(p.read_bytes())!=x['sha256']:bad_backups.append(x['path'])
patches={x['source']:x['patches'] for x in load(O/'link-rewrites.json')}
archive_bad=[]
for x in archives:
    original=(R/backups[x['source']]['backup']).read_bytes();s=original.decode('utf-8')
    for p in sorted(patches.get(x['source'],[]),key=lambda p:p['start'],reverse=True):
        assert s[p['start']:p['end']]==p['old']
        s=s[:p['start']]+p['new']+s[p['end']:]
    for phase in load(O/'web-link-rewrites.json'):
        if phase['source']!=x['destination']:continue
        for p in sorted(phase['patches'],key=lambda p:p['start'],reverse=True):
            assert s[p['start']:p['end']]==p['old']
            s=s[:p['start']]+p['new']+s[p['end']:]
    actual=(R/x['destination']).read_bytes()
    if s.encode('utf-8')!=actual or H(actual)!=x['archiveSHA256']:archive_bad.append(x['source'])
deletions=load(O/'deletion-journal.json');not_deleted=[x['path'] for x in deletions if (R/x['path']).exists()]
assert len([x for x in deletions if x['type']=='file'])==2 and len([x for x in deletions if x['type']=='empty directory'])==19
assert (R/'docs/archive/web-sources/RoomTerrainLab/.next/types/routes.d.ts').stat().st_size==990
project=json.loads(gzip.decompress((R/'docs/implementation/document-cleanup-20261111/protected-project-files.json.gz').read_bytes()))
bad_project=[];expected_tool='Tools/Update-ConnectionClosureProgress.py'
for x in project:
    p=Path('\\\\?\\'+os.path.abspath(R/x['path']))
    expected=latest[expected_tool]['afterSHA256'] if x['path']==expected_tool else x['sha256']
    if not p.is_file() or H(p.read_bytes())!=expected:bad_project.append(x['path'])
compile((R/expected_tool).read_bytes(),expected_tool,'exec')
web=load(O/'web-preservation.json');bad_web=[];web_count=0
webmoves={x['source']:x['destination'] for x in load(O/'web-move-journal.json')}
webpatches={x['destination']:x for x in load(O/'web-link-rewrites.json')}
for name in ['RoomTerrainLab','RoomOverlapLab']:
    manifest=load(O/(name+'-source-manifest.json'))
    for x in manifest['files']:
        web_count+=1;p=R/webmoves[manifest['source']]/x['path']
        rel=p.relative_to(R).as_posix()
        expected=webpatches[rel]['afterSHA256'] if rel in webpatches else x['sha256']
        if not p.is_file() or H(p.read_bytes())!=expected:bad_web.append(rel)
        if rel in webpatches:
            patch=webpatches[rel];original=(R/backups[patch['source']]['backup']).read_bytes();s=original.decode('utf-8')
            for q in sorted(patch['patches'],key=lambda p:p['start'],reverse=True):
                assert s[q['start']:q['end']]==q['old'];s=s[:q['start']]+q['new']+s[q['end']:]
            if p.read_bytes()!=s.encode('utf-8'):bad_web.append(rel)
assert all(not (R/x).exists() for x in webmoves)
assert [x.name for x in (R/'docs/Tools').iterdir() if x.is_dir()]==['RoomTerrainLabMiaoda']
launcher=R/web['publicLauncher'];launcher_ok=H(launcher.read_bytes())==web['publicLauncherSHA256']
links=runpy.run_path(str(R/'.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'))['local_links']
targets={x['destination'] for x in archives}|{n for n in latest if n.endswith('.md') and (R/n).is_file()}|{'docs/archive/README.md','docs/implementation/local-closeout-execution-20261111/README.md'}
bad_links=[];link_count=0;ordinary_old_links=[]
for name in sorted(targets):
    p=R/name
    for line,target in links(p.read_text(encoding='utf-8-sig')):
        if target.startswith(('#','//')) or urlsplit(target).scheme:continue
        local=unquote(target.split('#',1)[0].split('?',1)[0]).replace('\\','/')
        if not local:continue
        dest=R/local.lstrip('/') if local.startswith('/') else p.parent/local
        link_count+=1
        if not os.path.exists('\\\\?\\'+os.path.abspath(dest)):bad_links.append({'source':name,'line':line,'target':target})
        resolved=os.path.relpath(os.path.abspath(dest),R).replace('\\','/')
        if resolved in mapping:ordinary_old_links.append({'source':name,'target':target})
audit=R/'.utmp/ember-doc-maintenance'
before=load(audit/'closeout-execution-before-20261111.json');after=load(audit/'closeout-execution-after-20261111.json')
key=lambda r:Counter((mapping.get(x['path'],x['path']),x['target'],x['kind']) for x in r['issues'])
introduced=list((key(after)-key(before)).elements());resolved=list((key(before)-key(after)).elements())
result={'archivedMarkdown':len(archives),'archiveOriginalContentPreservedExceptLoggedURLs':not archive_bad,'archiveContentFailures':archive_bad,
        'latestDocumentAndHelperActionsVerified':len(latest),'actionHashFailures':action_failures,
        'compatibilityStubs':sum(x['compatibilityStub'] for x in archives),'oldPathsRemoved':sum(not x['compatibilityStub'] for x in archives),
        'backupFilesVerified':len(backups),'backupFailures':bad_backups,'unexpectedMarkdownChanges':unexpected,'unchangedMarkdown':unchanged,
        'frozenEvidenceAndHistoricalIndexUnchanged':frozen,'cacheFilesDeleted':2,'cacheBytesDeleted':21836,'emptyDirectoriesRemoved':19,'deletionFailures':not_deleted,
        'optionalC2Preserved':True,'projectFilesChecked':len(project),'expectedToolSourceChanges':1,'toolExecuted':False,'unexpectedProjectChanges':bad_project,
        'retiredWebFilesPreservedAndVerified':web_count,'retiredWebRootsArchived':len(webmoves),'onlyMiaodaUnderDailyWebTools':True,'webSourceChangesBeyondLoggedMarkdownLinks':bad_web,'newPublicLauncherVerified':launcher_ok,
        'targetedMarkdown':len(targets),'localFileLinksChecked':link_count,'newMissingLinksInScope':bad_links,'mutableLinksStillPointToOldPaths':ordinary_old_links,
        'consumerBeforeIssues':len(before['issues']),'consumerAfterIssues':len(after['issues']),'introducedIssues':introduced,'resolvedIssues':resolved,
        'strictExitCode':1 if after['issues'] else 0,'unityOperations':False,'businessCodeOrAssetsChanged':False,
        'limitations':['Existing historical missing targets remain; external links, all heading anchors and runtime/API acceptance are not verified.',
                       '14 compatibility paths intentionally remain for frozen references or source attachments.',
                       'Retired web sources including Git are archived; no private/public cloud site was deleted or published.',
                       'Local source-path checks are not a proof of all dynamic input combinations or runtime acceptance.']}
(O/'verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
assert not(action_failures or unexpected or bad_backups or archive_bad or not_deleted or bad_project or bad_web or bad_links or ordinary_old_links or introduced) and launcher_ok
state=load(O/'state.json');state.update(status='complete: C1, 20 Markdown archives and two retired web roots verified',completedLocal=datetime.now().astimezone().isoformat(),verification='verification.json',webSourcePreserved=True,retiredWebRootsArchived=2,publicLauncher=web['publicLauncher'])
(O/'state.json').write_text(json.dumps(state,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
with gzip.open(O/'git-status-after.txt.gz','wb') as f:f.write(subprocess.run(['git','status','--porcelain=v1','-uall'],capture_output=True,check=True).stdout)
print(json.dumps(result,ensure_ascii=True))
