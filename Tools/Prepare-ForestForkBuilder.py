"""Derive a separate candidate builder; never execute or replace the accepted builder."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path

root = Path(__file__).resolve().parents[1]
folder = root / 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
out = folder / 'WindwardForestForkBuilder.cs'
if out.exists():
    raise RuntimeError('Preserve existing builder')
s = (folder / 'WindwardForestRidgeBuilder.cs').read_text(encoding='utf-8-sig')
s = s.replace('WindwardForestRidgeBuilder', 'WindwardForestForkBuilder')
s = s.replace('WindwardForestCanopyBuilder', 'WindwardForestRidgeBuilder')
s = s.replace('ForestRidge20261029', 'ForestFork20261029').replace('stage2-forest-ridge-20261029', 'stage2-forest-fork-20261029')
s = s.replace('"StickerBehind", "FlyingMantis" };', '"StickerBehind", "FlyingMantis", "LonelySticker", "DandelionBounce" };')
a = s.index('        private static readonly string[] Blocks')
b = s.index('        private static IEnumerable<T>', a)
s = s[:a] + '''        private static readonly string[] Blocks = { "forest/521500712/", "forest/1547666139/" };
        private static readonly string[] NewIds = { "wwr-forest-ec85df5390f4b76a", "wwr-forest-9e2f1d664212f5a5" };
        private static readonly string[][] Extras = {
            new[] { "forest-sticker-7" },
            new[] { "forest/313498079/dandelion-5119023265160500952", "forest/584422933/dandelion-5119023265160500952", "forest/1070059494/dandelion-5119023265160500952", "forest/1202079908/dandelion-5119023265160500952", "forest/1225952782/dandelion-5119023265160500952", "forest/1332977773/dandelion-5119023265160500952", "forest/880314573/collapsing-platform-3726028958213126783", "forest/828393676/danger-9159914072777334422", "forest/1260924241/danger-9159914072777334422", "forest/2007632137/danger-9159914072777334422" }
        };
''' + s[b:]
a = s.index('        private static void Span(')
content = s[:a]
content = content.replace('i < 6', 'i < 8').replace('i - 6', 'i - 8').replace('i == 6', 'i == 8')
content = content.replace('WindwardForestRidgeBuilder.Root + "/ForestCanopyHost.unity"', 'WindwardForestRidgeBuilder.Root + "/ForestRidgeHost.unity"')
content = content.replace('Root + "/ForestRidgeHost.unity"', 'Root + "/ForestForkHost.unity"')
# Keep the accepted host as source, and use a separate host as destination.
content = content.replace('WindwardForestRidgeBuilder.Root + "/ForestForkHost.unity"', 'WindwardForestRidgeBuilder.Root + "/ForestRidgeHost.unity"')
content = content.replace('"背后的贴纸 · Sticker behind" : "飞行螳螂 · Flying Mantis"', '"孤独的贴纸 · Lonely Sticker" : "蒲公英接力 · Dandelion Bounce"')
content = content.replace('"原两塌陷平台、两方向蘑菇、两检查点、五条完整危险区、秘密墙与原贴纸保持；待验证连续上行/横向出口，未评级。" : "原螳螂及完整七格塌陷平台、三方向蘑菇、两检查点、五条完整危险区与秘密墙保持；未评级。"', '"原秘密墙、上行单向支撑、检查点及forest-sticker-7保持；内部攀登和实际返回待验，未评级。" : "原六蒲公英及独立探头、塌陷平台、秘密墙、三完整危险区与检查点保持；风中禁用/净空恢复及连续路线待验，未评级。"')
content = content.replace('i == 8 ? (before.x < 110 ? 81.66f : 84.66f) : (before.x < 150 ? 88.66f : 85.66f)', 'i == 8 ? 97.66f : 88.66f')
content = content.replace('i == 8 ? new Rect(91, 77.75f, 40, 23) : new Rect(131, 71.75f, 40, 23)', 'i == 8 ? new Rect(151, 94.75f, 40, 23) : new Rect(171, 71.75f, 40, 23)')
content = content.replace('Extends the immutable six-room sample in a separate eight-room workspace.', 'Extends the accepted eight-room sample in a separate ten-room candidate workspace.')
utils = s[a:s.index('        private static object Sync(', a)]
tail = r'''        private static object Sync(WindwardRoomDefinition room, int i)
        {
            var scene = EditorSceneManager.OpenScene(room.ContentScenePath, OpenSceneMode.Additive);
            try
            {
                var content = Components<WindwardRoomContent>(scene).Single();
                var box = content.cameraTrigger.GetComponent<BoxCollider2D>(); Physics2D.SyncTransforms(); var before = box.bounds;
                var min = before.min; var max = before.max;
                if (i == 7) { max.x = 171; max.y = 94.75f; }
                if (i == 8) min.y = 94.75f;
                if (i == 9) min.x = 171;
                box.transform.position = new Vector3((min.x + max.x) / 2, (min.y + max.y) / 2, box.transform.position.z);
                box.offset = Vector2.zero; box.size = new Vector2(max.x - min.x, max.y - min.y);
                foreach (var port in room.Ports.Where(p => p.enabled))
                {
                    var portal = Components<WindwardRoomPortal>(scene).SingleOrDefault(p => p.portKey == port.Key);
                    if (portal == null) { portal = new GameObject("Port_" + port.Key.Replace('/', '_')).AddComponent<WindwardRoomPortal>(); portal.transform.SetParent(content.transform, false); }
                    portal.transform.position = room.Anchor(port); portal.content = content; portal.portKey = port.Key; portal.side = port.side; portal.anchor = room.Anchor(port);
                    portal.GetComponent<BoxCollider2D>().isTrigger = true; portal.GetComponent<BoxCollider2D>().size = port.triggerSize;
                }
                EditorSceneManager.SaveScene(scene);
                return new { path = scene.path, before = new[] { before.min.x, before.min.y, before.max.x, before.max.y }, after = new[] { min.x, min.y, max.x, max.y }, cameraPoseMoved = false };
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }
        public static string CreateWiring()
        {
            RequireIdle();
            if (!AssetDatabase.IsValidFolder(Root) || AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(Root + "/ForestFork_Graph.asset") != null) throw new InvalidOperationException("Missing content or existing wiring.");
            var rooms = Names.Select(n => AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(Root + "/" + n + ".asset")).ToArray();
            if (rooms.Any(r => r == null)) throw new InvalidOperationException("Incomplete content.");
            Span(rooms[7], WindwardRoomSide.Top, 157, 161); Span(rooms[8], WindwardRoomSide.Bottom, 157, 161);
            Span(rooms[7], WindwardRoomSide.Right, 87.75f, 91.75f); Span(rooms[9], WindwardRoomSide.Left, 87.75f, 91.75f);
            Port(rooms[7], WindwardRoomSide.Top, new Vector2(155, 90.66f), new Vector2(4, 1));
            Port(rooms[7], WindwardRoomSide.Right, new Vector2(169.5f, 88.66f), new Vector2(1, 4));
            Port(rooms[8], WindwardRoomSide.Bottom, new Vector2(154.64f, 97.66f), new Vector2(4, 1));
            Port(rooms[9], WindwardRoomSide.Left, new Vector2(175.5f, 89.66f), new Vector2(1, 4));
            using (var so = new SerializedObject(rooms[7]))
            {
                so.FindProperty("_normalization").stringValue += "；仅新Fork副本增加Top/1(159,94.75)、Right/1(171,89.75)，固定区段分别[157,161]/[87.75,91.75]，出生(155,90.66)/(169.5,88.66)；检测上边93→94.75、右边170.25→171；原地图/旧左口/检查点/机关保持，新连接待验。";
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            Text(rooms[7], "_validationStatus", "旧八节点限定证据保持；仅新副本上口/右口及两新邻居待验，未评级");
            Text(rooms[8], "_normalization", "原上行开口x[157,161]；Bottom/1(159,94.75)，出生(154.64,97.66)。检测下沿96→94.75，检查点恢复(154.64,98.5)→(154.64,97.66)，触发器不动。原四单向支撑和内部内容保持，实际返回方向待验；不把右侧未通过下行口接到Dandelion。");
            Text(rooms[9], "_normalization", "原左开口y[87.75,91.75]；Left/1(171,89.75)，出生(175.5,89.66)选在原上一级台阶并保留已有地面挥旗向左反冲余量。检测左边171.75→171；原检查点恢复(172.99,88.46)→(172.99,88.66)，触发器不动；原地形/平台/六蒲公英与三危险区保持，实际通行待验。");
            var active = SceneManager.GetActiveScene(); var mapping = new List<object>();
            try
            {
                for (int i = 7; i < 10; i++)
                {
                    rooms[i].Validate();
                    mapping.Add(new { rooms[i].RoomId, scene = Sync(rooms[i], i), ports = rooms[i].Ports.Where(p => p.enabled).Select(p => new { p.Key, anchor = new[] { rooms[i].Anchor(p).x, rooms[i].Anchor(p).y }, spawn = new[] { p.spawn.x, p.spawn.y }, size = new[] { p.triggerSize.x, p.triggerSize.y } }).ToArray(), spans = rooms[i].EdgeSpans });
                    AssetDatabase.SaveAssetIfDirty(rooms[i]);
                }
                var old = AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(WindwardForestRidgeBuilder.Root + "/ForestRidge_Graph.asset");
                var graph = ScriptableObject.CreateInstance<WindwardRoomGraph>();
                graph.nodes = rooms.Select(r => new WindwardRoomNode { room = r, authoredWorldOrigin = Vector2.zero }).ToArray();
                graph.connections = old.connections.Select(c => new WindwardRoomConnection { fromRoom = c.fromRoom, fromPort = c.fromPort, toRoom = c.toRoom, toPort = c.toPort, bidirectional = c.bidirectional }).Concat(new[] {
                    new WindwardRoomConnection { fromRoom = rooms[7].RoomId, fromPort = "Top/1", toRoom = rooms[8].RoomId, toPort = "Bottom/1" },
                    new WindwardRoomConnection { fromRoom = rooms[7].RoomId, fromPort = "Right/1", toRoom = rooms[9].RoomId, toPort = "Left/1" } }).ToArray();
                graph.Validate(); AssetDatabase.CreateAsset(graph, Root + "/ForestFork_Graph.asset"); WindwardRoomBoard.Arrange(graph); AssetDatabase.SaveAssetIfDirty(graph);
                var source = AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/forestLevel.asset"); int count = 0;
                for (int i = 0; i < rooms.Length; i++) foreach (var port in rooms[i].Ports.Where(p => p.enabled)) foreach (bool neighbors in new[] { false, true }) foreach (int state in new[] { 0, 1, 2 })
                {
                    string label = Names[i] + "_" + port.side + (neighbors ? "_Adjacent" : "_Single") + new[] { "_Locked", "_Ready", "_Spent" }[state]; string path = Root + "/" + label;
                    var trial = ScriptableObject.CreateInstance<WindwardRoomTrial>(); trial.graph = graph; trial.startRoom = rooms[i].RoomId; trial.startPort = port.Key; trial.includeNeighbors = neighbors; trial.waveUnlocked = state != 0; trial.waveUses = state == 1 ? 1 : 0; trial.initialHealth = source.PlayerConfig.Scheme.Life.Initial; AssetDatabase.CreateAsset(trial, path + "_Trial.asset");
                    var config = UnityEngine.Object.Instantiate(source.PlayerConfig); Text(config, "_scene", "ForestForkHost"); config.Configure(config.Graph, port.spawn); AssetDatabase.CreateAsset(config, path + "_Config.asset");
                    var level = UnityEngine.Object.Instantiate(source); level.name = "森林分岔 " + label; Text(level, "_levelId", "windward-forest-fork-" + label.ToLowerInvariant()); Text(level, "_scenePath", Root + "/ForestForkHost.unity"); Reference(level, "_playerConfig", config); Reference(level, "_roomTrial", trial); Reference(level, "_next", null); AssetDatabase.CreateAsset(level, path + "_Level.asset"); count++;
                }
                File.WriteAllText(Evidence + "/interface-wiring.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { status = "Candidate only; new reciprocal passage and source platform return direction not accepted until runtime", presets = count, mapping }, Newtonsoft.Json.Formatting.Indented));
                return Root + "/ForestFork_Graph.asset";
            }
            finally { if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active); }
        }
    }
}
'''
assert 'i < 6' not in content and 'i - 6' not in content
assert 'ForestCanopy' not in content
assert 'new Rect(151, 94.75f, 40, 23)' in content
assert 'i == 8 ? 97.66f : 88.66f' in content
out.write_text(content + utils + tail, encoding='utf-8')
print(out.relative_to(root).as_posix())
