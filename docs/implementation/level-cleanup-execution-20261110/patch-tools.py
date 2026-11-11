"""Apply approved editor-only resource redirects and retire historical entry points."""
import pathlib,json,gzip,re,ast,sys
ROOT=pathlib.Path('.');O=ROOT/'docs/implementation/level-cleanup-execution-20261110';P=ROOT/'docs/implementation/level-cleanup-manifest-20261110'
moves=json.loads((O/'approved-shared-moves.json').read_text(encoding='utf-8'));q=json.loads((P/'classification-input.json').read_text(encoding='utf-8'));c=json.loads(gzip.decompress((P/q['gzip']).read_bytes()));files=json.loads((P/'tool-file-actions.json').read_text(encoding='utf-8'));resolved=json.loads((O/'resolved-historical-path-constants.json').read_text(encoding='utf-8'))
mapping={x['source']:x['target'] for x in moves};mapping.update(c['aliases'])
helper='Game.WindwardFlow.Editor.WindwardArchivedMapInputs'
code='''using System;
using System.Collections.Generic;
namespace Game.WindwardFlow.Editor
{
    // Approved 2026-11-10 cleanup. Frozen source catalogs keep their historical paths.
    public static class WindwardArchivedMapInputs
    {
        private static readonly Dictionary<string,string> Moved = new(StringComparer.Ordinal)
        {
'''+''.join('            { '+json.dumps(a)+', '+json.dumps(b)+' },\n' for a,b in sorted(mapping.items()))+'''        };
        public static string Resolve(string path) => path != null && Moved.TryGetValue(path, out var target) ? target : path;
        public static void Require(string operation)
            => throw new InvalidOperationException(operation + ": 历史关卡输入已按确认清单归档，入口已退役。请使用当前32房与保留Approach的工作台入口；历史复现先按docs/implementation/level-cleanup-execution-20261110恢复对应输入和工具备份。");
    }
}
'''
def mask(t):
 # Keep offsets/newlines, blank comments and string/char literals before structural parsing.
 a=list(t);i=0
 while i<len(t):
  start=i;end=None
  if t.startswith('//',i):end=t.find('\n',i);end=len(t) if end<0 else end
  elif t.startswith('/*',i):z=t.find('*/',i+2);end=len(t) if z<0 else z+2
  elif t[i] in ['"',"'"]:
   quote=t[i];verbatim=i>0 and t[i-1]=='@';j=i+1
   while j<len(t):
    if not verbatim and t[j]=='\\':j+=2;continue
    if t[j]==quote:
     if verbatim and j+1<len(t) and t[j+1]==quote:j+=2;continue
     j+=1;break
    j+=1
   end=j
  if end is not None:
   for k in range(start,end):
    if a[k] not in '\r\n':a[k]=' '
   i=end
  else:i+=1
 return ''.join(a)
sharednames={'WindwardAuthoringAssets.cs','WindwardLevelAuthoringAdapter.cs','WindwardRoomSceneGuides.cs','WindwardCanonicalArt.cs','WindwardForest29.cs','WindwardForestDecorations.cs','WindwardTerrainSuites.cs','WindwardLayeredDecorations.cs'}
oldfiles={x['file'] for x in files if x['file'].endswith('.cs') and pathlib.Path(x['file']).name not in sharednames}
currentprefix='Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031'
for x in resolved:
 if x['path'].startswith(currentprefix) and not x['type'].endswith('Builder'):continue
 if x['path'] in ['Assets/Game/Development/Windward/LevelAuthoring']:continue
 name=x['type'].split('.')[-1]
 for p in (ROOT/'Assets/Game').rglob(name+'.cs'):
  if p.name not in sharednames and '/Editor/' in p.as_posix():oldfiles.add(p.as_posix())
method=re.compile(r'\b(?:public|internal)\s+static\s+(?:async\s+)?[\w<>\[\],.?\s]+?\b(?P<name>\w+)\s*\([^{};]*?\)\s*(?P<body>=>|\{)')
entry=re.compile(r'^(?:Create|Prepare|Build|Begin|Launch|Assemble|Wire|Upgrade|Repair|Resume|VerifyAndReceipt|Start$)')
changes=[];out={}
for p in (ROOT/'Assets/Game').rglob('*.cs'):
 t=p.read_bytes().decode('utf-8-sig');old=t;nl='\r\n' if '\r\n' in t else '\n';path=p.as_posix();methods=[];inserts=[]
 if path in oldfiles:
  masked=mask(t)
  for m in method.finditer(masked):
   name=m['name']
   if not entry.match(name):continue
   s=m.end();guard=helper+'.Require('+json.dumps(p.stem+'.'+name)+');'
   if m['body']=='{':inserts.append((s,s,nl+'            '+guard+nl))
   else:
    semi=masked.find(';',s)
    if semi<0:raise RuntimeError('expression method without terminator:'+path)
    # Expression functions selected here are void/tasks or return a value; retain return semantics.
    declaration=masked[m.start():m.start('name')]
    returns=not bool(re.search(r'\bvoid\s*$',declaration) or re.search(r'\basync\s+(?:Task|UniTask)\s*$',declaration))
    expr=t[s:semi].strip();replacement='{ '+guard+' '+('return ' if returns else '')+expr+'; }'
    inserts.append((m.start('body'),semi+1,replacement))
   methods.append(name)
  for at,end,s in sorted(inserts,reverse=True):t=t[:at]+s+t[end:]
 if p.name=='WindwardAuthoringAssets.cs':
  t=t.replace('if (string.IsNullOrEmpty(path)) return path;','if (string.IsNullOrEmpty(path)) return path;'+nl+'            path = WindwardArchivedMapInputs.Resolve(path);',1)
  for name in ['RegisterFormalScenes','InstallMaterials','InstallObservedTerrain']:
   pat=re.compile(r'(\b'+name+r'\([^)]*\)\s*\{)');m=pat.search(t)
   if m:t=t[:m.end()]+nl+'            '+helper+'.Require('+json.dumps(p.stem+'.'+name)+');'+nl+t[m.end():];methods.append(name)
 if p.name=='WindwardForest29.cs':
  needle='if(WindwardCanonicalArt.Available)return WindwardCanonicalArt.RegisterLibrary(WindwardCanonicalArt.Library("forest1-29"));'
  assert needle in t;t=t.replace(needle,needle+nl+'            '+helper+'.Require("Legacy forest sprite generation");',1)
 if p.name=='WindwardTerrainSuites.cs':
  needle='if(WindwardCanonicalArt.Available)return WindwardCanonicalArt.RegisterLibrary(WindwardCanonicalArt.Library((string)c["id"]));'
  assert needle in t;t=t.replace(needle,needle+nl+'            '+helper+'.Require("Legacy terrain sprite generation");',1)
 # Every project Windward editor asset reader uses the same lossless path translation.
 if '/Editor/' in path and any('/'+z+'/' in path for z in ['WindwardFlow','WindwardPlayer','WindwardStickers']):
  masked=mask(t);ins=[];pattern=re.compile(r'(?:AssetDatabase\.(?:LoadAssetAtPath\s*<[^<>]+>|LoadAllAssetsAtPath|LoadMainAssetAtPath)|PrefabUtility\.LoadPrefabContents|AssetImporter\.GetAtPath)\s*\(')
  for m in pattern.finditer(masked):
   start=m.end();depth=1;j=start
   while j<len(t) and depth:
    if masked[j]=='(':depth+=1
    elif masked[j]==')':depth-=1
    j+=1
   if depth:raise RuntimeError('unbalanced loader:'+path)
   expr=t[start:j-1]
   if 'ResolveResourcePath(' in expr:continue
   ins += [(start,'Game.WindwardFlow.Editor.WindwardAuthoringAssets.ResolveResourcePath('),(j-1,')')]
  for at,s in sorted(ins,reverse=True):t=t[:at]+s+t[at:]
 if t!=old:
  out[path]=t.encode('utf-8');changes.append({'path':path,'retiredMethods':methods,'resourceReaderRedirects':len(ins)//2 if '/Editor/' in path and 'ins' in locals() else 0})
out['Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardArchivedMapInputs.cs']=code.encode()
pychanges=[]
for x in files:
 p=pathlib.Path(x['file'])
 if p.suffix!='.py':continue
 t=p.read_bytes().decode('utf-8-sig');tree=ast.parse(t);lines=t.splitlines(keepends=True);at=0
 for node in tree.body:
  if isinstance(node,ast.Expr) and isinstance(node.value,ast.Constant) and isinstance(node.value.value,str):at=node.end_lineno;continue
  if isinstance(node,ast.ImportFrom) and node.module=='__future__':at=node.end_lineno;continue
  break
 guard='\nif __name__ == "__main__":\n    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")\n\n'
 new=''.join(lines[:at])+guard+''.join(lines[at:]);ast.parse(new);out[p.as_posix()]=new.encode('utf-8');pychanges.append(p.as_posix())
(O/'tool-code-edit-plan.json').write_text(json.dumps({'csharp':changes,'newHelper':'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardArchivedMapInputs.cs','python':pychanges,'redirectCount':len(mapping)},ensure_ascii=False,indent=2),encoding='utf-8')
if '--apply' in sys.argv:
 for p,v in out.items():pathlib.Path(p).write_bytes(v)
print(json.dumps({'csharpFiles':len(changes),'newHelper':1,'pythonFiles':len(pychanges),'retiredMethods':sum(len(x['retiredMethods']) for x in changes),'apply':'--apply' in sys.argv}))
