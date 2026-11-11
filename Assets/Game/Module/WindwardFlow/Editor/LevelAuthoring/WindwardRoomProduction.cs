using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Ember.Core;
using Ember.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>项目制作计划复用RoomDefinition；回执只记录阶段及证据，不推断运行验收。</summary>
    [InitializeOnLoad]
    public static class WindwardRoomProduction
    {
        private static readonly IDisposable Scope;
        static WindwardRoomProduction() => Scope = EmberExtensionDocuments.RegisterModuleScope(
            "windward.level-authoring", "platformer-2d", () =>
                typeof(WindwardFlowModule).GetCustomAttribute<EmberModuleAttribute>()?.Enabled == true &&
                typeof(Game.Player.PlayerModule).GetCustomAttribute<EmberModuleAttribute>()?.Enabled == true);

        [Serializable]
        public sealed class Options
        {
            public string theme, triggerObjectPlan;
            [NonSerialized] public WindwardRoomInterfaceDraft interfaces;
            public WindwardAbilityProfile before, after, grants;
            public string grantId;
            public string[] afterPorts = Array.Empty<string>();
            public WindwardRoomPort[] ports = Array.Empty<WindwardRoomPort>();
            public WindwardRoomOpening[] openings = Array.Empty<WindwardRoomOpening>();
        }
        public static void RequireExecution()
        {
            var reason = EmberProjectSetup.GetTemplateSkillExecutionBlockReason("windward-create-room");
            if (!string.IsNullOrEmpty(reason)) throw new InvalidOperationException(reason);
        }
        public static void GenerateContent(WindwardRoomDefinition room)
        { RequireExecution(); WindwardRoomCreator.GenerateContent(room); }
        public static void CreateDefaultTrials(WindwardRoomDefinition room, WindwardRoomGraph graph)
        { RequireExecution(); WindwardRoomCreator.CreateDefaultTrials(room, graph); }
        public static WindwardLevel CreateTrialPreset(string folder, WindwardRoomDefinition room, WindwardRoomGraph graph,
            WindwardLevel source, string startPort, bool adjacent, bool spent = false, bool afterUnlock = false, bool bindSharedGraph = true, bool authoringReview = false)
        { RequireExecution(); return WindwardRoomCreator.CreateTrialPreset(folder, room, graph, source, startPort, adjacent, spent, afterUnlock, bindSharedGraph, authoringReview); }
        public static WindwardRoomDefinition CreatePlan(string folder, string title, Vector2Int size, Rect boundary,
            Vector2 spawn, WindwardRoomDefinition camera, WindwardLevel gameplay, Options options)
        {
            RequireExecution();
            if (options == null || string.IsNullOrWhiteSpace(options.theme) || options.before == null || gameplay?.PlayerConfig?.Powers == null)
                throw new ArgumentException("先选择主题、真实能力、镜头及玩法方案。");
            options.before.Capture(gameplay.PlayerConfig.Powers);
            // 所有校验先在临时副本完成，错误计划不创建目录。
            var probe = ScriptableObject.CreateInstance<WindwardRoomDefinition>();
            try
            {
                Configure(probe, options);
                if (options.after != null && string.IsNullOrWhiteSpace(options.triggerObjectPlan))
                    throw new ArgumentException("解锁关需要逐关明确触发对象和完成条件，不能以进入房间代替。");
                new WindwardRoomAbilityRoute(probe, gameplay.PlayerConfig.Powers);
            }
            finally { UnityEngine.Object.DestroyImmediate(probe); }
            var room = WindwardRoomCreator.CreatePlan(folder, title, size, boundary, spawn, camera, gameplay,
                candidate => Configure(candidate, options));
            EditorUtility.SetDirty(room); AssetDatabase.SaveAssetIfDirty(room);
            WriteReceipt(room, null, "plan", ""); return room;
        }
        /// <summary>仅为旧图接缝补连接房：保持来源LegacyDiagnostic能力装配，不擅自给旧章节新增Profile。</summary>
        public static WindwardRoomDefinition CreateLegacyConnectorPlan(string folder,string title,Rect boundary,
            Vector2 spawn,WindwardRoomDefinition camera,WindwardLevel source,string theme,WindwardRoomInterfaceDraft interfaces)
        {
            RequireExecution();
            if(source?.RoomTrial==null||source.RoomTrial.abilityMode!=WindwardAbilityTrialMode.LegacyDiagnostic||
                source.RoomTrial.graph==null||source.RoomTrial.graph.HasAbilityRules||interfaces==null||
                interfaces.entries.Count!=2||interfaces.size!=Vector2Int.one||string.IsNullOrWhiteSpace(theme))
                throw new InvalidOperationException("仅用于明确旧能力诊断图的双口连接样板；普通新关仍须选择真实Profile。");
            var room=WindwardRoomCreator.CreatePlan(folder,title,Vector2Int.one,boundary,spawn,camera,source,candidate=>{
                var so=new SerializedObject(candidate);so.FindProperty("_authoringTheme").stringValue=theme;
                so.ApplyModifiedPropertiesWithoutUndo();interfaces.Configure(candidate);
            });
            WriteReceipt(room,null,"plan","");return room;
        }
        private static bool KeepsLegacyAbilities(WindwardRoomDefinition room) => room.AbilityProfile==null&&
            room.AuthoringGameplayTemplate?.RoomTrial is {abilityMode:WindwardAbilityTrialMode.LegacyDiagnostic} trial&&
            trial.graph!=null&&!trial.graph.HasAbilityRules;
        /// <summary>为原能力未迁移的章节保存独立效果检查入口，明确保留诊断身份，不能冒充正式资格。</summary>
        public static WindwardLevel CreateLegacyPreservationTrial(string folder,WindwardRoomDefinition room,
            WindwardRoomGraph graph,WindwardLevel source)
        {
            RequireExecution();
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||
                !KeepsLegacyAbilities(room)||source!=room.AuthoringGameplayTemplate||!room.HasContentScene||
                !graph.nodes.Any(n=>n.room==room)||graph.HasAbilityRules||source.PlayerConfig==null||
                !folder.StartsWith(WindwardAuthoringAssets.Root+"/",StringComparison.Ordinal)||folder.Split('/').Any(p=>p is "." or ".."))
                throw new InvalidOperationException("需保持原能力模式的已保存内容、明确来源与所在旧图。");
            if(Directory.Exists(folder)||AssetDatabase.IsValidFolder(folder))throw new IOException("效果入口已存在，拒绝覆盖。");
            graph.Validate();var trial=UnityEngine.Object.Instantiate(source.RoomTrial);
            trial.graph=graph;trial.startRoom=room.RoomId;trial.startPort="";trial.includeNeighbors=true;trial.authoringReview=true;
            trial.worldConditions="保留原能力诊断装配；新尺寸重构效果检查，不代表正式能力路线资格";
            try { using(trial.Capture(source.PlayerConfig.Powers,room.TrialEntryCheckpointId(""))){} }
            catch{UnityEngine.Object.DestroyImmediate(trial);throw;}
            WindwardAuthoringAssets.EnsureFolder(folder);AssetDatabase.CreateAsset(trial,folder+"/Trial.asset");
            var config=UnityEngine.Object.Instantiate(source.PlayerConfig);config.Configure(config.Graph,room.DefaultSpawn);
            AssetDatabase.CreateAsset(config,folder+"/Config.asset");
            var level=UnityEngine.Object.Instantiate(source);var so=new SerializedObject(level);
            so.FindProperty("_levelId").stringValue="windward-preserved-"+Guid.NewGuid().ToString("N");
            so.FindProperty("_entrySpawnId").stringValue=room.TrialEntryCheckpointId("");
            so.FindProperty("_playerConfig").objectReferenceValue=config;so.FindProperty("_roomTrial").objectReferenceValue=trial;
            so.FindProperty("_next").objectReferenceValue=null;so.FindProperty("_chapterRoute").objectReferenceValue=null;
            so.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.CreateAsset(level,folder+"/Level.asset");
            AssetDatabase.SaveAssetIfDirty(trial);AssetDatabase.SaveAssetIfDirty(config);AssetDatabase.SaveAssetIfDirty(level);
            WriteReceipt(room,graph,"trial-presets","");return level;
        }
        private static void Configure(WindwardRoomDefinition room, Options options)
        {
            using var so = new SerializedObject(room);
            so.FindProperty("_authoringTheme").stringValue = options.theme;
            so.FindProperty("_unlockTriggerPlan").stringValue = options.triggerObjectPlan;
            so.FindProperty("_abilityProfile").objectReferenceValue = options.before;
            // 用Unity序列化克隆，调用方随后修改Options不能改写计划。
            so.ApplyModifiedPropertiesWithoutUndo();
            room.unlockAfterProfile = options.after; room.grantProfile = options.grants; room.grantEventId = options.grantId;
            room.afterAbilityPorts = options.afterPorts == null ? Array.Empty<string>() : (string[])options.afterPorts.Clone();
            if (options.ports?.Length > 0 || options.openings?.Length > 0)
            {
                var data = JsonUtility.FromJson<Endpoints>(JsonUtility.ToJson(new Endpoints { _ports = options.ports, _openings = options.openings }));
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(data), room);
            }
            options.interfaces?.Configure(room);
        }
        [Serializable] private sealed class Endpoints
        { public WindwardRoomPort[] _ports; public WindwardRoomOpening[] _openings; }

        public static string WriteReceipt(WindwardRoomDefinition room, WindwardRoomGraph graph, string stage, string evidence)
        {
            RequireExecution();
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorUtility.IsPersistent(room))
                throw new InvalidOperationException("先停止试玩并保留原场景，再记录已保存的计划。");
            if (!new[] { "plan", "empty-content", "trial-presets", "whitebox", "runtime", "art", "handoff" }.Contains(stage))
                throw new ArgumentException("未知制作阶段。");
            bool legacy=KeepsLegacyAbilities(room);
            if (string.IsNullOrWhiteSpace(room.AuthoringTheme) || room.AbilityProfile == null&&!legacy)
                throw new InvalidOperationException("历史小关缺少新制作计划；先显式核对主题与能力，不自动迁移。");
            if (stage is "whitebox" or "runtime" or "art" or "handoff")
            {
                string full = Path.GetFullPath(evidence ?? ""); string docs = Path.GetFullPath("docs") + Path.DirectorySeparatorChar;
                if (!full.StartsWith(docs, StringComparison.OrdinalIgnoreCase) || !File.Exists(full))
                    throw new ArgumentException("该阶段需要已保存的项目文档证据；回执不代替输入、通行或人工签收。");
            }
            if(string.IsNullOrWhiteSpace(room.RoomId) || room.RoomId.IndexOfAny(Path.GetInvalidFileNameChars())>=0 || room.RoomId is "." or "..")
                throw new ArgumentException("小关身份不适用于制作回执目录。");
            string directory = "docs/implementation/room-production/" + room.RoomId;
            Directory.CreateDirectory(directory);
            string path = directory + "/" + DateTime.UtcNow.ToString("yyyyMMddTHHmmssfffffffZ") + "-" + stage + ".json";
            File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(new {
                schemaVersion = 1, stage, evidence, roomId = room.RoomId, sceneGuid = room.ContentSceneGuid,
                room = AssetDatabase.GetAssetPath(room), graph = AssetDatabase.GetAssetPath(graph),
                theme = room.AuthoringTheme, triggerObjectPlan = room.UnlockTriggerPlan,
                abilityMode=legacy?"LegacyDiagnostic source preserved; formal profile pending":"Profile",
                allowed = room.AbilityProfile?.Describe().AllowedIds,
                after = room.unlockAfterProfile?.Describe().AllowedIds, grants = room.grantProfile?.Describe().AllowedIds,
                room.grantEventId, room.afterAbilityPorts, plan = EditorJsonUtility.ToJson(room),
                verification = "阶段记录及外部证据；不自动宣称白盒、运行、美术或人工验收通过"
            }, Newtonsoft.Json.Formatting.Indented), new System.Text.UTF8Encoding(false));
            return path;
        }
    }
}
