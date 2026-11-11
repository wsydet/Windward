"""Explicitly authorized two-room development-player run; every run has new storage and evidence."""
import gzip
import json
import shutil
import subprocess
import time
import uuid
from pathlib import Path

workspace = Path(__file__).resolve().parents[1]
evidence = workspace / 'docs/implementation/evidence/stage2-forest-entrance-20261028'
root = workspace / '.utmp/stage2-forest-entrance-20261028' / ('player-' + uuid.uuid4().hex)
root.mkdir(parents=True)
exe = workspace / 'Builds/Windows64/Stage2-ForestEntrance-20261028/Windward.exe'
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

result = {'root': str(root), 'pid': process.pid}
try:
    result['entry'] = read_complete(root / 'authoring-entry.json')
    if result['entry']['result'] != 'READY':
        raise RuntimeError(result['entry'])
    steps = [
        {'action': 'wait', 'seconds': .5, 'label': 'loaded-FirstStep'},
        {'action': 'keys', 'keys': ['D'], 'seconds': .55, 'label': 'enter-BrokenRoad'},
        {'action': 'keys', 'keys': [], 'seconds': .7, 'label': 'BrokenRoad-checkpoint'},
        {'action': 'keys', 'keys': ['A'], 'seconds': .7, 'label': 'return-FirstStep'},
        {'action': 'keys', 'keys': [], 'seconds': .8, 'label': 'FirstStep-checkpoint'},
        {'action': 'keys', 'keys': ['A'], 'seconds': .7, 'label': 'fall-into-original-trap'},
        {'action': 'keys', 'keys': [], 'seconds': 7, 'label': 'death-FirstStep-recovery'},
        {'action': 'reload-level', 'seconds': 1, 'label': 'save-return-continue'},
        {'action': 'keys', 'keys': ['D'], 'seconds': .2, 'label': 'continue-input'},
        {'action': 'keys', 'keys': [], 'seconds': .5, 'label': 'continue-stable'},
        {'action': 'return', 'seconds': .5, 'label': 'return-menu'},
    ]
    (root / 'delta-command.json').write_text(json.dumps({'id': 'forest-entrance', 'steps': steps}), encoding='utf-8')
    driver = read_complete(root / 'forest-entrance.result.json', 65)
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
        result['byLabel'][row['label']] = {key: s.get(key) for key in ['x', 'y', 'room', 'deaths', 'ground', 'playerCount', 'playerIdentity', 'loadedScenes', 'roomContent', 'RunId', 'error']}
    labels = result['byLabel']
    result['scenarioPassed'] = (result['driverCompleted'] and not result['roomErrors'] and result['maxPlayers'] == 1
        and result['maxDeaths'] >= 1 and len(result['rooms']) == 2
        and labels['death-FirstStep-recovery']['room'] == 'wwr-forest-0af5b60b7abb823f'
        and labels['death-FirstStep-recovery']['ground']
        and labels['loaded-FirstStep']['playerIdentity'] == labels['death-FirstStep-recovery']['playerIdentity']
        and labels['loaded-FirstStep']['RunId'] == labels['save-return-continue']['RunId']
        and labels['save-return-continue']['room'] == 'wwr-forest-0af5b60b7abb823f'
        and len(labels['save-return-continue']['roomContent']) == 2
        and labels['return-menu']['playerCount'] == 0)
    (root / 'delta-command.json').write_text(json.dumps({'id': 'quit', 'steps': [{'action': 'quit'}]}), encoding='utf-8')
    result['exitCode'] = process.wait(timeout=60)
except Exception as error:
    result['failure'] = repr(error)
    result['exitCode'] = process.poll()
finally:
    (root / 'summary.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    destination = evidence / root.name
    shutil.copytree(root, destination, ignore=shutil.ignore_patterns('forest-entrance.result.json'))
    trace = root / 'forest-entrance.result.json'
    if trace.exists():
        with trace.open('rb') as source, gzip.open(destination / (trace.name + '.gz'), 'wb') as target:
            shutil.copyfileobj(source, target)
print(json.dumps({key: value for key, value in result.items() if key != 'byLabel'}, ensure_ascii=False, indent=2))
