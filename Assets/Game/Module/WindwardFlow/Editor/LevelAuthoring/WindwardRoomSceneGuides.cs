using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    [InitializeOnLoad]
    public static class WindwardRoomSceneGuides
    {
        private const string EnabledKey="Windward.RoomGuides.Enabled",RoomKey="Windward.RoomGuides.Room",PointKey="Windward.RoomGuides.Point",PlaceKey="Windward.RoomGuides.Place";
        private static WindwardRoomDefinition[] _rooms=Array.Empty<WindwardRoomDefinition>();
        private static bool _dirty=true;
        public static bool Enabled{get=>SessionState.GetBool(EnabledKey,true);set{SessionState.SetBool(EnabledKey,value);SceneView.RepaintAll();}}
        static WindwardRoomSceneGuides(){SceneView.duringSceneGui+=Draw;EditorApplication.projectChanged+=Invalidate;Undo.undoRedoPerformed+=SceneView.RepaintAll;}
        public static void Invalidate()=>_dirty=true;
        public static void Focus(WindwardRoomDefinition room,string key,bool place)
        {
            if(key=="default"&&!room.HasDefaultSpawn&&!place)SetPoint(room,key,room.ConnectionBoundary.center);
            Enabled=true;Selection.activeObject=room;SessionState.SetString(RoomKey,AssetDatabase.GetAssetPath(room));SessionState.SetString(PointKey,key);SessionState.SetBool(PlaceKey,place);
            var view=SceneView.lastActiveSceneView??EditorWindow.GetWindow<SceneView>();view.in2DMode=true;
            var point=key=="default"?(room.HasDefaultSpawn?room.DefaultSpawn:room.ConnectionBoundary.center):room.Port(key).spawn;
            view.Frame(new Bounds(point,new Vector3(18,12,1)),false);view.Focus();view.Repaint();
        }
        public static void SetPoint(WindwardRoomDefinition room,string key,Vector2 point)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||!float.IsFinite(point.x)||!float.IsFinite(point.y))throw new InvalidOperationException("仅可在编辑模式设置有限出生坐标。");
            Undo.RecordObject(room,"设置小关出生点");var so=new SerializedObject(room);
            if(key=="default"){so.FindProperty("_hasDefaultSpawn").boolValue=true;so.FindProperty("_defaultSpawn").vector2Value=point;}
            else
            {
                bool opening=room.Openings.Any(o=>o.id==key);var list=so.FindProperty(opening?"_openings":"_ports");int index=opening?Array.FindIndex(room.Openings,o=>o.id==key):Array.FindIndex(room.Ports,p=>p.Key==key&&p.enabled);
                if(index<0)throw new InvalidOperationException("请选择已配置的入口或连续通道口。");
                list.GetArrayElementAtIndex(index).FindPropertyRelative("spawn").vector2Value=point;
            }
            so.ApplyModifiedProperties();EditorUtility.SetDirty(room);SceneView.RepaintAll();
        }
        private static void Draw(SceneView view)
        {
            if(!Enabled||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(_dirty){_rooms=AssetDatabase.FindAssets("t:WindwardRoomDefinition",new[]{"Assets/Game/Levels/Windward","Assets/Game/Development/Windward"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>).Where(r=>r!=null).ToArray();_dirty=false;}
            var scene=SceneManager.GetActiveScene();string guid=AssetDatabase.AssetPathToGUID(scene.path);
            var matches=_rooms.Where(r=>r!=null&&r.HasContentScene&&r.ContentSceneGuid==guid).Take(2).ToArray();
            if(matches.Length>1){Handles.Label(Vector3.zero,"同一内容场景有多个小关描述，请先消除身份冲突。");return;}
            var room=matches.FirstOrDefault();
            if(room==null&&Selection.activeObject is WindwardRoomDefinition selected&&!selected.HasContentScene)room=selected;
            if(room==null)return;
            try{DrawRoom(view,room,room.HasContentScene?scene:default);}
            catch(Exception error){Handles.Label(room.ConnectionBoundary.center,"接口提示："+error.Message);}
        }
        private static void Rectangle(Rect rect,Color color)
        {
            var points=new[]{new Vector3(rect.xMin,rect.yMin),new Vector3(rect.xMax,rect.yMin),new Vector3(rect.xMax,rect.yMax),new Vector3(rect.xMin,rect.yMax)};
            Handles.DrawSolidRectangleWithOutline(points,new Color(color.r,color.g,color.b,.08f),color);
        }
        private static void DrawRoom(SceneView view,WindwardRoomDefinition room,Scene scene)
        {
            var old=Handles.color;try
            {
                Rectangle(room.ConnectionBoundary,new Color(.4f,.7f,.8f));
                if(room.PuzzleGeometryVersion>=3)Rectangle(WindwardRoomPuzzleStandard.InnerBoundary(room.ConnectionBoundary),new Color(.9f,.85f,.5f));
                Handles.Label(new Vector3(room.ConnectionBoundary.xMin,room.ConnectionBoundary.yMax+.5f),room.AuthoringTitle+(room.HasContentScene?" · 接口预留提示":" · 接口方案预览，场景尚未生成"));
                foreach (var endpoint in room.ActiveEndpoints)
                {
                    var rect = WindwardRoomPlacement.ReservedSpace(room, endpoint);
                    var points = new[] { new Vector3(rect.xMin,rect.yMin), new Vector3(rect.xMax,rect.yMin), new Vector3(rect.xMax,rect.yMax), new Vector3(rect.xMin,rect.yMax) };
                    Handles.DrawSolidRectangleWithOutline(points, new Color(1,1,1,.28f), Color.white);
                    var conflicts = scene.IsValid() ? WindwardRoomPlacement.ReservationObstacles(new[] { scene }, room, endpoint) : Array.Empty<Collider2D>();
                    string label = endpoint.entrance && endpoint.exit ? "双向通道留空" : endpoint.entrance ? "入口留空" : "出口留空";
                    Handles.Label(rect.center, label + " · " + endpoint.CoveredSlotCount + "槽 · " + endpoint.Key + (conflicts.Length > 0 ? " · 阻挡" + conflicts.Length + "处" : ""));
                    foreach (var obstacle in conflicts)
                    { Handles.color = new Color(1,.35f,.2f); Handles.DrawWireCube(obstacle.bounds.center, obstacle.bounds.size); Handles.Label(obstacle.bounds.center, "预留区冲突：" + obstacle.name); }
                }
                if(room.HasDefaultSpawn)DrawPoint(room,"default",room.DefaultSpawn,"小关默认出生",scene);
                foreach(var entry in room.ActiveEndpoints.Where(p=>p.entrance))DrawPoint(room,entry.Key,entry.spawn,"入口到达 · "+entry.Key,scene);
                if(scene.IsValid())foreach(var checkpoint in WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>(scene))
                {Handles.color=new Color(1,.8f,.25f);Handles.DrawWireDisc(checkpoint.RecoveryPosition,Vector3.forward,.25f);Handles.Label(checkpoint.RecoveryPosition+Vector2.up*.4f,"检查点恢复（独立）");}
                if(SessionState.GetBool(PlaceKey,false)&&SessionState.GetString(RoomKey,"")==AssetDatabase.GetAssetPath(room))
                {
                    var ev=Event.current;if(ev.type==EventType.KeyDown&&ev.keyCode==KeyCode.Escape){SessionState.SetBool(PlaceKey,false);ev.Use();return;}
                    var ray=HandleUtility.GUIPointToWorldRay(ev.mousePosition);var plane=new Plane(Vector3.forward,Vector3.zero);
                    if(plane.Raycast(ray,out float distance))
                    {
                        var point=ray.GetPoint(distance);Handles.color=Color.cyan;Handles.DrawWireCube(point,room.AuthoringFootprint);Handles.Label(point,"单击放置出生点 · Esc取消");
                        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
                        if(ev.type==EventType.MouseDown&&ev.button==0&&!ev.alt){SetPoint(room,SessionState.GetString(PointKey,"default"),point);SessionState.SetBool(PlaceKey,false);ev.Use();}
                        view.Repaint();
                    }
                }
            }finally{Handles.color=old;}
        }
        private static void DrawPoint(WindwardRoomDefinition room,string key,Vector2 point,string label,Scene scene)
        {
            if(!float.IsFinite(point.x)||!float.IsFinite(point.y))return;
            var check=scene.IsValid()?WindwardRoomPlacement.CheckPoint(new[]{scene},point,room.AuthoringFootprint,Vector2.zero):null;
            Handles.color=check?.Safe==true?new Color(.4f,1,.5f):new Color(1,.65f,.3f);
            Handles.DrawWireCube(point,room.AuthoringFootprint);Handles.Label(point+(key=="default"?Vector2.up:-Vector2.up)*(room.AuthoringFootprint.y/2+.3f),label+" · "+(check?.Message??"待生成/待验证"));
            if(Handles.Button(point,Quaternion.identity,.18f,.25f,Handles.DotHandleCap))Focus(room,key,false);
            if(SessionState.GetString(RoomKey,"")==AssetDatabase.GetAssetPath(room)&&SessionState.GetString(PointKey,"")==key&&!SessionState.GetBool(PlaceKey,false))
            {
                EditorGUI.BeginChangeCheck();Vector3 changed=Handles.PositionHandle(point,Quaternion.identity);
                if(EditorGUI.EndChangeCheck())SetPoint(room,key,changed);
            }
        }
    }
}
