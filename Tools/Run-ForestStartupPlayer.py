"""Native regression of the dynamic local start using only the existing input mailbox."""
import gzip,json,os,shutil,subprocess,time,uuid
from pathlib import Path
workspace=Path(__file__).resolve().parents[1]
root=workspace/'.utmp/stage2-forest-startup-20261029'/('player-'+uuid.uuid4().hex);root.mkdir()
exe=workspace/'Builds/Windows64/Stage2-ForestStartup-R2-20261029/Windward.exe'
args=[str(exe),'-force-d3d11','-screen-width','960','-screen-height','540','-screen-fullscreen','0','-windward-authoring-probe','-windward-s8-root',str(root),'-windward-s8-driver','-logFile',str(root/'player.log')]
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=subprocess.Popen(args,cwd=workspace,startupinfo=startup)
result=dict(root=str(root),pid=process.pid,args=args);records=[]
def read(path,timeout=60):
    until=time.monotonic()+timeout
    while time.monotonic()<until:
        if path.exists():
            try:return json.loads(path.read_text(encoding='utf-8-sig'))
            except (ValueError,PermissionError):pass
        if process.poll() is not None:raise RuntimeError('Player exited early: '+str(process.returncode))
        time.sleep(.04)
    raise TimeoutError(str(path))
counter=0
def send(steps):
    global counter
    counter+=1;identifier='startup-'+str(counter)
    temp=root/'delta-command.tmp';temp.write_text(json.dumps(dict(id=identifier,steps=steps)),encoding='utf-8');os.replace(temp,root/'delta-command.json')
    d=read(root/(identifier+'.result.json'),20);records.append(d)
    if not d['driverCompleted']:raise RuntimeError(d['failure'])
    return d['trace'][-1]['sample']
def keys(values,seconds,label):return dict(action='keys',keys=values,seconds=seconds,label=label)
def escape(label,prefix=None):
    stable=send((prefix or [])+[keys([],0,label+'-ready'),keys(['A','Space'],.18,label+'-jump'),keys(['D'],.12,label+'-brake'),keys([],2.5,label+'-stable')])
    first=next(row['sample'] for row in records[-1]['trace'] if row['label']==label+'-ready')
    return dict(first=first,stable=stable,passed=first['deaths']==0 and first['state']!='life.dead' and stable['deaths']==0 and stable['ground'] and stable['state']!='life.dead' and 61<stable['y']<65 and 111<stable['x']<113.74 and first['RunId']==stable['RunId'] and first['playerIdentity']==stable['playerIdentity'])
try:
    result['entry']=read(root/'authoring-entry.json')
    if result['entry']['result']!='READY':raise RuntimeError(result['entry'])
    result['newGame']=escape('new')
    result['continued']=escape('continued',[dict(action='reload-level',seconds=.06,label='save-return-continue')])
    result['menu']=send([dict(action='return',seconds=.3,label='return-menu')])
    samples=[r['sample'] for d in records for r in d['trace']]
    result['maxPlayers']=max(r['playerCount'] for r in samples)
    result['errors']=list({r['roomError'] for r in samples if r.get('roomError')})
    result['passed']=result['newGame']['passed'] and result['continued']['passed'] and result['newGame']['first']['RunId']==result['continued']['first']['RunId'] and result['menu']['playerCount']==0 and result['maxPlayers']==1 and not result['errors']
    (root/'delta-command.json').write_text(json.dumps(dict(id='quit',steps=[dict(action='quit')])),encoding='utf-8')
    result['exitCode']=process.wait(timeout=60)
    result['passed'] &= result['exitCode']==0
except Exception as error:
    result['failure']=repr(error);result['passed']=False;result['exitCode']=process.poll()
    if process.poll() is None:
        try:
            (root/'delta-command.json').write_text(json.dumps(dict(id='quit-after-failure',steps=[dict(action='quit')])),encoding='utf-8')
            result['exitCode']=process.wait(timeout=30)
        except Exception as quit_error:result['quitFailure']=repr(quit_error)
finally:
    (root/'summary.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
    evidence=workspace/'docs/implementation/evidence/stage2-forest-startup-20261029'/root.name
    shutil.copytree(root,evidence,ignore=shutil.ignore_patterns('*.result.json','.writer.lock'))
    for p in root.glob('*.result.json'):
        with p.open('rb') as src,gzip.open(evidence/(p.name+'.gz'),'wb') as dst:shutil.copyfileobj(src,dst)
print(json.dumps({k:v for k,v in result.items() if k not in ['args','newGame','reload','continued','menu']},ensure_ascii=False))
