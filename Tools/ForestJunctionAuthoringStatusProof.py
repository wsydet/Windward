"""Prove post-acceptance label updates leave room identity and geometry unchanged."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib,json,re
from pathlib import Path
root=Path(__file__).resolve().parents[1]
backup=root/'.utmp/stage2-forest-junction-20261029/status-before'
assets=root/'Assets/Game/Development/Windward/LevelAuthoring/ForestJunction20261029'
allowed={'_challengeEvidence','_normalization','_requiredAbilities','_validationStatus'}
def fields(text):
    matches=list(re.finditer(r'^  (\w+):',text,re.M))
    return {m.group(1):text[m.start():matches[i+1].start() if i+1<len(matches) else len(text)] for i,m in enumerate(matches)}
rows=[]
for name in ['Crossroad','BetweenWallDandelion','PlatformlessJump']:
    a=fields((backup/(name+'.asset')).read_text());b=fields((assets/(name+'.asset')).read_text())
    changed=[k for k in a.keys()|b.keys() if a.get(k)!=b.get(k)]
    assert set(changed)<=allowed,(name,changed)
    rows.append(dict(name=name,changed=changed,identityGeometryAndPresetUnchanged=True))
(root/'docs/implementation/evidence/stage2-forest-junction-20261029/authoring-status-byte-proof.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(rows,ensure_ascii=False))
