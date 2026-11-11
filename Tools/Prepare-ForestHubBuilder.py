"""Create a separate twelve-node candidate builder from the accepted ten-node builder."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
folder=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
out=folder/'WindwardForestHubBuilder.cs'
if out.exists():raise RuntimeError('Preserve existing builder')
s=(folder/'WindwardForestForkBuilder.cs').read_text(encoding='utf-8-sig')
s=s.replace('WindwardForestForkBuilder','WindwardForestHubBuilder').replace('ForestFork20261029','ForestHub20261029').replace('stage2-forest-fork-20261029','stage2-forest-hub-20261029').replace('ForestForkHost','ForestHubHost')
s=s.replace('WindwardForestRidgeBuilder','WindwardForestForkBuilder').replace('ForestRidgeHost','ForestForkHost')
s=s.replace('"LonelySticker", "DandelionBounce" };','"LonelySticker", "DandelionBounce", "Rest", "Crossroad" };')
a=s.index('        private static readonly string[] Blocks');b=s.index('        private static IEnumerable<T>',a)
s=s[:a]+'''        private static readonly string[] Blocks = { "forest/572031565/", "forest/1658144489/" };
        private static readonly string[] NewIds = { "wwr-forest-d25d19083cfa2aee", "wwr-forest-ace469229fdc7fa9" };
        private static readonly string[][] Extras = {
            Array.Empty<string>(),
            new[]{"forest/476195035/dandelion-5119023265160500952","forest/1861572191/dandelion-5119023265160500952","forest/84070461/collapsing-platform-2576857570966069325","forest/755032477/collapsing-platform-3726028958213126783","forest-sticker-12"}
        };
'''+s[b:]
s=s.replace('i < 8','i < 10').replace('i - 8','i - 10').replace('i == 8','i == 10')
s=s.replace('var after = new Vector2(before.x, i == 10 ? 97.66f : 88.66f);','var after = new Vector2(i == 10 ? 207.5f : before.x, i == 10 ? 96.66f : 120.66f);')
s=s.replace('"孤独的贴纸 · Lonely Sticker" : "蒲公英接力 · Dandelion Bounce"','"休息处 · Rest" : "岔路长段 · Crossroad"')
s=s.replace('"原秘密墙、上行单向支撑、检查点及forest-sticker-7保持；内部攀登和实际返回待验，未评级。" : "原六蒲公英及独立探头、塌陷平台、秘密墙、原检查点和三条完整危险区"','"原秘密墙、检查点及单向平台保持；安全区继续由唯一宿主持有，尚未运行。" : "同一跟随镜头长段；两原蒲公英、两塌陷平台、贴纸12和检查点，尚未运行。"')
# Use an explicit replacement for the actual current challenge text.
s=s.replace('"原秘密墙、上行单向支撑、检查点及forest-sticker-7保持；内部攀登和实际返回待验，未评级。" : "原六蒲公英及独立探头、塌陷平台、秘密墙、三完整危险区与检查点保持；风中禁用/净空恢复及连续路线待验，未评级。"','"原秘密墙、检查点及单向平台；安全区由唯一宿主持有，独立路线及恢复待验，未评级。" : "原同一跟随镜头长段、两蒲公英/两塌陷平台/贴纸12/检查点；安全区由唯一宿主持有，挑战依据待实际输入，不评级。"')
s=s.replace('i == 10 ? new Rect(151, 94.75f, 40, 23) : new Rect(171, 71.75f, 40, 23)','i == 10 ? new Rect(203, 94.75f, 40, 23) : new Rect(203, 117.75f, 40, 60)')
s=s.replace('so.FindProperty("_connectionBoundary").rectValue', 'so.FindProperty("_authoringSize").vector2IntValue = new Vector2Int(1,i == 10 ? 1 : 3);\n                                so.FindProperty("_connectionBoundary").rectValue')
s=s.replace('Extends the accepted eight-room sample in a separate ten-room candidate workspace.','Extends the accepted ten-room sample in a separate twelve-room candidate workspace.')
s=s.replace('Reference(content.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());','Reference(content.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());\n                            var confiner=camera.GetComponent<Unity.Cinemachine.CinemachineConfiner2D>();\n                            if(confiner!=null){var originalShape=original.Registration.GetComponent<Unity.Cinemachine.CinemachineConfiner2D>().BoundingShape2D;\n                                if(originalShape==null)throw new InvalidOperationException("Source follow boundary missing");\n                                if(confiner.BoundingShape2D==null||!confiner.BoundingShape2D.transform.IsChildOf(content.transform)){\n                                    var shape=UnityEngine.Object.Instantiate(originalShape.gameObject);shape.name=originalShape.name;\n                                    SceneManager.MoveGameObjectToScene(shape,scene);shape.transform.SetParent(content.transform,true);confiner.BoundingShape2D=shape.GetComponents<Collider2D>().Single();\n                                }\n                            }\n')
a=s.index('        private static object Sync(')
head=s[:a]
tail=(root/'Tools/Stage2-ForestHubBuilderTail.cs.txt').read_text(encoding='utf-8-sig')
out.write_text(head+tail,encoding='utf-8')
print(out.relative_to(root).as_posix())
