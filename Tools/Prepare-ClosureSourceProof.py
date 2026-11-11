from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
mapping=json.loads((root/'docs/implementation/evidence/stage2-connection-closure-20261031/forest-port-mapping-r1.json').read_text(encoding='utf-8-sig'))
code=(root/'Tools/Stage2-AllThemeSourceProofR3.cs.txt').read_text(encoding='utf-8-sig')
extra='\nvar shaft=Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(Game.WindwardFlow.Editor.WindwardConnectionClosureBuilder.Evidence+"/forest-port-mapping-r1.json"))["tileEdits"];\nforeach(var group in shaft.GroupBy(t=>(string)t["root"]))declaredSeams[group.Key]=group.Select(t=>new Vector3Int((int)t["cell"][0],(int)t["cell"][1],(int)t["cell"][2])).Distinct().ToArray();\n'
code=code.replace('var seamPresence=',extra+'var seamPresence=',1)
code=code.replace('WindwardAllThemeBatchBuilder','WindwardConnectionClosureBuilder').replace('all-theme-source-proof-r3.json','source-proof-r1.json')
code=code.replace('declaredSeamRemovals=12','declaredSeamRemovals='+str(12+len(mapping['tileEdits'])))
code=code.replace('Ten previously accepted forest seam cells and two new explicitly documented summit return seam cells are normalized from original hashes and their absence is asserted; all other map data compared.','Prior12 accepted seam cells plus current explicitly recorded33 vertical shaft cells are normalized from original hashes and absence asserted; all other map data compared. Added summit bevel and chapter gates recorded separately.')
(root/'Tools/ConnectionClosure-SourceProof.cs.txt').write_text(code,encoding='utf-8')
print('Prepared source fingerprint with '+str(len(mapping['tileEdits']))+' explicit new cell deltas')
