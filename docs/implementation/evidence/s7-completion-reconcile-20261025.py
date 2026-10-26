"""Read existing evidence; reconcile checkpoint scope without executing Unity tests."""
import json, pathlib, hashlib, collections
base=pathlib.Path(__file__).resolve().parent
root=base.parents[2]
def read(name): return json.loads((base/name).read_text(encoding='utf-8-sig'))
def write(name,data): (base/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
data=read('s7-checkpoint-evidence-reconciliation-20261025.json')
natural={
 'prologue/15945071/':('20261024-222625','20261024-222709',1),
 'prologue/1194812985/':('20261024-223217','20261024-223248',5),
 'forest/518576824/':('20261024-233808','20261024-233846',3),
 'forest/1490415776/':('20261025-222600','20261025-222644',23),
 'forest/7665112017050687200/':('20261025-011016','20261025-011045',4),
}
rows=['# S7 原检查点死亡恢复／继续输入对账（2026-10-25）','','这是既有证据对账，不是新一轮测试。范围为恢复到原检查点后再次实际移动／跳跃；引用轨迹后续失败仍保留，不把整份报告称为通过。受控 ManualDeath 使用正式死亡链路，但不等于自然路线死亡。','','| 关卡／原检查点ID | 恢复依据 | 继续输入轨迹 |','| --- | --- | --- |']
for item in data['items']:
 for prefix,(before,after,deaths) in natural.items():
  if item['id'].startswith(prefix):
   route='s7-route-'+after+'.tsv'
   lines=(base/route).read_text(encoding='utf-8-sig').splitlines()
   samples=[x.split('\t') for x in lines[1:] if len(x.split('\t'))==9]
   assert int(samples[0][8])==deaths
   assert abs(float(samples[0][2])-item['position']['x'])<.7
   assert any(abs(float(x[2])-float(samples[0][2]))>.4 or abs(float(x[3])-float(samples[0][3]))>.5 for x in samples)
   item['naturalRecovery']={'precedingFailure':'s7-route-'+before+'.tsv','continueRoute':route,'start':samples[0], 'scope':'natural death then checkpoint recovery and subsequent input; preceding failure is NOT PASS'}
 p=item.get('naturalRecovery') or item['pairs'][0]
 source=p.get('precedingFailure') or p['recoveryObserver']
 assert (base/source).exists() and (base/p['continueRoute']).exists()
 rows.append('| '+item['id']+' | ['+('自然失败→恢复' if 'naturalRecovery' in item else 'ManualDeath→READY')+'](evidence/'+source+') | [继续输入](evidence/'+p['continueRoute']+') |')
data['manualCount']=sum(bool(x['pairs']) for x in data['items'])
data['naturalCount']=sum('naturalRecovery' in x for x in data['items'])
data['coveredCount']=sum(bool(x['pairs']) or 'naturalRecovery' in x for x in data['items'])
assert data['coveredCount']==40
write('s7-checkpoint-evidence-reconciliation-20261025.json',data)
(base.parent/'S7-checkpoint-reconciliation-20261025.md').write_text('\n'.join(rows)+'\n',encoding='utf-8')
protected=read('s7-completion-start-protected-20261025.json')
for item in protected['items']:
 item['actual']=hashlib.sha256((root/item['path']).read_bytes()).hexdigest()
 item['match']=item['actual']==item['expected']
protected['allMatch']=all(x['match'] for x in protected['items'])
write('s7-completion-end-protected-20261025.json',protected)
old=read('s7-summit-completed-save-protected-20261025.json')
for item in old['files']:
 item['actual']=hashlib.sha256((root/item['path']).read_bytes()).hexdigest()
 item['match']=item['actual']==item['sha256']
old['allMatch']=all(x['match'] for x in old['files'])
write('s7-summit-completed-save-end-protected-20261025.json',old)
print(json.dumps({'checkpointCoverage':data['coveredCount'],'manual':data['manualCount'],'natural':data['naturalCount'],'protected':len(protected['items']),'protectedMatch':protected['allMatch'],'summitFiles':len(old['files']),'summitMatch':old['allMatch']}))
attempts=[]
for path in sorted(base.glob('s7-route-20261025-*.tsv')):
 if path.name<'s7-route-20261025-215224.tsv': continue
 lines=path.read_text(encoding='utf-8-sig').splitlines()
 samples=[x for x in lines[1:] if len(x.split('\t'))==9]
 attempts.append({'path':path.name,'plan':path.name+'.plan.json','terminal':lines[-1] if lines else 'EMPTY','firstSample':samples[0] if samples else None,'lastSample':samples[-1] if samples else None})
write('s7-forest-completion-route-index-20261025.json',{'scope':'All attempts; SEGMENT_DONE is input completion, NOT blanket PASS','attempts':attempts})
saveRoot=root/'Library/WindwardS4/20261025-214625-da99f5'
write('s7-forest-completion-save-protected-20261025.json',{'root':str(saveRoot.relative_to(root)),'files':[{'path':str(p.relative_to(root)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in sorted(saveRoot.rglob('*')) if p.is_file()]})
notice='> 当前接续：[S7 本轮收束与唯一剩余连接](S7-completion-status-and-handoff-20261025.md)。山顶十房至自然结尾、森林剩余主线／回环与40个检查点死亡后继续输入证据已补齐；11个贴纸点沿用已过证据。**Flying Mantis→Lonely Sticker上方连接仍未通过，S7尚未整体签收。** S8留待其他对话。以下旧条目仅代表各自执行时状态。\n\n'
for name in ['README.md','S7-route-gaps-20261024.md']:
 p=base.parent/name
 content=p.read_text(encoding='utf-8-sig')
 if notice not in content:
  title,tail=content.split('\n',1)
  p.write_text(title+'\n\n'+notice+tail.lstrip('\n'),encoding='utf-8')
