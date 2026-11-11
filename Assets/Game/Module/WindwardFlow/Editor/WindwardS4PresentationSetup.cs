using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.Camera;
using Game.Player;
using Game.SceneFlow;
using Newtonsoft.Json.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow.Editor
{
    public static class WindwardS4PresentationSetup
    {
        private static void Set(UnityEngine.Object o,string f,object v)=>WindwardS4Setup.Set(o,f,v);
        private static Vector2 V(JToken j)=>new((float)j["x"],(float)j["y"]);
        private static Vector3 V3(JToken j)=>new((float)j["x"],(float)j["y"],(float)j["z"]);
        private static Color C(JToken j)=>new((float)j["r"],(float)j["g"],(float)j["b"],(float)j["a"]);
        public static string Wire()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit scene required.");
            var plan=JObject.Parse(File.ReadAllText("Migration/Mountain/s4-presentation-plan.json"));
            string previous=EditorSceneManager.GetActiveScene().path;var reports=new JArray();
            try
            {
                foreach(var level in plan["levels"])
                {
                    string id=(string)level["id"];var scene=EditorSceneManager.OpenScene(WindwardFormalAssembly.ROOT+"/"+id+".unity");
                    if(scene.GetRootGameObjects().Any(g=>g.name=="WindwardOriginalPresentation"))throw new InvalidOperationException(id+" presentation exists; inspect instead of replay.");
                    var scope=scene.GetRootGameObjects().Select(g=>g.GetComponent<GameSceneScope>()).Single(c=>c!=null);
                    var owner=scope.gameObject.AddComponent<WindwardRoomPresentation>();
                    var root=new GameObject("WindwardOriginalPresentation");var rooms=new List<UnityEngine.Object>();
                    var cameras=new Dictionary<string,EmberCameraRegistration>();
                    var checks=plan["cameraChecks"].Where(r=>(string)r["levelId"]==id).OrderByDescending(r=>(bool)r["active"]).ToArray();
                    foreach(var r in checks)
                    {
                        string key=(string)r["key"];
                        if(!cameras.TryGetValue(key,out var registration))
                        {
                            var cam=new GameObject(key).AddComponent<CinemachineCamera>();cam.transform.SetParent(root.transform);cam.transform.position=V3(r["position"]);
                            var lens=cam.Lens;lens.OrthographicSize=(float)r["lens"]["OrthographicSize"];lens.ModeOverride=LensSettings.OverrideModes.Orthographic;lens.NearClipPlane=.3f;lens.FarClipPlane=1000;cam.Lens=lens;
                            registration=cam.gameObject.AddComponent<EmberCameraRegistration>();Set(registration,"_cameraKey",key);Set(registration,"_activateOnAwake",false);cameras.Add(key,registration);
                            var listener=cam.gameObject.AddComponent<CinemachineImpulseListener>();listener.ChannelMask=1;listener.Gain=1;
                            if((bool)r["follow"])
                            {
                                var b=r["body"];var composer=cam.gameObject.AddComponent<CinemachinePositionComposer>();
                                composer.CameraDistance=(float)b["m_CameraDistance"];composer.TargetOffset=V3(b["m_TrackedObjectOffset"]);composer.Damping=new Vector3((float)b["m_XDamping"],(float)b["m_YDamping"],(float)b["m_ZDamping"]);composer.DeadZoneDepth=(float)b["m_DeadZoneDepth"];composer.CenterOnActivate=(int)b["m_CenterOnActivate"]!=0;
                                composer.Composition=new ScreenComposerSettings{ScreenPosition=new Vector2((float)b["m_ScreenX"]-.5f,(float)b["m_ScreenY"]-.5f),DeadZone=new(){Enabled=true,Size=new Vector2((float)b["m_DeadZoneWidth"],(float)b["m_DeadZoneHeight"])},HardLimits=new(){Enabled=(int)b["m_UnlimitedSoftZone"]==0,Size=new Vector2((float)b["m_SoftZoneWidth"],(float)b["m_SoftZoneHeight"]),Offset=new Vector2((float)b["m_BiasX"],(float)b["m_BiasY"])*2}};
                                var polygon=new GameObject(key+"-boundary").AddComponent<PolygonCollider2D>();polygon.transform.SetParent(root.transform);polygon.isTrigger=true;
                                var paths=r["confiner"];polygon.pathCount=paths.Count();for(int n=0;n<paths.Count();n++)polygon.SetPath(n,paths[n].Select(V).ToArray());
                                var confiner=cam.gameObject.AddComponent<CinemachineConfiner2D>();confiner.BoundingShape2D=polygon;confiner.Damping=0;confiner.SlowingDistance=0;
                                confiner.OversizeWindow=new CinemachineConfiner2D.OversizeWindowSettings{Enabled=true,MaxWindowSize=12,Padding=0};confiner.InvalidateBoundingShapeCache();
                            }
                        }
                        var trigger=new GameObject((string)r["id"]).AddComponent<WindwardRoomCameraTrigger>();trigger.transform.SetParent(root.transform);
                        foreach(var b in r["boxes"]){var box=trigger.gameObject.AddComponent<BoxCollider2D>();box.offset=V(b["worldCenter"]);box.size=V(b["worldAabb"]["max"])-V(b["worldAabb"]["min"]);box.isTrigger=true;box.enabled=(bool)b["enabled"]&&(bool)b["activeInHierarchy"];}
                        Set(trigger,"_sourceId",(string)r["id"]);Set(trigger,"_owner",owner);Set(trigger,"_registration",registration);Set(trigger,"_follow",(bool)r["follow"]);trigger.gameObject.SetActive((bool)r["active"]);if((bool)r["active"])rooms.Add(trigger);
                    }
                    Set(owner,"_rooms",rooms.ToArray());
                    var bg=level["background"];var renderer=new GameObject("OriginalBackground").AddComponent<SpriteRenderer>();renderer.transform.SetParent(root.transform);renderer.transform.localPosition=V3(bg["position"]);renderer.transform.localScale=V3(bg["scale"]);
                    renderer.sprite=AssetDatabase.LoadAllAssetsAtPath(WindwardAuthoringAssets.ResolveResourcePath((string)bg["path"])).OfType<Sprite>().Single(s=>{AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string guid,out long fid);return fid.ToString()==(string)bg["fileId"];});
                    renderer.color=C(bg["color"]);renderer.sortingOrder=(int)bg["order"];renderer.drawMode=(SpriteDrawMode)(int)bg["drawMode"];renderer.size=V(bg["size"]);renderer.enabled=false;
                    var music=new GameObject("OriginalBgm").AddComponent<AudioSource>();music.transform.SetParent(root.transform);music.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(WindwardAuthoringAssets.ResolveResourcePath((string)level["bgm"]["path"]));music.loop=(bool)level["bgm"]["loop"];music.playOnAwake=false;music.spatialBlend=0;music.volume=0;
                    Set(owner,"_background",renderer);Set(owner,"_music",music);Set(owner,"_musicVolume",(float)level["bgm"]["volume"]);
                    using(var serialized=new SerializedObject(owner)){serialized.FindProperty("_clearColor").colorValue=C(level["clearColor"]);serialized.ApplyModifiedPropertiesWithoutUndo();}
                    using(var serialized=new SerializedObject(scope))
                    {
                        var list=serialized.FindProperty("_participants");var entries=new List<UnityEngine.Object>();
                        for(int n=0;n<list.arraySize;n++){var participant=list.GetArrayElementAtIndex(n).objectReferenceValue;if(participant is PlayerSceneParticipant)entries.Add(owner);entries.Add(participant);}
                        Set(scope,"_participants",entries.ToArray());
                    }
                    int repaired=0;
                    if(id=="summit")
                    {
                        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(WindwardAuthoringAssets.ResolveResourcePath((string)plan["embeddedSprite"]["path"]));if(sprite==null)throw new InvalidOperationException("Original embedded Sprite import failed.");
                        foreach(var cell in plan["embeddedSprite"]["cells"])
                        {
                            var map=scene.GetRootGameObjects().Single(g=>g.name==(string)cell["map"]).GetComponentInChildren<Tilemap>(true);var xyz=cell["cell"];var tile=map.GetTile<Tile>(new Vector3Int((int)xyz[0],(int)xyz[1],(int)xyz[2]));
                            if(tile.sprite!=null&&tile.sprite!=sprite)throw new InvalidOperationException("Unexpected existing embedded Sprite.");tile.sprite=sprite;EditorUtility.SetDirty(tile);AssetDatabase.SaveAssetIfDirty(tile);repaired++;
                        }
                    }
                    EditorSceneManager.SaveScene(scene);reports.Add(new JObject{{"level",id},{"checks",checks.Length},{"activeChecks",rooms.Count},{"cameras",cameras.Count},{"embeddedCells",repaired},{"bgm",music.clip.name},{"background",renderer.sprite.name}});
                }
                File.WriteAllText("docs/implementation/evidence/s4-presentation-wiring-20261023.json",reports.ToString());
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return reports.ToString();
        }
    }
}
