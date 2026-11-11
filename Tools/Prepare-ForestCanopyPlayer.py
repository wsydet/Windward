"""Copy the proven native input driver to a new candidate/storage/evidence scope."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
target=root/'Tools/Run-ForestCanopyPlayer.py'
if target.exists(): raise RuntimeError('Preserve prior runner')
s=(root/'Tools/Run-ForestBranchPlayer.py').read_text(encoding='utf-8-sig')
s=s.replace('four-node candidate','two-new-room candidate').replace('forest-branch','forest-canopy').replace('ForestBranch','ForestCanopy').replace('JumpMushroom','StandOnMantis').replace('MushroomForest','BounceOtherWay').replace('wwr-forest-9ce2e49aa8757c03','wwr-forest-2df1548254742f3d')
s=s.replace("'seconds': .55, 'label': 'fall-original-hazard'","'seconds': .45, 'label': 'fall-original-hazard'")
target.write_text(s,encoding='utf-8')
print(target)
