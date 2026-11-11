"""Authorized three-theme isolated Player loading/continue smoke checks; no route or exit investigation."""
import gzip,json,shutil,subprocess,time,uuid
from pathlib import Path

workspace=Path(__file__).resolve().parents[1]
evidence=workspace/'docs/implementation/evidence/stage2-connection-closure-20261031'
plan_path=evidence/('build-plan-r2.json' if (evidence/'build-plan-r2.json').exists() else 'build-plan-r1.json')
plan=json.loads(plan_path.read_text(encoding='utf-8-sig'))
exe=workspace/plan['output']
if not exe.is_file():raise RuntimeError('Expected completed AllThemes Windows build: '+str(plan_path))
summaries=[]
for selection in plan['levels']:
    root=workspace/'.utmp/stage2-connection-closure-20261031'/('player-'+uuid.uuid4().hex)
    root.mkdir(parents=True)
    args=[str(exe),'-force-d3d11','-screen-width','960','-screen-height','540','-screen-fullscreen','0','-windward-authoring-probe','-windward-authoring-level',selection['LevelId'],'-windward-s8-root',str(root),'-windward-s8-driver','-logFile',str(root/'player.log')]
    (root/'process-start.json').write_text(json.dumps({'args':args,'selection':selection},ensure_ascii=False,indent=2),encoding='utf-8')
    startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
    process=subprocess.Popen(args,cwd=workspace,startupinfo=startup)
    result={'selection':selection,'root':str(root),'pid':process.pid}
    def read_complete(name,timeout=75):
        until=time.monotonic()+timeout
        while time.monotonic()<until:
            path=root/name
            if path.exists():
                try:return json.loads(path.read_text(encoding='utf-8-sig'))
                except (ValueError,PermissionError):pass
            if process.poll() is not None:raise RuntimeError('Player exited early: '+str(process.returncode))
            time.sleep(.2)
        raise TimeoutError(name)
    try:
        entry=read_complete('authoring-entry.json');result['entry']=entry
        if entry['result']!='READY' or entry['level']!=selection['LevelId']:raise RuntimeError('Explicit level did not load: '+str(entry))
        steps=[{'action':'wait','seconds':.6,'label':'loaded','capture':True},
               {'action':'keys','keys':['D'],'seconds':.06,'label':'input'},
               {'action':'keys','keys':[],'seconds':.6,'label':'stable','capture':True},
               {'action':'reload-level','seconds':.8,'label':'save-return-continue'},
               {'action':'keys','keys':['A'],'seconds':.06,'label':'continue-input'},
               {'action':'keys','keys':[],'seconds':.6,'label':'continue-stable','capture':True},
               {'action':'return','seconds':.5,'label':'return-menu'}]
        (root/'delta-command.json').write_text(json.dumps({'id':'all-theme','steps':steps}),encoding='utf-8')
        driver=read_complete('all-theme.result.json');result['driverCompleted']=driver['driverCompleted'];result['driverFailure']=driver['failure']
        trace=driver['trace'];labels={row['label']:row['sample'] for row in trace}
        result['byLabel']={label:{key:value.get(key) for key in ['room','roomContent','RunId','level','x','y','ground','playerIdentity','playerCount','deaths','roomError','error']} for label,value in labels.items()}
        active=[row['sample'] for row in trace if row['sample'].get('room')]
        result['maxPlayers']=max((row['playerCount'] for row in active),default=0)
        result['maxDeaths']=max((row['deaths'] for row in active),default=0)
        result['roomErrors']=sorted({row['roomError'] for row in active if row['roomError']})
        result['scenarioPassed']=bool(driver['driverCompleted'] and not driver['failure'] and not result['roomErrors'] and result['maxPlayers']==1 and result['maxDeaths']==0
            and labels['loaded']['room']==selection['room'] and labels['loaded']['ground']
            and labels['stable']['room']==selection['room'] and labels['stable']['ground']
            and labels['loaded']['playerIdentity']==labels['stable']['playerIdentity']
            and labels['loaded']['RunId']==labels['continue-stable']['RunId']
            and labels['continue-stable']['room']==selection['room'] and labels['continue-stable']['ground']
            and set(labels['loaded']['roomContent'])==set(labels['continue-stable']['roomContent'])
            and labels['return-menu']['playerCount']==0 and labels['return-menu']['room'] is None)
        (root/'delta-command.json').write_text(json.dumps({'id':'quit','steps':[{'action':'quit'}]}),encoding='utf-8')
        result['exitCode']=process.wait(timeout=60);result['passed']=result['scenarioPassed'] and result['exitCode']==0
    except Exception as error:
        result['failure']=repr(error);result['exitCode']=process.poll();result['passed']=False
    finally:
        if process.poll() is None:
            (root/'delta-command.json').write_text(json.dumps({'id':'cleanup-quit','steps':[{'action':'quit'}]}),encoding='utf-8')
            try:result['cleanupExitCode']=process.wait(timeout=45)
            except subprocess.TimeoutExpired:result['cleanupExitCode']=None
        (root/'summary.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
        destination=evidence/root.name;shutil.copytree(root,destination,ignore=shutil.ignore_patterns('all-theme.result.json'))
        raw=root/'all-theme.result.json'
        if raw.exists():
            with raw.open('rb') as source,gzip.open(destination/(raw.name+'.gz'),'wb') as target:shutil.copyfileobj(source,target)
    summaries.append({key:value for key,value in result.items() if key!='byLabel'})
    print(json.dumps(summaries[-1],ensure_ascii=False),flush=True)
    if process.poll() is None:break
summary=evidence/('player-three-theme-'+uuid.uuid4().hex+'.json');summary.write_text(json.dumps(summaries,ensure_ascii=False,indent=2),encoding='utf-8')
print(str(summary),flush=True)
