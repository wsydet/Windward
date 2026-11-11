"""Prepare selected formal-trial observers without touching the accepted fourteen-room driver."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
folder=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
out=folder/'WindwardForestWestAcceptance.cs'
if out.exists():raise RuntimeError('Preserve existing West observer')
s=(folder/'WindwardForestJunctionAcceptance.cs').read_text(encoding='utf-8-sig')
for a,b in [('WindwardForestJunction','WindwardForestWest'),('Windward.ForestJunction.Acceptance','Windward.ForestWest.Acceptance'),('stage2-forest-junction-20261029','stage2-forest-west-20261030'),('Fourteen-node','Sixteen-node'),('Forest junction input','Forest west input')]:s=s.replace(a,b)
s=s.replace('"Crossroad_RightSlot0","Crossroad_RightSlot2","BetweenWallDandelion_Left","PlatformlessJump_Left"','"Crossroad_LeftSlot0","Crossroad_LeftSlot2","TravelWithMantis_Right","FallingMantis_Right"')
a=s.index('        private static readonly string[] Allowed=');b=s.index('\n',a)
names=['C-T','C-F','Save-T','Save-F','Death-T','Death-F','Carrier-T','Carrier-F','Dandelion-FLeft','Dandelion-FLow','Dandelion-FHigh','Mushroom-T','Mushroom-F','Pickup-T1','Pickup-T11','Pickup-F9','T-MainSingle','C-T-MainAdjacent','F-MainSingle','Cancel']
s=s[:a]+'        private static readonly string[] Allowed=States.Concat(new[]{'+','.join('"'+n+'"' for n in names)+'}).ToArray();'+s[b:]
s=s.replace('if(source.name.StartsWith("forest/548690551/"))_betweenMushroomLaunches++;','')
s=s.replace('name!="Pickup-B"','!name.StartsWith("Pickup-")').replace('name!="C-B"&&name!="C-P"','name!="C-T"&&name!="C-F"')
s=s.replace('c.WeakBits,x=c.transform.position.x,y=c.transform.position.y','c.WeakBits,c.Returning,view=c.GetComponent<WindwardCarrierPresentation>()==null?null:new{c.GetComponent<WindwardCarrierPresentation>().ReturnCount,c.GetComponent<WindwardCarrierPresentation>().OriginEventCount,c.GetComponent<WindwardCarrierPresentation>().DeathReturnRequests},x=c.transform.position.x,y=c.transform.position.y')
out.write_text(s,encoding='utf-8')
print('Prepared selected West formal-trial observer; execution requires explicit case names')
