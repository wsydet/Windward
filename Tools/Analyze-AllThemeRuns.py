"""Read raw per-case receipts without treating mere requests or partial cleanup as passes."""
from pathlib import Path
import json,collections
evidence=Path('docs/implementation/evidence/stage2-all-theme-migration-20261030')
runs=[]
for batch in evidence.glob('editor-batch-*'):
    for f in batch.glob('*.json'):
        try:d=json.loads(f.read_text(encoding='utf-8-sig'))
        except (ValueError,PermissionError):continue
        if not isinstance(d,dict) or 'passed' not in d or 'id' not in d:continue
        cleanup=batch/(d['id']+'-cleanup.json')
        cleaned=False
        if cleanup.exists():
            c=json.loads(cleanup.read_text(encoding='utf-8-sig'))
            cleaned=(not c.get('play',True) and not c.get('trial',True) and not c.get('cleaning',True) and not c.get('LastError') and not any(s['isDirty'] for s in c.get('scenes',[])))
        runs.append({'id':d['id'],'kind':d['kind'],'scenarioPassed':d['passed'],'aborted':'Interrupted original cohort' in str(d.get('error')),'cleaned':cleaned,'passed':d['passed'] and cleaned,'error':d.get('error'),'path':str(f),'modified':f.stat().st_mtime,'frames':len(d.get('frames',[]))})
latest={}
for d in sorted(runs,key=lambda x:x['modified']):latest[d['id']]=d
migration=evidence/'vertical-whole-body-migration.json'
affected=set(json.loads(migration.read_text(encoding='utf-8-sig'))['affected']) if migration.exists() else set()
seam=evidence/'summit-return-seam-r2.json'
seam_affected={'Default-Summit-VeryClose','Edge-Summit-07','Edge-Summit-08','Death-Summit-VeryClose'}
for identity,row in latest.items():
    row['pendingRevalidation']=identity in affected and row['modified']<migration.stat().st_mtime
    if seam.exists() and identity in seam_affected and row['modified']<seam.stat().st_mtime:row['pendingRevalidation']=True
    if row['pendingRevalidation']:row['passed']=False
counts={kind:{'completed':len(items),'passed':sum(i['passed'] for i in items),'failed':sum(not i['scenarioPassed'] and not i['aborted'] and not i['pendingRevalidation'] for i in items),'aborted':sum(i['aborted'] for i in items),'pendingRevalidation':sum(i['pendingRevalidation']for i in items),'awaitingCleanup':sum(not i['cleaned'] for i in items)} for kind in sorted({d['kind'] for d in latest.values()}) for items in [[d for d in latest.values() if d['kind']==kind]]}
result={'counts':counts,'latest':list(latest.values()),'attempts':len(runs),'preservedFailures':sum(not d['scenarioPassed'] for d in runs)}
(evidence/'runtime-summary-current.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'counts':counts,'preservedFailures':result['preservedFailures'],'latestFailures':[{k:d[k] for k in ['id','error','path']} for d in latest.values() if not d['scenarioPassed']]},ensure_ascii=False,indent=2))
