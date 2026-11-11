"""One authorized prologue C/D development-player run; preserves every run in a new root."""
import json
import gzip
import shutil
import subprocess
import time
import uuid
from pathlib import Path

workspace = Path(__file__).resolve().parents[1]
evidence = workspace / 'docs/implementation/evidence/stage2-room-coverage-20261028'
root = workspace / '.utmp/stage2-room-coverage-20261028' / ('player-' + uuid.uuid4().hex)
root.mkdir(parents=True)
exe = workspace / 'Builds/Windows64/Stage2-RoomCoverage-20261028-r2/Windward.exe'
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
    entry = read_complete(root / 'authoring-entry.json')
    result['entry'] = entry
    if entry['result'] != 'READY':
        raise RuntimeError(entry)
    steps = [
        {'action': 'wait', 'seconds': .5, 'label': 'loaded-C'},
        {'action': 'keys', 'keys': ['D', 'Space'], 'seconds': .25, 'label': 'jump-to-D'},
        {'action': 'keys', 'keys': ['D'], 'seconds': .45, 'label': 'enter-D'},
        {'action': 'keys', 'keys': [], 'seconds': 1, 'label': 'D-checkpoint'},
        {'action': 'keys', 'keys': ['A', 'Space'], 'seconds': .25, 'label': 'jump-back-C'},
        {'action': 'keys', 'keys': ['A'], 'seconds': .55, 'label': 'return-C'},
        {'action': 'keys', 'keys': [], 'seconds': .8, 'label': 'settle-C'},
        {'action': 'keys', 'keys': ['A', 'Space'], 'seconds': .25, 'label': 'jump-over-pillar'},
        {'action': 'keys', 'keys': ['A'], 'seconds': .65, 'label': 'fall-into-C-trap'},
        {'action': 'keys', 'keys': [], 'seconds': 7, 'label': 'death-D-recovery'},
        {'action': 'reload-level', 'seconds': 1, 'label': 'save-return-continue-D'},
        {'action': 'keys', 'keys': ['D'], 'seconds': .3, 'label': 'continue-input'},
        {'action': 'keys', 'keys': [], 'seconds': .5, 'label': 'continue-stable'},
        {'action': 'return', 'seconds': .5, 'label': 'return-menu'},
    ]
    command = {'id': 'room-coverage', 'steps': steps}
    (root / 'delta-command.json').write_text(json.dumps(command), encoding='utf-8')
    driver = read_complete(root / 'room-coverage.result.json', 65)
    result['driverCompleted'] = driver['driverCompleted']
    result['driverFailure'] = driver['failure']
    traces = [r['sample'] for r in driver['trace'] if r['sample'].get('room')]
    result['rooms'] = sorted({r['room'] for r in traces})
    result['maxPlayers'] = max((r['playerCount'] for r in traces), default=0)
    result['maxDeaths'] = max((r['deaths'] for r in traces), default=0)
    result['loadedRoomSets'] = sorted({tuple(r['roomContent']) for r in traces})
    result['roomErrors'] = sorted({r['roomError'] for r in traces if r['roomError']})
    result['byLabel'] = {}
    for row in driver['trace']:
        label = row['label']
        s = row['sample']
        result['byLabel'][label] = {k: s.get(k) for k in ['x','y','room','deaths','playerCount','playerIdentity','loadedScenes','roomContent','RunId','error']}
    labels = result['byLabel']
    result['scenarioPassed'] = (result['driverCompleted'] and not result['roomErrors'] and result['maxPlayers'] == 1
        and result['maxDeaths'] >= 1 and labels['death-D-recovery']['room'] == 'wwr-prologue-51717eda4b6b2efa'
        and labels['loaded-C']['playerIdentity'] == labels['death-D-recovery']['playerIdentity']
        and labels['save-return-continue-D']['room'] == 'wwr-prologue-51717eda4b6b2efa'
        and len(labels['save-return-continue-D']['roomContent']) == 2
        and labels['return-menu']['playerCount'] == 0)
    (root / 'delta-command.json').write_text(json.dumps({'id': 'quit' , 'steps': [{'action': 'quit'}]}), encoding='utf-8')
    result['exitCode'] = process.wait(timeout=60)
except Exception as error:
    result['failure'] = repr(error)
    result['exitCode'] = process.poll()
    # Do not force-kill or label a still-running process a successful exit.
finally:
    (root / 'summary.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    destination = evidence / root.name
    shutil.copytree(root, destination, ignore=shutil.ignore_patterns('room-coverage.result.json'))
    trace = root / 'room-coverage.result.json'
    if trace.exists():
        with trace.open('rb') as source, gzip.open(destination / (trace.name + '.gz'), 'wb') as target:
            shutil.copyfileobj(source, target)
print(json.dumps({k:v for k,v in result.items() if k != 'byLabel'}, ensure_ascii=False, indent=2))
