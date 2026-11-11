"""Authorized selected native Rest-to-Crossroad adjacency and isolated continuation."""
import gzip
import json
import shutil
import subprocess
import sys
import time
import uuid
from pathlib import Path

workspace = Path(__file__).resolve().parents[1]
evidence = workspace / 'docs/implementation/evidence/stage2-forest-hub-20261029'
root = workspace / '.utmp/stage2-forest-hub-20261029' / ('player-' + uuid.uuid4().hex)
root.mkdir(parents=True)
build = sys.argv[1] if len(sys.argv) > 1 else 'R1'
if build not in ('R1','R2'):
    raise ValueError('Select the explicit Hub R1 or R2 build')
exe = workspace / f'Builds/Windows64/Stage2-ForestHub-{build}-20261029/Windward.exe'
args = [str(exe), '-force-d3d11', '-screen-width', '960', '-screen-height', '540', '-screen-fullscreen', '0',
        '-windward-authoring-probe', '-windward-s8-root', str(root), '-windward-s8-driver', '-logFile', str(root / 'player.log')]
(root / 'process-start.json').write_text(json.dumps({'args': args}, ensure_ascii=False), encoding='utf-8')
startup = subprocess.STARTUPINFO()
startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
startup.wShowWindow = 0
process = subprocess.Popen(args, cwd=workspace, startupinfo=startup)

def read_complete(path, timeout=60):
    until = time.monotonic() + timeout
    while time.monotonic() < until:
        if path.exists():
            try:
                return json.loads(path.read_text(encoding='utf-8-sig'))
            except (ValueError, PermissionError):
                pass
        if process.poll() is not None:
            raise RuntimeError(f'Player exited early: {process.returncode}')
        time.sleep(.2)
    raise TimeoutError(str(path))

result = {'root': str(root), 'pid': process.pid,
          'scope': 'Rest top to Crossroad original checkpoint, save/continue/menu; no native Crossroad death or complete internal route claim'}
try:
    result['entry'] = read_complete(root / 'authoring-entry.json')
    if result['entry']['result'] != 'READY':
        raise RuntimeError(result['entry'])
    steps = [
        {'action': 'wait', 'seconds': .5, 'label': 'loaded-Rest', 'capture': True},
        {'action': 'keys', 'keys': ['A'], 'seconds': .06, 'label': 'align-original-upper-support'},
        {'action': 'keys', 'keys': [], 'seconds': .25, 'label': 'settle-before-climb'},
        {'action': 'keys', 'keys': ['Space'], 'seconds': .22, 'label': 'jump-original-wall'},
        {'action': 'keys', 'keys': ['D'], 'seconds': .1, 'label': 'release-before-wall-jump'},
        {'action': 'keys', 'keys': ['D','Space'], 'seconds': .26, 'label': 'first-original-wall-jump'},
        {'action': 'keys', 'keys': ['A'], 'seconds': .2, 'label': 'brake-over-original-checkpoint-support'},
        {'action': 'keys', 'keys': [], 'seconds': .6, 'label': 'Crossroad-checkpoint', 'capture': True},
        {'action': 'reload-level', 'seconds': 1, 'label': 'save-return-continue'},
        {'action': 'keys', 'keys': [], 'seconds': .8, 'label': 'continue-stable', 'capture': True},
        {'action': 'return', 'seconds': .5, 'label': 'return-menu'},
    ]
    (root / 'delta-command.json').write_text(json.dumps({'id': 'forest-hub', 'steps': steps}), encoding='utf-8')
    driver = read_complete(root / 'forest-hub.result.json', 65)
    result['driverCompleted'] = driver['driverCompleted']
    result['driverFailure'] = driver['failure']
    traces = [row['sample'] for row in driver['trace'] if row['sample'].get('room')]
    result['rooms'] = sorted({row['room'] for row in traces})
    result['maxPlayers'] = max((row['playerCount'] for row in traces), default=0)
    result['maxDeaths'] = max((row['deaths'] for row in traces), default=0)
    result['roomErrors'] = sorted({row['roomError'] for row in traces if row['roomError']})
    result['byLabel'] = {}
    for row in driver['trace']:
        s = row['sample']
        result['byLabel'][row['label']] = {key: s.get(key) for key in ['x','y','room','deaths','ground','playerCount','playerIdentity','loadedScenes','roomContent','RunId','error']}
    labels = result['byLabel']
    result['scenarioPassed'] = (result['driverCompleted'] and not result['roomErrors'] and result['maxPlayers'] == 1
        and result['maxDeaths'] == 0 and len(result['rooms']) == 2
        and labels['Crossroad-checkpoint']['room'] == 'wwr-forest-ace469229fdc7fa9'
        and labels['Crossroad-checkpoint']['ground']
        and 225 <= labels['Crossroad-checkpoint']['x'] <= 229
        and 120.5 <= labels['Crossroad-checkpoint']['y'] <= 120.8
        and labels['loaded-Rest']['playerIdentity'] == labels['Crossroad-checkpoint']['playerIdentity']
        and len(labels['loaded-Rest']['roomContent']) == 3
        and len(labels['Crossroad-checkpoint']['roomContent']) == 2
        and labels['loaded-Rest']['RunId'] == labels['save-return-continue']['RunId']
        and labels['save-return-continue']['room'] == 'wwr-forest-ace469229fdc7fa9'
        and len(labels['save-return-continue']['roomContent']) == 2
        and labels['continue-stable']['ground']
        and labels['return-menu']['playerCount'] == 0)
    (root / 'delta-command.json').write_text(json.dumps({'id': 'quit', 'steps': [{'action': 'quit'}]}), encoding='utf-8')
    result['exitCode'] = process.wait(timeout=60)
except Exception as error:
    result['failure'] = repr(error)
    result['exitCode'] = process.poll()
finally:
    if process.poll() is None:
        (root / 'delta-command.json').write_text(json.dumps({'id': 'cleanup-quit', 'steps': [{'action': 'quit'}]}), encoding='utf-8')
        try:
            result['cleanupExitCode'] = process.wait(timeout=45)
        except subprocess.TimeoutExpired:
            result['cleanupExitCode'] = None
    (root / 'summary.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    destination = evidence / root.name
    shutil.copytree(root, destination, ignore=shutil.ignore_patterns('forest-hub.result.json'))
    trace = root / 'forest-hub.result.json'
    if trace.exists():
        with trace.open('rb') as source, gzip.open(destination / (trace.name + '.gz'), 'wb') as target:
            shutil.copyfileobj(source, target)
print(json.dumps({key: value for key, value in result.items() if key != 'byLabel'}, ensure_ascii=False, indent=2))
