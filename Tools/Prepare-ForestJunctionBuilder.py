"""Extend accepted twelve-room assets in a separate fourteen-room candidate."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
folder=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
out=folder/'WindwardForestJunctionBuilder.cs'
if out.exists():raise RuntimeError('Preserve existing builder')
s=(folder/'WindwardForestHubBuilder.cs').read_text(encoding='utf-8-sig')
head=s[:s.index('        private static void Span(')]
head=head.replace('WindwardForestHubBuilder','WindwardForestJunctionBuilder').replace('ForestHub20261029','ForestJunction20261029').replace('stage2-forest-hub-20261029','stage2-forest-junction-20261029').replace('ForestHubHost','ForestJunctionHost')
head=head.replace('WindwardForestForkBuilder','WindwardForestHubBuilder').replace('ForestForkHost','ForestHubHost')
head=head.replace('"Rest", "Crossroad" };','"Rest", "Crossroad", "BetweenWallDandelion", "PlatformlessJump" };')
a=head.index('        private static readonly string[] Blocks');b=head.index('        private static IEnumerable<T>',a)
head=head[:a]+'''        private static readonly string[] Blocks = { "forest/1399359012/", "forest/1778836078/" };
        private static readonly string[] NewIds = { "wwr-forest-76b24395fccdde01", "wwr-forest-f832ece3672dc63f" };
        private static readonly string[][] Extras = {
            new[]{"forest/1547821031/collapsing-platform-3726028958213126783","forest/283921825/dandelion-5119023265160500952","forest/516585867/dandelion-5119023265160500952","forest/555435747/dandelion-5119023265160500952","forest/2032080436/dandelion-5119023265160500952","forest/548690551/directional-mushroom-9037270167134032688","forest/627678824/danger-9159914072777334422","forest/1285957919/danger-9159914072777334422","forest/1539804840/danger-9159914072777334422","forest-sticker-8"},
            new[]{"forest/89930769/collapsing-platform-2576857570966069325","forest/1055567370/collapsing-platform-2576857570966069325","forest/24614580/dandelion-5119023265160500952","forest/1706001060/dandelion-5119023265160500952","forest/1697807787/directional-mushroom-9037270167134032688","forest/1009842111/directional-mushroom-4205716329157744143","forest/738074555/danger-9159914072777334422","forest/1157763275/danger-9159914072777334422","forest/1206357502/danger-9159914072777334422","forest/2125452871/danger-9159914072777334422"}
        };
'''+head[b:]
head=head.replace('i < 10','i < 12').replace('i - 10','i - 12').replace('i == 10','i == 12')
head=head.replace('"休息处 · Rest" : "岔路长段 · Crossroad"','"墙间蒲公英 · Between Wall and Dandelion" : "无平台跳跃 · Platformless Jump"')
head=head.replace('var after = new Vector2(i == 12 ? 207.5f : before.x, i == 12 ? 96.66f : 120.66f);','var after = new Vector2(before.x, i == 12 ? 120.66f : 147.66f);')
head=head.replace('new Vector2Int(1,i == 12 ? 1 : 3)','new Vector2Int(1,1)')
head=head.replace('i == 12 ? new Rect(203, 94.75f, 40, 23) : new Rect(203, 117.75f, 40, 60)','i == 12 ? new Rect(243, 113.75f, 40, 24) : new Rect(243, 142.75f, 40, 23)')
head=head.replace('"原秘密墙、检查点及单向平台；安全区由唯一宿主持有，独立路线及恢复待验，未评级。" : "原同一跟随镜头长段、两蒲公英/两塌陷平台/贴纸12/检查点；安全区由唯一宿主持有，挑战依据待实际输入，不评级。"','"原秘密墙、塌陷平台、四蒲公英、方向蘑菇、贴纸8、三危险区与检查点保持；独立通行/路线/恢复待验，未评级。" : "原两塌陷平台、两蒲公英、两方向蘑菇、四危险区与检查点保持；独立通行/路线/恢复待验，未评级。"')
head=head.replace('Extends the accepted ten-room sample in a separate twelve-room candidate workspace.','Extends the accepted twelve-room sample in a separate fourteen-room candidate workspace.')
helpers=s[s.index('        private static void Span('):s.index('        private static object Sync(')]
helpers=helpers.replace('Vector2 size)','Vector2 size, int slot = 1)').replace('intValue != 1','intValue != slot')
tail=(root/'Tools/Stage2-ForestJunctionBuilderTail.cs.txt').read_text(encoding='utf-8-sig')
assert 'i < 10' not in head and 'i - 10' not in head
out.write_text(head+helpers+tail,encoding='utf-8')
print(out.relative_to(root).as_posix())
