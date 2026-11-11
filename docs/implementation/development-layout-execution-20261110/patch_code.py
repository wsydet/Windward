"""Stage/apply minimal editor lookup changes; source JSON and gameplay code remain untouched."""
import pathlib,json,hashlib,sys
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/development-layout-execution-20261110';state=json.loads((O/'state.json').read_text(encoding='utf-8'));B=R/state['backupRoot'];moves=json.loads((O/'approved-root-moves.json').read_text(encoding='utf-8'));changes=[]
def edit(path,fn):
 p=R/path;old=p.read_bytes();text=old.decode('utf-8-sig');new=fn(text);assert new!=text,path;data=new.encode('utf-8');dest=B/'code-patches'/path;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(data);changes.append({'path':path,'beforeSHA256':hashlib.sha256(old).hexdigest(),'afterSHA256':hashlib.sha256(data).hexdigest(),'staged':dest.relative_to(R).as_posix()})
helper='Assets/Game/Module/WindwardPlayer/Editor/WindwardArchivedMapInputs.cs'
def resolver(t):
 assert 'if (Moved.TryGetValue(path, out var target)) return target;' in t
 t=t.replace('if (Moved.TryGetValue(path, out var target)) return target;','if (Moved.TryGetValue(path, out var target)) path = target;')
 t=t.replace('return roots[i, 1] + path.Substring(roots[i, 0].Length);','return RelocateCurrent(roots[i, 1] + path.Substring(roots[i, 0].Length));')
 needle='            return path;\n        }\n        public static void Require'
 nl='\r\n' if '\r\n' in t else '\n';needle=needle.replace('\n',nl)
 assert needle in t
 block='''            return RelocateCurrent(path);
        }
        public const string CurrentLayoutRevision = "development-layout-20261110";
        public static string RelocateCurrent(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;
            string[,] roots = {
'''+''.join('                { '+json.dumps(x['source'])+', '+json.dumps(x['target'])+' },\n' for x in moves)+'''            };
            for (int i = 0; i < roots.GetLength(0); i++)
                if (path == roots[i, 0] || path.StartsWith(roots[i, 0] + "/", StringComparison.Ordinal))
                    return roots[i, 1] + path.Substring(roots[i, 0].Length);
            return path;
        }
        public static void Require'''
 return t.replace(needle,block.replace('\n',nl),1)
edit(helper,resolver)
def authoring(t):
 needle='        public static void EnsureFolder(string folder)';nl='\r\n' if '\r\n' in t else '\n'
 block='''        // Translate resource lookup/output paths in memory; frozen JSON stays byte-identical.
        public static Newtonsoft.Json.Linq.JObject ResolveCatalogPaths(Newtonsoft.Json.Linq.JObject catalog)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal) {
                "unityRoot", "unityTile", "unityMaterial", "unitySprite", "missingUnitySprite", "asset"
            };
            foreach (var property in catalog.Descendants().OfType<Newtonsoft.Json.Linq.JProperty>()
                .Where(p => keys.Contains(p.Name) && p.Value.Type == Newtonsoft.Json.Linq.JTokenType.String).ToArray())
                property.Value = ResolveResourcePath((string)property.Value);
            return catalog;
        }

'''.replace('\n',nl)
 assert needle in t;return t.replace(needle,block+needle,1)
edit('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAuthoringAssets.cs',authoring)
def guides(t):
 needle='new[]{"Assets/Game/Development/Windward"}';assert needle in t;return t.replace(needle,'new[]{"Assets/Game/Levels/Windward","Assets/Game/Development/Windward"}',1)
edit('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomSceneGuides.cs',guides)
catalogs=['JObject.Parse(File.ReadAllText(Root+"/catalog.json"))']+['JObject.Parse(System.IO.File.ReadAllText('+expr+'))' for expr in ['Root+"/catalog.json"','Root(id)+"/catalog.json"','LeafRoot+"/catalog.json"','TopRoot+"/catalog.json"','CatalogPath']]
for name in ['WindwardCanonicalArt','WindwardForest29','WindwardForestDecorations','WindwardLayeredDecorations','WindwardTerrainSuites','WindwardRuleTerrainAuthoring']:
 def update(t):
  for x in moves:t=t.replace('"'+x['source']+'"','"'+x['target']+'"')
  for value in catalogs:t=t.replace(value,'WindwardAuthoringAssets.ResolveCatalogPaths('+value+')')
  if name=='WindwardCanonicalArt':
   t=t.replace('mp.Contains("ForestDecorations_20261104/")?','(mp.Contains("ForestDecorations_20261104/")||mp.StartsWith(WindwardForestDecorations.Root+"/",StringComparison.Ordinal))?')
   t=t.replace('mp.Contains("TopFragments_20261104/")?','(mp.Contains("TopFragments_20261104/")||mp.StartsWith(WindwardLayeredDecorations.TopRoot+"/",StringComparison.Ordinal))?')
  return t
 edit('Assets/Game/Module/WindwardFlow/Editor/Terrain/'+name+'.cs',update)
(O/'code-edits.json').write_text(json.dumps(changes,ensure_ascii=False,indent=2),encoding='utf-8')
if '--apply' in sys.argv:
 for x in changes:
  p=R/x['path'];assert hashlib.sha256(p.read_bytes()).hexdigest()==x['beforeSHA256'];p.write_bytes((R/x['staged']).read_bytes())
 print('Applied '+str(len(changes))+' editor-only source changes; explicit Unity compilation now required')
else:print('Staged '+str(len(changes))+' editor-only source changes; originals untouched')
