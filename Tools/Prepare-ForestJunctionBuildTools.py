"""Prepare authorized native checks; this script never starts Unity, builds, or Player."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
t=root/'Tools'
def save(name,text):
    p=t/name
    if p.exists():raise RuntimeError('Preserve prepared '+name)
    p.write_text(text,encoding='utf-8')
s=(t/'Stage2-ForestHubBuildBoot.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace('WindwardForestHubBuilder','WindwardForestJunctionBuilder').replace('ForestHubBuildBoot','ForestJunctionBuildBoot').replace('ForestHub_Graph','ForestJunction_Graph').replace('ForestHubHost','ForestJunctionHost').replace('Rest_Top_Adjacent_Ready','Crossroad_RightSlot2_Adjacent_Ready')
s=s.replace('WindwardForestForkBuilder','WindwardForestHubBuilder').replace('ForestForkBuildBoot','ForestHubBuildBoot')
s=s.replace('Selected native Rest top to Crossroad checkpoint, same-session loading and isolated save/continue/menu cleanup; full routes remain Editor scope; Crossroad own-hazard recovery is not claimed','Selected native Crossroad low-right port to Between, original hazard recovery and isolated save/continue/menu cleanup; full routes remain Editor scope; Crossroad own-checkpoint recovery is not claimed')
save('Stage2-ForestJunctionBuildBoot.cs.txt',s)
s=(t/'Restore-ForestHubBuildSideEffects.py').read_text(encoding='utf-8-sig').replace('stage2-forest-hub-20261029','stage2-forest-junction-20261029').replace('Hub build','Junction build')
save('Restore-ForestJunctionBuildSideEffects.py',s)
s=(t/'Run-ForestForkPlayer.py').read_text(encoding='utf-8-sig').replace('stage2-forest-fork-20261029','stage2-forest-junction-20261029').replace('Stage2-ForestFork-R1-20261029','Stage2-ForestJunction-R1-20261029').replace('forest-fork','forest-junction')
a=s.index('    steps = [');b=s.index("    (root / 'delta-command.json')",a)
s=s[:a]+"    steps = json.loads((workspace/'Tools/Stage2-ForestJunctionPlayerPlan.json').read_text(encoding='utf-8-sig'))\n"+s[b:]
a=s.index("    result['scenarioPassed'] =");b=s.index("    (root / 'delta-command.json').write_text(json.dumps({'id': 'quit'",a)
s=s[:a]+'''    result['scenarioPassed'] = (result['driverCompleted'] and not result['roomErrors'] and result['maxPlayers'] == 1
        and result['maxDeaths'] == 1 and len(result['rooms']) == 2
        and labels['Between-checkpoint']['room'] == 'wwr-forest-76b24395fccdde01'
        and labels['Between-checkpoint']['ground']
        and labels['Between-recovery']['room'] == 'wwr-forest-76b24395fccdde01'
        and labels['Between-recovery']['ground']
        and labels['loaded-Crossroad']['playerIdentity'] == labels['Between-recovery']['playerIdentity']
        and len(labels['loaded-Crossroad']['roomContent']) == 4
        and len(labels['Between-checkpoint']['roomContent']) == 2
        and labels['loaded-Crossroad']['RunId'] == labels['save-return-continue']['RunId']
        and labels['save-return-continue']['room'] == 'wwr-forest-76b24395fccdde01'
        and len(labels['save-return-continue']['roomContent']) == 2
        and labels['continue-stable']['ground']
        and labels['return-menu']['playerCount'] == 0)
'''+s[b:]
save('Run-ForestJunctionPlayer.py',s)
print('Prepared guarded build boot, exact side-effect restoration, selected native runner')
