
if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import re,json,difflib
root=Path(__file__).resolve().parents[1]
source=root/'Assets/Game/Development/Windward/LevelAuthoring/ForestWestPorts20261030'
target=root/'Assets/Game/Development/Windward/LevelAuthoring/ForestTravelUpper20261030'
e=root/'docs/implementation/evidence/stage2-travel-upper-20261030'
portal=re.search(r'^guid: (\w+)',(root/'Assets/Game/Module/WindwardFlow/WindwardRoomPortal.cs.meta').read_text(),re.M)[1]
def canonical(path):
    text=path.read_text(encoding='utf-8-sig');headers=list(re.finditer(r'^--- !u!(\d+) &(-?\d+)[^\n]*\n',text,re.M));docs={}
    for i,h in enumerate(headers):docs[h[2]]=(h[1],text[h.start():headers[i+1].start() if i+1<len(headers) else len(text)])
    gos=set()
    for _,body in docs.values():
        if 'guid: '+portal in body:gos.add(re.search(r'm_GameObject: \{fileID: (-?\d+)\}',body)[1])
    removed=set(gos)
    for go in gos:removed.update(re.findall(r'component: \{fileID: (-?\d+)\}',docs[go][1]))
    result=[]
    for key,(kind,body) in docs.items():
        if key in removed:continue
        if 'SceneRoots:' in body:body=''.join(line for line in body.splitlines(keepends=True) if not (re.search(r'^  - \{fileID: (-?\d+)\}',line) and re.search(r'^  - \{fileID: (-?\d+)\}',line)[1] in removed))
        result.append(body)
    return ''.join(result),len(gos)
rows=[]
for name in ['Crossroad','TravelWithMantis']:
    before,oldports=canonical(source/(name+'_Content.unity'));after,newports=canonical(target/(name+'_Content.unity'))
    row=dict(room=name,allNonPortalSceneObjectsUnchanged=before==after,oldPortals=oldports,newPortals=newports)
    if before!=after:(e/(name+'-nonportal-diff.txt')).write_text(''.join(difflib.unified_diff(before.splitlines(True),after.splitlines(True))),encoding='utf-8')
    rows.append(row)
receipt=e/'content-nonportal-proof.json'
if receipt.exists():raise RuntimeError('Preserve prior receipt')
receipt.write_text(json.dumps(dict(scope='Full scene YAML excluding only portal GameObjects/components and their root-list entries',rows=rows),ensure_ascii=False,indent=2),encoding='utf-8')
print(rows)
