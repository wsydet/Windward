"""Observe existing runtime receipts only. Never starts or changes Unity operations."""
import json,sys,time
from pathlib import Path
batch=Path(sys.argv[1]);until=time.monotonic()+60*90
previous=None;heartbeat=0
while time.monotonic()<until:
    results=[]
    for path in batch.glob('*.json'):
        try:data=json.loads(path.read_text(encoding='utf-8-sig'))
        except (ValueError,PermissionError):continue
        if isinstance(data,dict) and 'passed'in data and 'id'in data:results.append(data)
    requests=sorted(batch.glob('*-request.json'),key=lambda f:f.stat().st_mtime)
    current=requests[-1] if requests else None
    state=(len(results),sum(r['passed']for r in results),len(list(batch.glob('*-cleanup.json'))),current.name if current else None)
    if state!=previous or time.monotonic()>heartbeat:
        print(json.dumps({'completed':state[0],'scenarioPasses':state[1],'cleanupReceipts':state[2],'currentRequest':state[3],'requestAgeSeconds':round(time.time()-current.stat().st_mtime) if current else None,'failures':[{'id':r['id'],'error':str(r['error']).splitlines()[0][:240]}for r in results if not r['passed']]},ensure_ascii=False),flush=True)
        previous=state;heartbeat=time.monotonic()+55
    if (batch/'complete.json').exists():print('BATCH_COMPLETE',flush=True);break
    time.sleep(2)
else:print('MONITOR_TIMEOUT — inspect original batch; no Unity operation repeated',flush=True)
