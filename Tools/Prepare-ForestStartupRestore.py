"""Re-scope the exact backup restoration helper; preserve its original receipt tree."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
target=root/'Tools/Restore-ForestStartupBuildSideEffects.py'
if target.exists():raise RuntimeError('Preserve existing helper')
s=(root/'Tools/Restore-ForestCanopyBuildSideEffects.py').read_text(encoding='utf-8-sig')
s=s.replace('stage2-forest-canopy-acceptance-20261029','stage2-forest-startup-20261029').replace('stage2-forest-canopy-20261029','stage2-forest-startup-20261029')
s=s.replace("if {p.name for p in changed}!={'DefaultLightSans.asset','DingTalk-JinBuTi SDF.asset'}:","if not {p.name for p in changed}<={'DefaultLightSans.asset','DingTalk-JinBuTi SDF.asset'}:")
target.write_text(s,encoding='utf-8')
