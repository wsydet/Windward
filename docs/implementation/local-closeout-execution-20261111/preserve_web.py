"""Preserve retired web source plus Git; copy the existing public launcher without running it."""
import hashlib,json,os,zipfile
from pathlib import Path

R=Path.cwd();O=R/'docs/implementation/local-closeout-execution-20261111'
state=json.loads((O/'state.json').read_text(encoding='utf-8'));B=R/state['backupRoot']/'web-source'
B.mkdir(parents=True,exist_ok=True)
H=lambda b:hashlib.sha256(b).hexdigest()
results=[]
for name in ['RoomTerrainLab','RoomOverlapLab']:
    source=R/'docs/Tools'/name;archive=B/(name+'.zip');assert not archive.exists()
    files=[];empty=[]
    for p in sorted(source.rglob('*')):
        assert not p.is_symlink() and not os.path.isjunction(p),'Stop at unexpected external link'
        if p.is_dir():
            if not any(p.iterdir()):empty.append(p.relative_to(source).as_posix()+'/')
        elif p.is_file():
            data=p.read_bytes();files.append({'path':p.relative_to(source).as_posix(),'bytes':len(data),'sha256':H(data),'mtimeNs':p.stat().st_mtime_ns})
    with zipfile.ZipFile(archive,'w',compression=zipfile.ZIP_DEFLATED,compresslevel=6) as z:
        for x in files:
            p=source/x['path'];data=p.read_bytes();assert H(data)==x['sha256'];z.writestr(x['path'],data)
        for name_empty in empty:z.writestr(name_empty,b'')
    with zipfile.ZipFile(archive) as z:
        assert z.testzip() is None
        assert set(z.namelist())=={x['path'] for x in files}|set(empty)
        for x in files:
            assert H(z.read(x['path']))==x['sha256']
            assert H((source/x['path']).read_bytes())==x['sha256']
    manifest={'source':source.relative_to(R).as_posix(),'archive':archive.relative_to(R).as_posix(),'files':files,'emptyDirectories':empty,
              'includesNestedGit':any(x['path'].startswith('.git/') for x in files),'shaReadbackVerified':True,'sourceUnchangedAfterArchive':True}
    (O/(source.name+'-source-manifest.json')).write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    results.append({'source':manifest['source'],'archive':manifest['archive'],'files':len(files),'originalBytes':sum(x['bytes'] for x in files),'zipBytes':archive.stat().st_size,
                    'includesNestedGit':manifest['includesNestedGit'],'shaReadbackVerified':True,'sourceStillInPlace':True})

old=R/'docs/Tools/RoomTerrainLab/Start-Lab.cmd';new=R/'docs/Tools/RoomTerrainLabMiaoda/Start-Lab.cmd';assert not new.exists()
data=old.read_bytes();assert b'https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3' in data
new.write_bytes(data);assert new.read_bytes()==data
comparisons=[]
for p in sorted((R/'docs/Tools/RoomTerrainLab/web').glob('*.json')):
    counterpart=R/'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data'/p.name
    left=H(p.read_bytes());right=H(counterpart.read_bytes()) if counterpart.is_file() else None
    comparisons.append({'oldSource':p.relative_to(R).as_posix(),'currentSource':counterpart.relative_to(R).as_posix() if counterpart.is_file() else None,
                        'oldSHA256':left,'currentSHA256':right,'identical':left==right if right else False,
                        'decision':'preserve both identities; do not overwrite current with historical data'})
(O/'web-shared-data-comparison.json').write_text(json.dumps(comparisons,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
result={'sourceArchives':results,'publicLauncher':new.relative_to(R).as_posix(),'publicLauncherSHA256':H(data),
        'oldLauncherRetainedForCompatibility':True,'launcherExecuted':False,'webSourceRemoved':False,'sharedJsonCompared':len(comparisons),
        'sharedJsonIdentical':sum(x['identical'] for x in comparisons),'currentMiaodaDataModified':False,'gitCommandsAgainstNestedRepositories':False}
(O/'web-preservation.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'archives':results,'publicLauncher':result['publicLauncher'],'jsonCompared':len(comparisons),'jsonIdentical':result['sharedJsonIdentical']},ensure_ascii=True))
