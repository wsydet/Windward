"""Authorized two-new-room candidate native Player check; new storage on every run."""
import gzip
import json
import shutil
import subprocess
import time
import uuid
from pathlib import Path

workspace = Path(__file__).resolve().parents[1]
evidence = workspace / 'docs/implementation/evidence/stage2-room-sized-ports-20261030'
root = workspace / '.utmp/stage2-room-sized-ports-20261030' / ('player-' + uuid.uuid4().hex)
root.mkdir(parents=True)
exe = workspace / 'Builds/Windows64/Stage2-RoomSizedPorts-R1-20261030/Windward.exe'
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
    steps = json.loads((workspace/'Tools/Stage2-RoomSizedPortsPlayerPlan.json').read_text(encoding='utf-8-sig'))
    (root / 'delta-command.json').write_text(json.dumps({'id': 'room-sized-ports', 'steps': steps}), encoding='utf-8')
    driver = read_complete(root / 'room-sized-ports.result.json', 65)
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
        and result['maxDeaths'] == 0 and len(result['rooms']) == 2
        and labels['Travel-checkpoint']['room'] == 'wwr-forest-dfbe1907e814fd54'
        and labels['Travel-checkpoint']['ground']
        and labels['loaded-Crossroad']['playerIdentity'] == labels['Travel-checkpoint']['playerIdentity']
        and len(labels['loaded-Crossroad']['roomContent']) == 6
        and len(labels['Travel-checkpoint']['roomContent']) == 2
        and labels['loaded-Crossroad']['RunId'] == labels['save-return-continue']['RunId']
        and labels['save-return-continue']['room'] == 'wwr-forest-dfbe1907e814fd54'
        and len(labels['save-return-continue']['roomContent']) == 2
        and labels['continue-stable']['ground']
        and labels['return-menu']['playerCount'] == 0)
    (root / 'delta-command.json').write_text(json.dumps({'id': 'quit', 'steps': [{'action': 'quit'}]}), encoding='utf-8')
    result['exitCode'] = process.wait(timeout=60)
    result['passed'] = result['scenarioPassed'] and result['exitCode'] == 0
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
    shutil.copytree(root, destination, ignore=shutil.ignore_patterns('room-sized-ports.result.json'))
    trace = root / 'room-sized-ports.result.json'
    if trace.exists():
        with trace.open('rb') as source, gzip.open(destination / (trace.name + '.gz'), 'wb') as target:
            shutil.copyfileobj(source, target)
print(json.dumps({key: value for key, value in result.items() if key != 'byLabel'}, ensure_ascii=False, indent=2))
