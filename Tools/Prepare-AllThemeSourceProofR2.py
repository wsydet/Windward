from pathlib import Path
s=Path('Tools/Stage2-AllThemeSourceProof.cs.txt').read_text(encoding='utf-8')
old='System.Func<UnityEngine.Tilemaps.Tilemap,string> fingerprint=map=>{'
new='''var declaredSeams=new System.Collections.Generic.Dictionary<string,Vector3Int[]>{
 {"forest/1820702166/tilemap-6271823671007955331",new[]{new Vector3Int(8,-11,0),new Vector3Int(9,-11,0)}},
 {"forest/754588450/tilemap-6271823671007955331",new[]{new Vector3Int(-17,-9,0),new Vector3Int(-16,-9,0)}},
 {"forest/521500712/tilemap-6271823671007955331",new[]{new Vector3Int(-14,-11,0),new Vector3Int(-13,-11,0)}},
 {"forest/572031565/tilemap-6271823671007955331",new[]{new Vector3Int(-18,-11,0),new Vector3Int(-17,-11,0)}},
 {"forest/1658144489/tilemap-4419733978505663982",new[]{new Vector3Int(0,-10,0),new Vector3Int(1,-10,0)}}};
var seamPresence=new System.Collections.Generic.List<object>();
System.Func<UnityEngine.Tilemaps.Tilemap,string> fingerprint=map=>{'''
assert old in s;s=s.replace(old,new,1)
old='var tile=map.GetTile(cell);if(tile==null)continue;string guid;long local;'
new='var tile=map.GetTile(cell);if(tile==null)continue;if(declaredSeams.ContainsKey(map.transform.root.name)&&declaredSeams[map.transform.root.name].Contains(cell))continue;string guid;long local;'
assert old in s;s=s.replace(old,new,1)
old='expected.Add(id,fingerprint(map));counts.Add(id,0);'
new=old+'if(declaredSeams.ContainsKey(map.transform.root.name))foreach(var p in declaredSeams[map.transform.root.name])if(!map.HasTile(p))throw new System.Exception("Original declared seam cell missing: "+id+p);'
assert old in s;s=s.replace(old,new,1)
old='maps++;string id=key(map);'
new='maps++;if(declaredSeams.ContainsKey(map.transform.root.name)){bool absent=declaredSeams[map.transform.root.name].All(p=>!map.HasTile(p));seamPresence.Add(new{root=map.transform.root.name,removedCells=declaredSeams[map.transform.root.name].Select(p=>p.ToString()).ToArray(),absent});if(!absent)throw new System.Exception("Approved normalized seam reverted: "+map.transform.root.name);}string id=key(map);'
assert old in s;s=s.replace(old,new,1)
old='var result=new{allMaps,allCells,allHazards,chapters,scope='
new='var result=new{allMaps,allCells,allHazards,seamPresence,originalCells=51468,declaredPreviouslyAcceptedSeamRemovals=10,chapters,scope='
assert old in s;s=s.replace(old,new,1)
s=s.replace('No runtime acceptance.','Only ten exact previously documented accepted seam cells are normalized from original hashes and their absence is asserted; all other map data compared. No runtime acceptance.',1)
s=s.replace('/all-theme-source-proof-r1.json','/all-theme-source-proof-r2.json')
Path('Tools/Stage2-AllThemeSourceProofR2.cs.txt').write_text(s,encoding='utf-8')
print('R2 compares original data with the ten exact previously accepted seam removals explicitly asserted.')
