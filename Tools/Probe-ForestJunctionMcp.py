"""Read-only MCP diagnostics through a fresh standard HTTP session."""
import json
import urllib.request
from pathlib import Path

URL = 'http://127.0.0.1:8080/mcp'
HEADERS = {'Content-Type': 'application/json', 'Accept': 'application/json, text/event-stream'}
SEQUENCE = 0

def rpc(method, params=None, notification=False):
    global SEQUENCE
    SEQUENCE += 1
    payload = {'jsonrpc': '2.0', 'method': method, 'params': params or {}}
    if not notification:
        payload['id'] = SEQUENCE
    request = urllib.request.Request(URL, json.dumps(payload).encode(), HEADERS)
    with urllib.request.urlopen(request, timeout=40) as response:
        session = response.headers.get('mcp-session-id')
        if session:
            HEADERS['mcp-session-id'] = session
        raw = response.read().decode()
    if not raw.strip():
        return None
    if raw.lstrip().startswith('{'):
        return json.loads(raw)
    messages = [json.loads(line[6:]) for line in raw.splitlines() if line.startswith('data: ')]
    return messages[-1] if messages else {'raw': raw}

if __name__ == '__main__':
    init = rpc('initialize', {'protocolVersion': '2024-11-05', 'capabilities': {}, 'clientInfo': {'name': 'windward-readonly-diagnostic', 'version': '1'}})
    rpc('notifications/initialized', notification=True)
    print('server', init.get('result', {}).get('serverInfo'))
    instances = rpc('resources/read', {'uri': 'mcpforunity://instances'})
    print('instances', json.dumps(instances, ensure_ascii=False))
    selected = rpc('tools/call', {'name': 'set_active_instance', 'arguments': {'instance': 'Windward@14c64878d656e2e5'}})
    print('selection', json.dumps(selected, ensure_ascii=False), flush=True)
    state = rpc('resources/read', {'uri': 'mcpforunity://editor/state'})
    print('state', json.dumps(state, ensure_ascii=False), flush=True)
