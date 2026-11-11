
if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import re,json,difflib
root=Path(__file__).resolve().parents[1];e=root/'docs/implementation/evidence/stage2-forest-crown-20261030';target=root/'Assets/Game/Development/Windward/LevelAuthoring/ForestCrown20261030'
def docs(p):
 text=p.read_text(encoding='utf-8-sig');hs=list(re.finditer(r'^--- !u!(\d+) &(-?\d+)[^\n]*\n',text,re.M));return {h[2]:(h[1],text[h.start():hs[i+1].start() if i+1<len(hs) else len(text)]) for i,h in enumerate(hs)}
source=docs(root/'Assets/Game/Levels/Windward/forest.unity');rows=[]
cpGuid=re.search(r'^guid: (\w+)',(root/'Assets/Game/Module/WindwardFlow/WindwardCheckpoint.cs.meta').read_text(),re.M)[1]
exitGuid=re.search(r'^guid: (\w+)',(root/'Assets/Game/Module/WindwardFlow/WindwardExit.cs.meta').read_text(),re.M)[1]
for name in ['WindAboveMantis','EndOfForest']:
 new=docs(target/(name+'_Content.unity'));changes=[];equal=0;allowed=[]
 for key,(kind,body) in new.items():
  if key not in source or kind in ['104','157','196','1660057539']:continue
  before=source[key][1]
  if before==body:equal+=1;continue
  if cpGuid in body:
   a=re.sub(r'^  _recoveryPosition:.*\n','',before,flags=re.M);b=re.sub(r'^  _recoveryPosition:.*\n','',body,flags=re.M)
   if a==b:allowed.append(dict(id=key,change='Explicit checkpoint recovery position only'));continue
  if exitGuid in body and before.replace('  m_Enabled: 1\n','  m_Enabled: 0\n')==body:allowed.append(dict(id=key,change='Unadopted original chapter exit component disabled only'));continue
  changes.append(dict(id=key,kind=kind,diff=''.join(difflib.unified_diff(before.splitlines(True),body.splitlines(True)))[:5000]))
 rows.append(dict(name=name,equalSourceDocuments=equal,allowedDifferences=allowed,unexpectedDifferences=changes))
receipt=e/'content-source-proof-r2.json';assert not receipt.exists();receipt.write_text(json.dumps(dict(scope='Every retained source-local object document (full YAML); checkpoint recovery and unadopted exit changes explicit',rows=rows),ensure_ascii=False,indent=2),encoding='utf-8');print([(r['name'],r['equalSourceDocuments'],len(r['allowedDifferences']),len(r['unexpectedDifferences'])) for r in rows])
