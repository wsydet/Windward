"""Run only while Unity is idle, then explicitly compile. Never invokes content/wiring creation."""
from pathlib import Path
from ForestWestRecipeTransform import adapt
r=Path(__file__).resolve().parents[1]
p=r/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestBuilder.cs'
s=p.read_text(encoding='utf-8-sig')
b=r/'docs/implementation/evidence/stage2-forest-west-20261030/builder-before-recipe-sync.cs.txt'
if b.exists():raise RuntimeError('Preserve previous producer recipe snapshot')
b.write_bytes(p.read_bytes());p.write_text(adapt(s),encoding='utf-8')
p=r/'Tools/Prepare-ForestWestBuilder.py';s=p.read_text(encoding='utf-8')
s=s.replace('import json,re','import json,re\nfrom ForestWestRecipeTransform import adapt').replace('out.write_text(head+helpers+tail,encoding=', 'out.write_text(adapt(head+helpers+tail),encoding=')
p.write_text(s,encoding='utf-8')
print('Synchronized two authored support offsets and the revised spawn in the guarded producer; did not rerun production')
