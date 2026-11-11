using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Correct two low entrance identities while retaining the measured physical mouths.</summary>
    public static class WindwardForestCrownPortCorrection
    {
        public static void Apply()
        {
            const string root=WindwardForestCrownBuilder.Root;
            const string receipt=WindwardForestCrownBuilder.Evidence+"/low-entrance-slot-correction.json";
            if(Application.dataPath!="C:/Users/wuyu/My/Windward/Assets"||EditorApplication.isPlayingOrWillChangePlaymode||
               EditorApplication.isCompiling||EditorApplication.isUpdating||EditorUtility.scriptCompilationFailed||File.Exists(receipt))
                throw new InvalidOperationException("Compiled idle target and fresh correction required.");
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Preserve unsaved scenes.");
            var graph=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestCrownBuilder.GraphPath));
            var ids=new[]{WindwardForestCrownBuilder.W,WindwardForestCrownBuilder.E};
            var rows=new System.Collections.Generic.List<object>();
            var active=SceneManager.GetActiveScene();
            foreach(string id in ids)
            {
                var room=graph.Room(id);var old=room.Port("Left/1");var target=room.Ports.Single(p=>p.Key=="Left/2");
                if(target.enabled)throw new InvalidOperationException("Target slot occupied.");
                Vector2 anchor=room.Anchor(old),spawn=old.spawn,size=old.triggerSize;
                var span=room.EdgeSpans.Single(s=>s.side==WindwardRoomSide.Left&&s.unit==0);
                var previous=new[]{span.min,span.max};
                // Three equal subsegments remain. The lower subsegment midpoint is the original measured mouth.
                span.min=anchor.y-1;span.max=anchor.y+5;
                target.enabled=true;target.entrance=old.entrance;target.exit=old.exit;target.spawn=spawn;target.triggerSize=size;
                old.enabled=false;old.spawn=Vector2.zero;
                room.Validate();if(Vector2.Distance(room.Anchor(target),anchor)>.0001f)throw new InvalidOperationException("Physical mouth moved.");
                var so=new SerializedObject(room);var note=so.FindProperty("_normalization");
                note.stringValue+=$"；用户核对预览后，左下原通道Left/1→Left/2，固定等分区段[{previous[0]},{previous[1]}]→[{span.min},{span.max}]；实际锚点{anchor}、出生{spawn}、触发尺寸{size}及全部源地形不变。";
                so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(room);AssetDatabase.SaveAssetIfDirty(room);
                var scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
                try
                {
                    var portal=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardRoomPortal>(true)).Single(p=>p.portKey=="Left/1");
                    if(portal.anchor!=anchor||(Vector2)portal.transform.position!=anchor||portal.GetComponent<BoxCollider2D>().size!=size)
                        throw new InvalidOperationException("Existing physical portal mismatch.");
                    portal.portKey="Left/2";portal.name="__RoomPortal_Left_2";EditorUtility.SetDirty(portal);
                    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                }
                finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
                rows.Add(new{room.RoomId,before="Left/1",after="Left/2",anchor=new[]{anchor.x,anchor.y},spawn=new[]{spawn.x,spawn.y},trigger=new[]{size.x,size.y},oldSpan=previous,newSpan=new[]{span.min,span.max},contentGuid=room.ContentSceneGuid});
            }
            int endpoints=0;
            foreach(var edge in graph.connections)
            {
                if(ids.Contains(edge.fromRoom)&&edge.fromPort=="Left/1"){edge.fromPort="Left/2";endpoints++;}
                if(ids.Contains(edge.toRoom)&&edge.toPort=="Left/1"){edge.toPort="Left/2";endpoints++;}
            }
            int trials=0;
            foreach(string path in AssetDatabase.FindAssets("t:WindwardRoomTrial",new[]{root}).Select(AssetDatabase.GUIDToAssetPath))
            {
                var trial=AssetDatabase.LoadAssetAtPath<WindwardRoomTrial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
                if(ids.Contains(trial.startRoom)&&trial.startPort=="Left/1")
                {trial.startPort="Left/2";EditorUtility.SetDirty(trial);AssetDatabase.SaveAssetIfDirty(trial);trials++;}
            }
            if(endpoints!=2||trials!=12)throw new InvalidOperationException("Unexpected migration scope.");
            graph.Validate();WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);
            File.WriteAllText(receipt,Newtonsoft.Json.JsonConvert.SerializeObject(new{rows,endpoints,trials,scope="Two new low entrance identities; physical portal/spawn/trigger geometry retained; old sixteen-room candidates untouched"},Newtonsoft.Json.Formatting.Indented));
            var window=EditorWindow.GetWindow<WindwardRoomGraphWindow>();window.SelectGraph(graph);window.SelectRoom(WindwardForestCrownBuilder.W);
        }
    }
}
