using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEditor.SceneManagement;
using Ember.LevelAuthoring;
using Ember.LevelAuthoring.Editor;
using Newtonsoft.Json.Linq;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Named atlas subassets are the shared source of rules, variants and manual objects.</summary>
    public static class WindwardCanonicalArt
    {
        public const string Root="Assets/GameResource/Windward/Terrain/Canonical";
        public const string Revision="canonical-art-20261104-r1";
        public static readonly string[] Layers={"Backdrop","Background","Terrain","TerrainDecor","WorldObjects","Actors","ForegroundOcclusion","WorldHints"};
        public static bool Available=>File.Exists(Root+"/catalog.json");
        static JObject cachedCatalog;
        public static JObject Catalog()=>cachedCatalog??(cachedCatalog=WindwardAuthoringAssets.ResolveCatalogPaths(JObject.Parse(File.ReadAllText(Root+"/catalog.json"))));
        public static JObject Library(string id)=>(JObject)Catalog()["libraries"].Single(x=>(string)x["id"]==id);
        static readonly Dictionary<string,Sprite> Cache=new Dictionary<string,Sprite>();
        public static Sprite Sprite(JToken entry)
        {
            string key=(string)entry["targetSprite"], path=(string)entry["unitySprite"];
            if(key==null)return AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
            if(!Cache.TryGetValue(key,out var sprite)||sprite==null){foreach(var loaded in AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)).OfType<Sprite>())Cache[loaded.name]=loaded;if(!Cache.TryGetValue(key,out sprite))throw new InvalidOperationException("缺少图集切片："+key);}
            return sprite;
        }
        public static Sprite FindManual(string id)
        {
            var entry=Catalog()["manualGroups"].SelectMany(g=>g["entries"]).FirstOrDefault(x=>(string)x["id"]==id);
            return entry==null?null:AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)entry["unitySprite"])).OfType<Sprite>().FirstOrDefault(s=>s.name==(string)entry["targetSprite"]);
        }
        public static void Folder(string path){if(AssetDatabase.IsValidFolder(path))return;Folder(Path.GetDirectoryName(path).Replace('\\','/'));AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\','/'),Path.GetFileName(path));}
        public static void ApplyRole(Renderer renderer,string role,int order=0){if(!Layers.Contains(role))throw new ArgumentException("未知视觉层");string name="WW_"+role;if(!SortingLayer.layers.Any(l=>l.name==name))throw new InvalidOperationException("请先登记图集与图层");renderer.sortingLayerName=name;renderer.sortingOrder=order;}
        public static int Compare(Renderer a,Renderer b){int rank=SortingLayer.GetLayerValueFromID(a.sortingLayerID).CompareTo(SortingLayer.GetLayerValueFromID(b.sortingLayerID));return rank!=0?rank:a.sortingOrder.CompareTo(b.sortingOrder);}
        static bool AtlasMatches(string path,JObject c,string id)
        {
            var importer=AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)) as TextureImporter;if(importer==null||importer.spriteImportMode!=SpriteImportMode.Multiple||importer.spritePixelsPerUnit!=10||importer.filterMode!=FilterMode.Point||importer.mipmapEnabled||importer.textureCompression!=TextureImporterCompression.Uncompressed||importer.npotScale!=TextureImporterNPOTScale.None)return false;
            var actual=AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)).OfType<Sprite>().ToDictionary(x=>x.name);var expected=c["sprites"].Where(x=>(string)x["atlas"]==id).ToArray();if(actual.Count!=expected.Length)return false;
            return expected.All(e=>{if(!actual.TryGetValue((string)e["name"],out var sprite))return false;var r=e["rectBottomLeft"].Values<float>().ToArray();var p=e["pivotNormalized"].Values<float>().ToArray();return sprite.rect==new Rect(r[0],r[1],r[2],r[3])&&sprite.pixelsPerUnit==10&&sprite.pivot==new Vector2(r[2]*p[0],r[3]*p[1]);});
        }
        public static int SeedFor(Tilemap target,Vector3Int cell,string id)
        {
            string prefix=id+".auto.";if(target.GetTile(cell) is EmberTerrainTile existing&&existing.Id.StartsWith(prefix)&&int.TryParse(existing.Id.Substring(prefix.Length).Split('-')[0],out int seed)&&seed>=0&&seed<64)return seed;
            return WindwardForest29.Seed(GlobalObjectId.GetGlobalObjectIdSlow(target).ToString(),cell.x,-cell.y);
        }
        static UnityEngine.GUID StableID(string name){using(var md5=System.Security.Cryptography.MD5.Create())return new UnityEngine.GUID(string.Concat(md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes("windward.canonical|"+name)).Select(x=>x.ToString("x2"))));}
        public static object Import()
        {
            WindwardLayeredDecorations.Require();cachedCatalog=null;var c=Catalog();Cache.Clear();
            var factories=new SpriteDataProviderFactories();factories.Init();
            foreach(var atlas in c["atlases"])
            {
                string path=(string)c["atlasRoot"]+"/"+(string)atlas["id"]+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                if(AtlasMatches(path,c,(string)atlas["id"]))continue;
                var importer=(TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=10;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.wrapMode=TextureWrapMode.Clamp;importer.npotScale=TextureImporterNPOTScale.None;importer.alphaIsTransparency=false;importer.isReadable=true;
                var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;settings.spriteGenerateFallbackPhysicsShape=false;importer.SetTextureSettings(settings);
                var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects().ToDictionary(r=>r.name);
                var rects=c["sprites"].Where(s=>(string)s["atlas"]==(string)atlas["id"]).Select(s=>{string name=(string)s["name"];var r=s["rectBottomLeft"].Values<float>().ToArray();var p=s["pivotNormalized"].Values<float>().ToArray();return new SpriteRect{name=name,rect=new Rect(r[0],r[1],r[2],r[3]),pivot=new Vector2(p[0],p[1]),alignment=SpriteAlignment.Custom,spriteID=old.ContainsKey(name)?old[name].spriteID:StableID(name)};}).ToArray();
                provider.SetSpriteRects(rects);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();importer.SaveAndReimport();
            }
            string missing=(string)c["atlasRoot"]+"/missing.png";AssetDatabase.ImportAsset(missing);var mi=(TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(missing));mi.textureType=TextureImporterType.Sprite;mi.spriteImportMode=SpriteImportMode.Single;mi.spritePixelsPerUnit=10;mi.filterMode=FilterMode.Point;mi.textureCompression=TextureImporterCompression.Uncompressed;mi.mipmapEnabled=false;mi.SaveAndReimport();
            RegisterLayers();foreach(JObject library in c["libraries"])RegisterLibrary(library);
            foreach(var group in c["manualGroups"])RegisterManualGroup((string)group["id"]);
            AssetDatabase.SaveAssets();return Verify();
        }
        public static object RegisterManualGroup(string id)
        {
            WindwardLayeredDecorations.Require();var entries=Catalog()["manualGroups"].Single(g=>(string)g["id"]==id)["entries"];
            foreach(var entry in entries){Folder(Path.GetDirectoryName((string)entry["unityTile"]).Replace('\\','/'));Folder(Path.GetDirectoryName((string)entry["unityMaterial"]).Replace('\\','/'));}
            AssetDatabase.StartAssetEditing();try{
            foreach(var entry in entries)
            {
                string tp=(string)entry["unityTile"],mp=(string)entry["unityMaterial"];Folder(Path.GetDirectoryName(tp).Replace('\\','/'));Folder(Path.GetDirectoryName(mp).Replace('\\','/'));var sprite=Sprite(entry);
                var tile=AssetDatabase.LoadAssetAtPath<Tile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(tp));if(tile==null){tile=ScriptableObject.CreateInstance<Tile>();AssetDatabase.CreateAsset(tile,tp);}tile.sprite=sprite;tile.colliderType=Tile.ColliderType.None;tile.color=Color.white;tile.transform=Matrix4x4.identity;EditorUtility.SetDirty(tile);AssetDatabase.SaveAssetIfDirty(tile);
                string identity=(mp.Contains("ForestDecorations_20261104/")||mp.StartsWith(WindwardForestDecorations.Root+"/",StringComparison.Ordinal))?"windward.forest-decoration."+(string)entry["id"]:(mp.Contains("TopFragments_20261104/")||mp.StartsWith(WindwardLayeredDecorations.TopRoot+"/",StringComparison.Ordinal))?"windward.top-fragment."+(string)entry["id"]:"windward.canonical."+(string)entry["sourceFamily"]+"."+(string)entry["id"];
                EmberLevelAssetService.SaveMaterial(mp,identity,m=>m.Configure(identity,(string)entry["label"],EmberLevelMaterialKind.Decoration,null,sprite,null,rotation:false,scale:false,mirror:false,hasPhysics:false,description:"原生像素；视觉层 "+(string)entry["visualRole"]+"；手动放置。主体其他图形的碰撞需由独立碰撞层明确配置。"));
            }

            }finally{AssetDatabase.StopAssetEditing();}
            return new{group=id,entries=entries.Count()};
        }
        public static object RegisterLibrary(JObject c)
        {
            WindwardLayeredDecorations.Require();string root=(string)c["unityRoot"],id=(string)c["id"];Folder(root+"/Tiles");var sprites=c["entries"].ToDictionary(e=>(string)e["id"],Sprite);var missing=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)c["missingUnitySprite"]));
            void Save(string path,string identity,Sprite fallback,EmberTerrainTile.Rule[] rules){var existing=AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));if(existing!=null&&existing.Id==identity&&existing.ConnectionGroup==(string)c["connectionGroup"]&&existing.CellSize==Vector2.one&&existing.Anchor==new Vector3(.5f,.5f,0)&&existing.Physics==EmberTerrainPhysics.Decoration&&existing.Fallback==fallback&&existing.Rules.Length==rules.Length&&existing.Rules.Zip(rules,(a,b)=>a.required==b.required&&a.forbidden==b.forbidden&&a.priority==b.priority&&a.sprite==b.sprite&&a.quarterTurns==0&&!a.mirrorX).All(v=>v))return;var tile=EmberLevelAssetService.Upsert<EmberTerrainTile>(path,t=>t.Configure(identity,(string)c["connectionGroup"],Vector2.one,new Vector3(.5f,.5f,0),EmberTerrainPhysics.Decoration,fallback,Color.white,rules));if(EmberTerrainEditing.ValidateRules(tile).Length>0)throw new InvalidOperationException("无效规则："+path);}
            AssetDatabase.StartAssetEditing();try{for(int seed=0;seed<64;seed++)Save(root+"/Tiles/Auto-"+seed.ToString("D2")+".asset",id+".auto."+seed,missing,c["shapes"].Select(s=>new EmberTerrainTile.Rule{required=(int)s["mask"],forbidden=WindwardForest29.Relevant((int)s["mask"])^(int)s["mask"],priority=1,sprite=sprites[WindwardTerrainSuites.Variant(s,seed,id)]}).Concat(new[]{new EmberTerrainTile.Rule{sprite=missing,priority=0}}).ToArray());
            foreach(var e in c["entries"])Save(root+"/Tiles/Manual-"+(string)e["id"]+".asset",id+".manual."+(string)e["id"],sprites[(string)e["id"]],new[]{new EmberTerrainTile.Rule{sprite=sprites[(string)e["id"]],priority=1}});
            }finally{AssetDatabase.StopAssetEditing();}return new{id,automatic=64,manual=c["entries"].Count()};
        }
        static void RegisterLayers()
        {
            var asset=AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("ProjectSettings/TagManager.asset"))[0];var so=new SerializedObject(asset);var array=so.FindProperty("m_SortingLayers");
            foreach(string role in Layers){string name="WW_"+role;int n=Enumerable.Range(0,array.arraySize).FirstOrDefault(i=>array.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue==name);if(n==0){n=array.arraySize;array.InsertArrayElementAtIndex(n);}var item=array.GetArrayElementAtIndex(n);item.FindPropertyRelative("name").stringValue=name;item.FindPropertyRelative("uniqueID").longValue=WindwardForest29.Hash(name);item.FindPropertyRelative("locked").boolValue=false;}
            so.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.SaveAssets();
            const string player="Assets/GameResource/Player/Windward/WindwardPlayer.prefab";var go=PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(player));try{foreach(var r in go.GetComponentsInChildren<SpriteRenderer>(true))ApplyRole(r,"Actors",100);PrefabUtility.SaveAsPrefabAsset(go,player);}finally{PrefabUtility.UnloadPrefabContents(go);}
        }
        public static TileBase Resolve(JObject item)
        {
            if((string)item["decorationSuite"]!="windward-canonical-art"||((string)item["visualRole"]=="Terrain"?(string)item["collisionIntent"]!="solid-review-required":(string)item["collisionIntent"]!="none")||item["terrainGroup"]!=null)throw new ArgumentException("新版手动/覆盖素材身份或碰撞声明无效");
            string id=(string)item["decorationRuleGroup"],role=(string)item["visualRole"],variant=(string)item["decorationVariant"];if(role=="Terrain"?(string)item["layer"]!=(string)item["decorationBodyLayer"]:(string)item["layer"]!="canonical:"+id+":"+role)throw new ArgumentException("新版素材目标层无效");
            var c=Catalog();var library=c["libraries"].FirstOrDefault(l=>(string)l["id"]==id);string path;
            if(library!=null){if((string)library["category"]=="Terrain"||(string)library["category"]!=role)throw new ArgumentException("主体须通过主体与碰撞流程；背景/覆盖不能跨视觉层");if((string)item["decorationFill"]=="auto"){int seed=(int?)item["decorationSeed"]??-1;if(seed<0||seed>63||item["decorationUnsupportedMask"]!=null)throw new ArgumentException("种子或未覆盖连接形状无效");path=(string)library["unityRoot"]+"/Tiles/Auto-"+seed.ToString("D2")+".asset";}else{if(!library["entries"].Any(e=>(string)e["id"]==variant))throw new ArgumentException("未知手动图形");path=(string)library["unityRoot"]+"/Tiles/Manual-"+variant+".asset";}}
            else{var entry=c["manualGroups"].FirstOrDefault(g=>(string)g["id"]==id)?["entries"].FirstOrDefault(e=>(string)e["id"]==variant);if(entry==null||!entry["allowedVisualRoles"].Values<string>().Contains(role))throw new ArgumentException("未知手动物件或遮挡用途");if(role=="Terrain")return WindwardTerrainPolicy.BodyOther(entry);path=(string)entry["unityTile"];}
            return AssetDatabase.LoadAssetAtPath<TileBase>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path))??throw new InvalidOperationException("新版素材尚未登记："+path);
        }
        public static Matrix4x4 NativeOffset(JToken entry)
        {
            var sprite=Sprite(entry);float w=sprite.rect.width/10,h=sprite.rect.height/10;return Matrix4x4.Translate(new Vector3(sprite.pivot.x/10-.5f,.5f-h+sprite.pivot.y/10,0));
        }
        public static object Verify()
        {
            var c=Catalog();var errors=new List<string>();var records=new JArray();
            foreach(var entry in c["entries"]){var sprite=Sprite(new JObject{["targetSprite"]=(string)entry["targetSprite"],["unitySprite"]=(string)c["atlasRoot"]+"/"+(string)entry["atlas"]+".png"});var rect=entry["rectBottomLeft"].Values<float>().ToArray();var pivot=entry["pivotNormalized"].Values<float>().ToArray();if(sprite.rect!=new Rect(rect[0],rect[1],rect[2],rect[3])||sprite.pixelsPerUnit!=10||sprite.pivot!=new Vector2(rect[2]*pivot[0],rect[3]*pivot[1]))errors.Add((string)entry["key"]);AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite,out string guid,out long fid);records.Add(new JObject{["key"]=(string)entry["key"],["sprite"]=(string)entry["targetSprite"],["guid"]=guid,["fileID"]=fid});}
            foreach(var path in c["libraries"].SelectMany(l=>AssetDatabase.FindAssets("t:EmberTerrainTile",new[]{(string)l["unityRoot"]+"/Tiles"})).Select(AssetDatabase.GUIDToAssetPath)){var tile=AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));if(EmberTerrainEditing.ValidateRules(tile).Length>0||tile.Rules.Any(r=>r.sprite==null||!AssetDatabase.GetAssetPath(r.sprite).StartsWith((string)c["atlasRoot"]+"/")))errors.Add(path);}
            foreach(var entry in c["manualGroups"].SelectMany(g=>g["entries"])){
                var sprite=Sprite(entry);var tile=AssetDatabase.LoadAssetAtPath<Tile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)entry["unityTile"]));var material=AssetDatabase.LoadAssetAtPath<EmberLevelMaterial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)entry["unityMaterial"]));if(tile==null||tile.sprite!=sprite||tile.colliderType!=Tile.ColliderType.None||material==null||material.Sprite!=sprite||material.HasPhysics||material.AllowScale||material.AllowRotation||material.AllowMirror)errors.Add("manual:"+(string)entry["id"]);
            }
            var texturePixels=new Dictionary<Texture2D,Color32[]>();foreach(var entry in c["sprites"]){var sprite=Sprite(new JObject{["targetSprite"]=(string)entry["name"],["unitySprite"]=(string)c["atlasRoot"]+"/"+(string)entry["atlas"]+".png"});var texture=sprite.texture;if(!texturePixels.TryGetValue(texture,out var pixels)){pixels=texture.GetPixels32();texturePixels[texture]=pixels;}var rect=sprite.rect;var bytes=new byte[(int)(rect.width*rect.height)*4];int at=0;for(int y=(int)rect.yMax-1;y>=(int)rect.y;y--)for(int x=(int)rect.x;x<(int)rect.xMax;x++){var pixel=pixels[y*texture.width+x];bytes[at++]=pixel.r;bytes[at++]=pixel.g;bytes[at++]=pixel.b;bytes[at++]=pixel.a;}using(var sha=System.Security.Cryptography.SHA256.Create()){string hash=string.Concat(sha.ComputeHash(bytes).Select(b=>b.ToString("x2")));if(hash!=(string)entry["pixelHash"])errors.Add("pixels:"+(string)entry["name"]);}}
            var sorted=SortingLayer.layers.Where(l=>l.name.StartsWith("WW_")).ToArray();if(!sorted.Select(l=>l.name).SequenceEqual(Layers.Select(l=>"WW_"+l))||SortingLayer.NameToID("Default")!=0)errors.Add("sorting-layers");var player=AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/WindwardPlayer.prefab"));if(player.GetComponentsInChildren<SpriteRenderer>(true).Any(r=>r.sortingLayerName!="WW_Actors"||r.sortingOrder!=100))errors.Add("player-layer");
            string evidence="docs/implementation/evidence/atlas-layer-integration-20261104";File.WriteAllText(evidence+"/unity-sprite-references.json",records.ToString());
            if(errors.Count>0)throw new InvalidOperationException(string.Join(";",errors));return new{revision=Revision,sprites=c["sprites"].Count(),logicalReferences=records.Count,verifiedNativePixelImages=texturePixels.Sum(p=>c["sprites"].Count(s=>(string)s["atlas"]==p.Key.name)),libraries=c["libraries"].Count(),automaticTiles=960,manualRuleTiles=c["libraries"].Sum(l=>l["entries"].Count()),manualObjects=c["manualGroups"].Sum(g=>g["entries"].Count()),errors=errors.Count,layers=SortingLayer.layers.Select(l=>new{l.name,l.id,l.value}).ToArray()};
        }
    }

    public sealed class WindwardCanonicalArtWindow:EditorWindow
    {
        JObject catalog;int group;string selected;bool automatic=true,paint,occlude;Vector2 scroll;Tilemap target,collision;TileBase physical;
        [MenuItem("Windward/关卡/新版图集与图层图库")]
        public static void Open()=>GetWindow<WindwardCanonicalArtWindow>("新版图集图库");
        void OnEnable(){catalog=WindwardCanonicalArt.Catalog();SceneView.duringSceneGui+=SceneGUI;}
        void OnDisable()=>SceneView.duringSceneGui-=SceneGUI;
        void Button(JToken e,float size=48){var sprite=WindwardCanonicalArt.Sprite(e);var rect=GUILayoutUtility.GetRect(size,size,GUILayout.Width(size),GUILayout.Height(size));var color=GUI.backgroundColor;if(selected==(string)e["id"])GUI.backgroundColor=Color.yellow;if(GUI.Button(rect,new GUIContent("",(string)e["label"]))){selected=(string)e["id"];automatic=false;}GUI.backgroundColor=color;var q=sprite.rect;float scale=(size-6)/Mathf.Max(q.width,q.height);GUI.DrawTextureWithTexCoords(new Rect(rect.center.x-q.width*scale/2,rect.center.y-q.height*scale/2,q.width*scale,q.height*scale),sprite.texture,new Rect(q.x/sprite.texture.width,q.y/sprite.texture.height,q.width/sprite.texture.width,q.height/sprite.texture.height));}
        void OnGUI()
        {
            var groups=catalog["libraries"].Concat(catalog["manualGroups"]).ToArray();int next=EditorGUILayout.Popup("图库",group,groups.Select(g=>(string)(g["label"])).ToArray());if(group!=next){group=next;selected=null;paint=false;}var g=groups[group];bool rule=g["shapes"]!=null;EditorGUILayout.HelpBox("图集原生像素／PPU10。手动与自动共用图形和变体；额外特殊片只手动。默认不绘制，不创建图层或修改关卡。",MessageType.Info);
            target=(Tilemap)EditorGUILayout.ObjectField("目标独立Tilemap",target,typeof(Tilemap),true);if(rule&&(string)g["category"]=="Terrain"||!rule&&g["entries"].Any(e=>(string)e["visualRole"]=="Terrain")){collision=(Tilemap)EditorGUILayout.ObjectField("独立碰撞Tilemap",collision,typeof(Tilemap),true);physical=(TileBase)EditorGUILayout.ObjectField("碰撞Tile",physical,typeof(TileBase),false);}if(rule&&(string)g["category"]=="Terrain")WindwardTerrainPolicy.Draw(target);if(rule)automatic=EditorGUILayout.Toggle("自动连接＋稳定变体",automatic);occlude=EditorGUILayout.Toggle("明确放在玩家前遮挡",occlude);paint=EditorGUILayout.Toggle("启用场景绘制",paint);scroll=EditorGUILayout.BeginScrollView(scroll);
            if(rule){var shapes=g["shapes"].ToArray();for(int y=0;y<4;y++){EditorGUILayout.BeginHorizontal();for(int x=0;x<4;x++)Button(g["entries"].Single(e=>(string)e["id"]==(string)shapes[y*4+x]["main"]));EditorGUILayout.EndHorizontal();}EditorGUILayout.LabelField("十字连接");Button(g["entries"].Single(e=>(string)e["id"]==(string)shapes[16]["main"]));foreach(var context in g["contexts"]){var cells=context["cells"].ToArray();for(int y=0;y<=cells.Max(t=>(int)t["y"]);y++){EditorGUILayout.BeginHorizontal();for(int x=0;x<=cells.Max(t=>(int)t["x"]);x++){var cell=cells.FirstOrDefault(t=>(int)t["x"]==x&&(int)t["y"]==y);if(cell==null){GUILayout.Space(32);continue;}var shape=shapes.Single(s=>(string)s["id"]==(string)cell["shapeId"]);var entry=g["entries"].Single(e=>(string)e["id"]==(string)shape["main"]);if(cell["index"]!=null&&cell["index"].Type!=JTokenType.Null){var old=GUI.backgroundColor;GUI.backgroundColor=Color.yellow;Button(entry,32);GUI.backgroundColor=old;}else{var sprite=WindwardCanonicalArt.Sprite(entry);var r=GUILayoutUtility.GetRect(32,32,GUILayout.Width(32),GUILayout.Height(32));var q=sprite.rect;GUI.DrawTextureWithTexCoords(r,sprite.texture,new Rect(q.x/sprite.texture.width,q.y/sprite.texture.height,q.width/sprite.texture.width,q.height/sprite.texture.height));}}EditorGUILayout.EndHorizontal();}GUILayout.Space(8);}var current=shapes.FirstOrDefault(s=>s["variants"].Values<string>().Contains(selected));EditorGUILayout.LabelField("同部位变体");if(current!=null){EditorGUILayout.BeginHorizontal();foreach(var id in current["variants"].Values<string>())Button(g["entries"].Single(e=>(string)e["id"]==id));EditorGUILayout.EndHorizontal();}EditorGUILayout.LabelField("特殊片 · 仅手动");}
            var entries=g["entries"].Where(e=>!rule||(bool?)e["manualOnly"]==true).ToArray();for(int i=0;i<entries.Length;i++){if(i%6==0)EditorGUILayout.BeginHorizontal();Button(entries[i]);if(i%6==5||i==entries.Length-1)EditorGUILayout.EndHorizontal();}EditorGUILayout.EndScrollView();
        }
        void SceneGUI(SceneView view)
        {
            if(!paint||target==null)return;var ev=Event.current;if(ev.alt||ev.type!=EventType.MouseDown||ev.button!=0)return;
            try{WindwardLayeredDecorations.Require();var g=catalog["libraries"].Concat(catalog["manualGroups"]).ElementAt(group);bool rule=g["shapes"]!=null;var entry=g["entries"].FirstOrDefault(e=>(string)e["id"]==selected)??g["entries"][0];string role=rule?(string)g["category"]:(string)entry["visualRole"];if(occlude){if(rule||!entry["allowedVisualRoles"].Values<string>().Contains("ForegroundOcclusion"))throw new InvalidOperationException("此图库不允许玩家前遮挡");role="ForegroundOcclusion";}
                var renderer=target.GetComponent<TilemapRenderer>();if(renderer==null||renderer.sortingLayerName!="WW_"+role)throw new InvalidOperationException("目标Tilemap须显式配置 WW_"+role);if(target.layoutGrid==null||EmberTerrainEditing.GetWorldCellSize(target)!=Vector2.one)throw new InvalidOperationException("需要原生1×1网格");if(role!="Terrain"&&target.GetComponent<Collider2D>()!=null)throw new InvalidOperationException("装饰不能带碰撞");
                var ray=HandleUtility.GUIPointToWorldRay(ev.mousePosition);if(!new Plane(target.transform.forward,target.transform.position).Raycast(ray,out float distance))return;var cell=target.WorldToCell(ray.GetPoint(distance));string path=rule?(string)g["unityRoot"]+"/Tiles/"+(automatic?"Auto-"+WindwardCanonicalArt.SeedFor(target,cell,(string)g["id"]).ToString("D2"):"Manual-"+(string)entry["id"])+".asset":(string)entry["unityTile"];var tile=AssetDatabase.LoadAssetAtPath<TileBase>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
                if(role=="Terrain"){if(collision==null||physical==null||collision==target||collision.layoutGrid!=target.layoutGrid||EmberTerrainEditing.GetWorldCellSize(collision)!=Vector2.one)throw new InvalidOperationException("主体必须明确绑定同Grid的独立碰撞层");if(rule){tile=WindwardTerrainPolicy.ForCell((string)g["id"],!automatic,(string)entry["id"],WindwardCanonicalArt.SeedFor(target,cell,(string)g["id"]),target,cell);WindwardRuleTerrainAuthoring.Paint(target,collision,cell,(EmberTerrainTile)tile,physical,Matrix4x4.identity,ev.shift);}else{tile=WindwardTerrainPolicy.BodyOther(entry);Undo.RegisterCompleteObjectUndo(new UnityEngine.Object[]{target,collision},"主体指定片与碰撞");target.SetTile(cell,ev.shift?null:tile);target.SetTileFlags(cell,TileFlags.None);target.SetTransformMatrix(cell,WindwardCanonicalArt.NativeOffset(entry));var low=target.transform.TransformPoint(target.CellToLocalInterpolated((Vector3)cell+target.tileAnchor))-new Vector3(.5f,.5f,0);var pc=collision.WorldToCell(low+new Vector3(.5f,.5f,0));collision.SetTile(pc,ev.shift?null:physical);if(!ev.shift){collision.SetTileFlags(pc,TileFlags.None);collision.SetTransformMatrix(pc,Matrix4x4.Translate(collision.transform.InverseTransformPoint(low)-collision.CellToLocal(pc)));collision.SetColliderType(pc,Tile.ColliderType.Grid);}target.RefreshAllTiles();collision.RefreshAllTiles();EditorSceneManager.MarkSceneDirty(target.gameObject.scene);}}
                else{Undo.RegisterCompleteObjectUndo(target,"新版装饰放置");target.SetTile(cell,ev.shift?null:tile);target.SetTileFlags(cell,TileFlags.None);target.SetTransformMatrix(cell,rule?Matrix4x4.identity:WindwardCanonicalArt.NativeOffset(entry));target.SetColliderType(cell,Tile.ColliderType.None);target.RefreshAllTiles();EditorSceneManager.MarkSceneDirty(target.gameObject.scene);}ev.Use();view.Repaint();
            }catch(Exception ex){paint=false;ShowNotification(new GUIContent(ex.Message));}
        }
    }
}
