"""Summarize existing evidence and hash protected data; does not drive Unity."""
import pathlib,json,hashlib,collections
import csv
base=pathlib.Path(__file__).resolve().parent
root=base.parents[2]
def read(name): return json.loads((base/name).read_text(encoding='utf-8-sig'))
def write(name,data): (base/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
d=read('s7-final-branch-start-protected-20261026.json')
for x in d['items']:
 x['actual']=hashlib.sha256((root/x['path']).read_bytes()).hexdigest()
 x['match']=x['actual']==x['expected']
d['allMatch']=all(x['match'] for x in d['items'])
write('s7-final-branch-end-protected-20261026.json',d)
saves=[]
for source in ['s7-summit-completed-save-protected-20261025.json','s7-forest-completion-save-protected-20261025.json']:
 old=read(source)
 for item in old['files']:
  item['actual']=hashlib.sha256((root/item['path']).read_bytes()).hexdigest()
  item['match']=item['actual']==item['sha256']
 saves.append({'source':source,'count':len(old['files']),'allMatch':all(x['match'] for x in old['files']),'files':old['files']})
write('s7-final-branch-prior-saves-protected-20261026.json',saves)
attempts=[]
for p in sorted(base.glob('s7-route-20261026-*.tsv')):
 if '.carrier.' in p.name: continue
 lines=p.read_text(encoding='utf-8-sig').splitlines()
 rows=[x.split('\t') for x in lines[1:] if len(x.split('\t'))==9]
 attempts.append({'path':p.name,'plan':p.name+'.plan.json','carrierTrace':p.name+'.carrier.tsv','terminal':lines[-1] if lines else 'EMPTY','firstSample':rows[0] if rows else None,'lastSample':rows[-1] if rows else None})
write('s7-final-branch-route-index-20261026.json',{'scope':'All attempts, not blanket PASS; SEGMENT_DONE means input finished','attempts':attempts})
success=['004841','004951','005016']
for t in success:
 a=next(x for x in attempts if x['path']=='s7-route-20261026-'+t+'.tsv')
 assert a['terminal']=='SEGMENT_DONE'
 assert a['firstSample'][8]==a['lastSample'][8]=='17'
 rows=[x.split('\t') for x in (base/a['path']).read_text().splitlines()[1:] if len(x.split('\t'))==9]
 assert all(x[8]=='17' for x in rows)
carrier=list(csv.DictReader((base/'s7-route-20261026-004841.tsv.carrier.tsv').open(),delimiter='\t'))
changes=[x for i,x in enumerate(carrier) if i and x['count']!=carrier[i-1]['count']]
riding_left=[x for x in carrier if x['rider']=='True' and '279250985' in x['source'] and float(x['x'])<150]
assert riding_left and any('279250985' in x['source'] for x in changes)
write('s7-final-branch-carrier-summary-20261026.json',{'scope':'Observed public carrier state, no injected launches','newLaunches':changes,'firstStrongWind':next(x for x in carrier if x['wind']=='8'),'ridingLeftOfColumn':riding_left[0]})
runtime=read('s7-flying-lonely-natural-runtime-20261026.json')
disk=read('s7-flying-lonely-natural-disk-20261026.json')
assert runtime['ground'] and runtime['deaths']==17
assert runtime['checkpoint']==disk['checkpoint'] and '/521500712/' in disk['checkpoint']
assert disk['product']['collectedPickupIds']==[]
current=root/'Library/WindwardS4/20261026-002028-c509eb'
write('s7-final-branch-save-protected-20261026.json',{'root':str(current.relative_to(root)),'files':[{'path':str(p.relative_to(root)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in sorted(current.rglob('*')) if p.is_file()]})
summary={'protectedCount':len(d['items']),'protectedMatch':d['allMatch'],'priorSaves':[{'source':s['source'],'count':s['count'],'allMatch':s['allMatch']} for s in saves],'routeCount':len(attempts),'successChain':success,'deathsUnchanged':17,'naturalCheckpointSaved':True,'noStickerCollectedThisSession':True}
write('s7-final-branch-audit-result-20261026.json',summary)
print(json.dumps(summary))
