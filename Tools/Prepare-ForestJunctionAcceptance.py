"""Reuse the established formal trial/cleanup observer, only for this authorized candidate."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
folder=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
out=folder/'WindwardForestJunctionAcceptance.cs'
if out.exists():raise RuntimeError('Preserve existing observer')
s=(folder/'WindwardForestHubAcceptance.cs').read_text(encoding='utf-8-sig').replace('WindwardForestHubAcceptance','WindwardForestJunctionAcceptance').replace('WindwardForestHubCases','WindwardForestJunctionCases').replace('Windward.ForestHub.Acceptance','Windward.ForestJunction.Acceptance').replace('stage2-forest-hub-20261029','stage2-forest-junction-20261029').replace('Twelve-node candidate','Fourteen-node candidate').replace('Forest hub input','Forest junction input')
s=s.replace('"DandelionBounce_Top","Rest_Bottom","Rest_Top","Crossroad_Bottom"','"Crossroad_RightSlot0","Crossroad_RightSlot2","BetweenWallDandelion_Left","PlatformlessJump_Left"')
a=s.index('        private static readonly string[] Allowed=');b=s.index('\n',a)
names=['C-B','C-P','Save-B','Save-P','Death-B','Death-P','Platform-B','Platform-P1','Platform-P2','Dandelion-BLow','Dandelion-BHigh','Dandelion-BRightLow','Dandelion-BRightHigh','Dandelion-P1','Dandelion-P2','Mushroom-B','Mushroom-P1','Mushroom-P2','Pickup-B','B-MainSingle','C-B-MainAdjacent','P-MainSingle','Cancel']
s=s[:a]+'        private static readonly string[] Allowed=States.Concat(new[]{'+','.join('"'+n+'"' for n in names)+'}).ToArray();'+s[b:]
s=s.replace('"Pickup-C"','"Pickup-B"').replace('name!="D-R"&&name!="R-C"','name!="C-B"&&name!="C-P"')
out.write_text(s,encoding='utf-8')
hub=(folder/'WindwardForestHubCases.cs').read_text(encoding='utf-8-sig')
helpers=hub[hub.index('        private static InputKey[] Keys'):hub.index('        private static string ExpectedCamera')]
reload=hub[hub.index('        private static async UniTaskVoid Reload'):hub.index('        private static (bool finished,InputKey[] keys) MainRoute')]
cases=(root/'Tools/Stage2-ForestJunctionCases.cs.txt').read_text(encoding='utf-8-sig').replace('        // ESTABLISHED_INPUT_HELPERS',helpers).replace('        // ESTABLISHED_FORMAL_RELOAD',reload)
(folder/'WindwardForestJunctionCases.cs').write_text(cases,encoding='utf-8')
print('Prepared explicitly authorized 35 cases in separate Editor observer')
