using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    internal static class WindwardRoomInterfacePanel
    {
        internal static void Draw(WindwardRoomInterfaceDraft draft)
        {
            if (draft.dedicatedPair)
            {
                EditorGUILayout.LabelField("本图专用配对积木", EditorStyles.boldLabel);
                EditorGUILayout.HelpBox("配对组：" + draft.dedicatedGroup + "。保留真实口位与指定对侧；须成对修改，不可作为通用积木替换。", MessageType.Info);
                return;
            }
            EditorGUILayout.LabelField("标准出入口", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("逐个添加入口、出口或双向口，数量可不同。每屏顶底5槽、左右3槽，槽号从0开始；连续槽属于同一个口。v6按42×24整数步长；外框42w × 24h，核心(42w-2) × (24h-3)。每模块横槽8、竖槽7，左/右/上1、底2；房间外框完整接边且不重叠；生成新内容时直接铺白盒边框和底口单向平台。修改已有内容须另做地形事务。", MessageType.None);
            for (int i = 0; i < draft.entries.Count; i++)
            {
                var e = draft.entries[i]; EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal(); EditorGUILayout.LabelField("接口 " + (i + 1), EditorStyles.boldLabel);
                if (GUILayout.Button("删除", GUILayout.Width(48))) { draft.entries.RemoveAt(i--); EditorGUILayout.EndHorizontal(); EditorGUILayout.EndVertical(); continue; }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.LabelField(e.id, EditorStyles.miniLabel);
                if (!string.IsNullOrEmpty(e.singleKey) && GUILayout.Button("转换为可移动/扩宽接口（生成显式身份映射）"))
                { e.previousKey = e.singleKey; e.singleKey = null; e.id = "opening-" + Guid.NewGuid().ToString("N"); }
                if (!string.IsNullOrEmpty(e.previousKey)) EditorGUILayout.LabelField("身份映射：" + e.previousKey + " → " + e.id, EditorStyles.wordWrappedMiniLabel);
                e.side = (WindwardRoomSide)EditorGUILayout.EnumPopup("所在边", e.side);
                e.firstSlot = EditorGUILayout.IntField("起始槽", e.firstSlot); e.slotCount = EditorGUILayout.IntField("连续槽数", e.slotCount);
                if (e.allowMiddleOnly || (draft.geometryVersion >= 6 && string.IsNullOrEmpty(e.singleKey) &&
                    e.side is (WindwardRoomSide.Left or WindwardRoomSide.Right) && e.firstSlot % 3 == 0 && e.slotCount == 2))
                    e.allowMiddleOnly = EditorGUILayout.Toggle("可变口 · 允许仅中槽", e.allowMiddleOnly);
                int direction = e.entrance && e.exit ? 2 : e.entrance ? 0 : 1;
                direction = EditorGUILayout.Popup("方向", direction, new[] { "入口", "出口", "双向" });
                e.entrance = direction != 1; e.exit = direction != 0;
                e.passage = (WindwardRoomPassage)EditorGUILayout.EnumPopup("通行类型", e.passage);
                if (e.entrance) e.spawn = EditorGUILayout.Vector2Field("入口到达（世界）", e.spawn);
                if (draft.geometryVersion>=5&&e.side==WindwardRoomSide.Bottom&&e.entrance&&e.exit)
                    e.bottomExitGapOffset=EditorGUILayout.FloatField("下行缝距开口左端",e.bottomExitGapOffset);
                if (e.passage is WindwardRoomPassage.Vertical or WindwardRoomPassage.Mechanism)
                    EditorGUILayout.HelpBox("需由房间内容提供对应动作/机关及支撑；几何匹配不代表玩家能到达。", MessageType.None);
                EditorGUILayout.EndVertical();
            }
            if (GUILayout.Button("＋ 添加独立出入口"))
                draft.entries.Add(new WindwardRoomInterfaceDraft.Entry { spawn = draft.origin + new Vector2(2, 11.5f) });
            DrawPreview(draft);
        }
        private static void DrawPreview(WindwardRoomInterfaceDraft draft)
        {
            if (draft.size.x < 1 || draft.size.y < 1) return;
            var area = GUILayoutUtility.GetRect(100, 155); var shape = new Rect(area.x + 20, area.y + 12, area.width - 40, area.height - 24);
            float ratio = 16f*draft.size.x / (9f*draft.size.y);
            if (shape.width / shape.height > ratio) { float width = shape.height * ratio; shape.x += (shape.width - width) / 2; shape.width = width; }
            else { float height = shape.width / ratio; shape.y += (shape.height - height) / 2; shape.height = height; }
            EditorGUI.DrawRect(shape, new Color(.16f,.23f,.29f));
            foreach (var e in draft.entries)
            {
                bool horizontal = e.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
                int count = WindwardRoomPuzzleStandard.SlotsPerUnit(e.side,draft.geometryVersion) * (horizontal ? draft.size.x : draft.size.y);
                bool valid = e.firstSlot >= 0 && e.slotCount > 0 && e.firstSlot + e.slotCount <= count;
                var aperture=valid?WindwardRoomPuzzleStandard.Aperture(draft.Boundary,draft.size,e.side,e.firstSlot,e.slotCount,draft.geometryVersion):default;
                var outer=draft.Boundary;
                float start=horizontal?(aperture.xMin-outer.xMin)/outer.width:(outer.yMax-aperture.yMax)/outer.height;
                float extent=horizontal?aperture.width/outer.width:aperture.height/outer.height;
                if (valid && draft.geometryVersion >= 4)
                {
                    var at=WindwardRoomBoard.ProjectPoint(outer,draft.size,aperture.center,draft.geometryVersion);
                    var full=Vector2.Scale(draft.size,WindwardRoomBoard.ScreenSize);
                    float center=horizontal?at.x/full.x:at.y/full.y;
                    extent=horizontal?aperture.width*WindwardRoomBoard.ProjectionScaleFor(draft.geometryVersion).x/full.x:aperture.height*WindwardRoomBoard.ProjectionScaleFor(draft.geometryVersion).y/full.y;
                    start=center-extent*.5f;
                }
                Rect mark = horizontal ? new Rect(shape.x+start*shape.width,e.side==WindwardRoomSide.Top?shape.y:shape.yMax-9,extent*shape.width,9) :
                    new Rect(e.side==WindwardRoomSide.Left?shape.x:shape.xMax-9,shape.y+start*shape.height,9,extent*shape.height);
                EditorGUI.DrawRect(mark, valid ? Color.white : new Color(1,.4f,.25f));
                GUI.Label(new Rect(mark.center - new Vector2(10, 8), new Vector2(32, 18)), e.entrance && e.exit ? "↔" : e.entrance ? "入" : "出", EditorStyles.miniBoldLabel);
            }
            GUI.Label(new Rect(shape.center - new Vector2(36, 10), new Vector2(90, 22)), draft.size.x + " × " + draft.size.y, EditorStyles.whiteBoldLabel);
        }
        internal static void Edit(WindwardRoomDefinition room, WindwardRoomGraph graph, WindwardRoomInterfaceDraft draft, ref bool confirmed, Action<string, bool> report)
        {
            draft.size = EditorGUILayout.Vector2IntField("编辑宽 × 高", draft.size);
            Draw(draft);
            EditorGUILayout.HelpBox("应用不拉伸/裁切内部内容，不移动世界原点；接口描述、连接和实际触发区一起进入Undo。内容场景保持打开且未保存，检查后保存。", MessageType.None);
            var problems = draft.Problems(room);
            foreach (string problem in problems) EditorGUILayout.HelpBox(problem, MessageType.Error);
            WindwardRoomConnection[] affected = Array.Empty<WindwardRoomConnection>();
            if (problems.Length == 0) affected = draft.Affected(graph, room);
            string proposal = JsonUtility.ToJson(draft) + EditorJsonUtility.ToJson(room) + (graph == null ? "" : EditorJsonUtility.ToJson(graph));
            if (draft.confirmedProposal != proposal) confirmed = false;
            foreach (var edge in affected) EditorGUILayout.LabelField("将断开：" + edge.fromRoom + "/" + edge.fromPort + " → " + edge.toRoom + "/" + edge.toPort, EditorStyles.wordWrappedMiniLabel);
            if (room.PuzzleGeometryVersion == 0 || affected.Length > 0)
                confirmed = EditorGUILayout.ToggleLeft("确认规范化此房间及以上连接变化（保留内容与身份）", confirmed);
            draft.confirmedProposal = proposal;
            using (new EditorGUI.DisabledScope(problems.Length > 0 || (room.PuzzleGeometryVersion == 0 || affected.Length > 0) && !confirmed))
                if (GUILayout.Button("应用尺寸与出入口"))
                {
                    try { draft.Apply(room, graph, confirmed); report("尺寸与出入口已应用；实际内容未裁切，场景与资产待保存。", false); }
                    catch (Exception error) { report(error.Message, true); }
                }
        }
    }
}
