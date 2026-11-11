import json,re
from pathlib import Path
data=json.loads(Path('docs/implementation/evidence/stage2-connection-closure-20261031/source-seam-survey-r1.json').read_text())
for room in data[:2]:
    print(room['relative'])
    terrain=room['maps'][0]
    points={tuple(float(x) for x in re.findall(r'-?\d+(?:\.\d+)?',t['world'])[:2]):t for t in terrain['tiles']}
    for y in range(173,158,-1):
        print(f'{y+.25:7.2f} '+''.join('#' if (x+.5,y+.25) in points else '.' for x in range(243,283)))
