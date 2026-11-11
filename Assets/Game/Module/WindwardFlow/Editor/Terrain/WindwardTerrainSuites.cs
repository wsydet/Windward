using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using Ember.LevelAuthoring;
using Ember.LevelAuthoring.Editor;
using Newtonsoft.Json.Linq;

namespace Game.WindwardFlow.Editor
{
    // Project-owned suite registration; existing forest assets and frozen rooms stay intact.
    public static class WindwardTerrainSuites
    {
        public const string ForestRockRoot="Assets/GameResource/Windward/Terrain/Themes/ForestRock";
        public const string Revision="terrain-suites-20261104-r5";
        public const string EarthStoneRoot="Assets/GameResource/Windward/Terrain/Themes/EarthStone";
        public const string DarkEarthRoot="Assets/GameResource/Windward/Terrain/Themes/DarkEarth";
        public const string GreyEarthRoot="Assets/GameResource/Windward/Terrain/Themes/GreyEarth";
        public const string CoolForestRockRoot="Assets/GameResource/Windward/Terrain/Themes/CoolForestRock";
        public const string PurpleSummitRoot="Assets/GameResource/Windward/Terrain/Themes/PurpleSummit";
        public static readonly string[] Ids={"forest1-29","forest-rock-29","earth-stone-29","dark-earth-29","grey-earth-29","cool-forest-rock-29","purple-summit-29","walls21-soil-29"};
        public static bool Contains(string id)=>Ids.Contains(id);
        public static string Root(string id)=>id=="forest1-29"?WindwardForest29.Root:id=="forest-rock-29"?ForestRockRoot:id=="earth-stone-29"?EarthStoneRoot:id=="dark-earth-29"?DarkEarthRoot:id=="grey-earth-29"?GreyEarthRoot:id=="cool-forest-rock-29"?CoolForestRockRoot:id=="purple-summit-29"?PurpleSummitRoot:id=="walls21-soil-29"?WindwardCanonicalArt.Root+"/Rules/"+id:throw new ArgumentException("未知瓦片套件");
        public static JObject Catalog(string id)=>WindwardCanonicalArt.Available?WindwardCanonicalArt.Library(id):WindwardAuthoringAssets.ResolveCatalogPaths(JObject.Parse(System.IO.File.ReadAllText(Root(id)+"/catalog.json")));
        public static string Variant(JToken shape,int seed,string suiteId){var pool=shape["variants"].Values<string>().ToArray();return pool[WindwardForest29.Hash(suiteId+"|"+seed+"|"+(int)shape["mask"])%(uint)pool.Length];}
        public static string AutoPath(string id,int seed)=>Root(id)+"/Tiles/Auto-"+seed.ToString("D2")+".asset";
        public static string ManualPath(string id,string variant)=>Root(id)+"/Tiles/Manual-"+variant+".asset";
        public static object RegisterForestRock()=>RegisterSuite("forest-rock-29");
        public static object RegisterSuite(string id){
            if(id=="forest1-29")throw new ArgumentException("Use the original forest registration service");
            return RegisterCatalog(Catalog(id));
        }
        public static object RegisterCatalog(JObject c){
            if(WindwardCanonicalArt.Available)return WindwardCanonicalArt.RegisterLibrary(WindwardCanonicalArt.Library((string)c["id"]));
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("Legacy terrain sprite generation");
            WindwardRuleTerrainAuthoring.Require();string id=(string)c["id"],root=(string)c["unityRoot"];if(!root.StartsWith("Assets/Game/Development/Windward/",StringComparison.Ordinal))throw new ArgumentException("候选图库路径无效");
            foreach(var e in c["entries"].Concat(new[]{new JObject{["unitySprite"]=(string)c["missingUnitySprite"]}})){
                var importer=(TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)e["unitySprite"]));var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
                bool change=importer.textureType!=TextureImporterType.Sprite||importer.spritePixelsPerUnit!=10||importer.filterMode!=FilterMode.Point||importer.textureCompression!=TextureImporterCompression.Uncompressed||settings.spriteMeshType!=SpriteMeshType.FullRect;
                if(!change)continue;
                settings.spriteMeshType=SpriteMeshType.FullRect;settings.spriteAlignment=(int)SpriteAlignment.Center;importer.SetTextureSettings(settings);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=10;importer.spritePivot=new Vector2(.5f,.5f);importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;importer.SaveAndReimport();
            }
            if(!AssetDatabase.IsValidFolder(root+"/Tiles"))AssetDatabase.CreateFolder(root,"Tiles");
            var sprites=c["entries"].ToDictionary(e=>(string)e["id"],e=>AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)e["unitySprite"])));var missing=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)c["missingUnitySprite"]));
            void Save(string path,string identity,Sprite fallback,EmberTerrainTile.Rule[] rules){var tile=EmberLevelAssetService.Upsert<EmberTerrainTile>(path,t=>t.Configure(identity,(string)c["connectionGroup"]??"windward.ground",Vector2.one,new Vector3(.5f,.5f,0),EmberTerrainPhysics.Decoration,fallback,Color.white,rules));if(EmberTerrainEditing.ValidateRules(tile).Length!=0)throw new InvalidOperationException("套件规则无效："+path);}
            for(int seed=0;seed<64;seed++)Save(root+"/Tiles/Auto-"+seed.ToString("D2")+".asset",id+".auto."+seed,missing,c["shapes"].Select(s=>new EmberTerrainTile.Rule{required=(int)s["mask"],forbidden=WindwardForest29.Relevant((int)s["mask"])^(int)s["mask"],priority=1,sprite=sprites[Variant(s,seed,id)]}).Concat(new[]{new EmberTerrainTile.Rule{sprite=missing,priority=0}}).ToArray());
            foreach(var e in c["entries"])Save(root+"/Tiles/Manual-"+(string)e["id"]+".asset",id+".manual."+(string)e["id"],sprites[(string)e["id"]],new[]{new EmberTerrainTile.Rule{sprite=sprites[(string)e["id"]],priority=1}});
            return new{suite=id,automatic=64,manual=c["entries"].Count(),revision=Revision};
        }
        public static EmberTerrainTile Resolve(JObject item){
            string id=(string)item["terrainGroup"];
            if((int?)item["terrainPolicyVersion"]==2){
                if(!Contains(id))throw new ArgumentException("未知主体材质");
                string mode=(string)item["terrainInteriorMode"]??"quiet";if(mode!="quiet"&&mode!="textured")throw new ArgumentException("内部变体设置无效");
                if(item["terrainUnsupportedMask"]!=null)throw new ArgumentException("该形状尚未制作，请手动指定");
                return WindwardTerrainPolicy.Resolve(id,(string)item["terrainFill"]=="manual",(string)item["terrainVariant"],(int?)item["terrainSeed"]??0,mode=="textured",(int?)item["terrainContinuationMask"]??0,new Vector3(.5f,.5f,0));
            }
            if(id=="forest1-29")return WindwardForest29.Resolve(item);
            if(!Contains(id))throw new ArgumentException("未知瓦片套件");string path;
            if((string)item["terrainFill"]=="manual"){
                string variant=(string)item["terrainVariant"];if(!Catalog(id)["entries"].Any(e=>(string)e["id"]==variant))throw new ArgumentException("手动图形不属于当前套件");path=ManualPath(id,variant);
            }else{
                int seed=(int?)item["terrainSeed"]??-1;if(seed<0||seed>=64)throw new ArgumentException("稳定种子无效");if(item["terrainUnsupportedMask"]!=null)throw new ArgumentException("该连接形状尚未制作，请先明确指定手动图形");path=AutoPath(id,seed);
            }
            return AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path))??throw new InvalidOperationException("套件资源尚未登记："+path);
        }
    }
}
