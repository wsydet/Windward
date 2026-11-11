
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
  # The single right Wind checkpoint's box is normalized explicitly; all other fields remain byte-identical.
  if name=='WindAboveMantis' and kind=='61':
   go=re.search(r'm_GameObject: \{fileID: (-?\d+)\}',body)
   originalGo=source.get(go[1],('',''))[1] if go else ''
   if 'm_Name: forest/994004380/checkpoint-9025530827235013759\n' in originalGo:
    def xy(text,field):
     m=re.search(r'^  '+field+r': \{x: ([^,]+), y: ([^}]+)\}',text,re.M);return tuple(map(float,m.groups()))
    oldSize,newSize=xy(before,'m_Size'),xy(body,'m_Size');oldOffset,newOffset=xy(before,'m_Offset'),xy(body,'m_Offset')
    scale=5.1762/oldSize[0];expectedSize=3.4262/scale;expectedOffset=oldOffset[0]-.875/scale
    clean=lambda text:re.sub(r'^  m_(Offset|Size):.*\n','',text,flags=re.M)
    if clean(before)==clean(body) and abs(newSize[0]-expectedSize)<.0003 and abs(newOffset[0]-expectedOffset)<.0003 and oldSize[1]==newSize[1] and oldOffset[1]==newOffset[1]:
     allowed.append(dict(id=key,change='Explicit Wind-right checkpoint trigger maxX284.25 to282.5 only',oldSize=oldSize,newSize=newSize,oldOffset=oldOffset,newOffset=newOffset));continue
  changes.append(dict(id=key,kind=kind,diff=''.join(difflib.unified_diff(before.splitlines(True),body.splitlines(True)))[:5000]))
 rows.append(dict(name=name,equalSourceDocuments=equal,allowedDifferences=allowed,unexpectedDifferences=changes))
receipt=e/'content-source-proof-r4.json';assert not receipt.exists();receipt.write_text(json.dumps(dict(scope='Every retained source-local object document (full YAML); checkpoint recovery and unadopted exit changes explicit',rows=rows),ensure_ascii=False,indent=2),encoding='utf-8');print([(r['name'],r['equalSourceDocuments'],len(r['allowedDifferences']),len(r['unexpectedDifferences'])) for r in rows])
