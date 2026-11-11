"""Keep the original exact-content proof and create a narrowly normalized comparison."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
s=(root/'Tools/Stage2-ForestCanopyContentProof.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace('var t=map.GetTile(p);if(t==null)continue;', 'var t=map.GetTile(p);if(t==null)continue;if(map.transform.root.name=="forest/1820702166/tilemap-6271823671007955331"&&p.y==-11&&p.z==0&&(p.x==8||p.x==9))continue;')
s=s.replace('r.sourceActive!=r.candidateActive', '(r.name=="forest/1820702166/tilemap-6271823671007955331/spawn-8,-11,0"||r.name=="forest/1820702166/tilemap-6271823671007955331/spawn-9,-11,0"?r.candidateActive:r.sourceActive!=r.candidateActive)')
s=s.replace('new-content-proof.json','normalized-content-proof.json')
s=s.replace('var checkpoints=actual.Values', 'if(path.EndsWith("/StandOnMantis_Content.unity")){var expectedMap=originals["forest/1820702166/tilemap-6271823671007955331"].GetComponentsInChildren<UnityEngine.Tilemaps.Tilemap>(true).Single();var actualMap=actual["forest/1820702166/tilemap-6271823671007955331"].GetComponentsInChildren<UnityEngine.Tilemaps.Tilemap>(true).Single();foreach(var p in new[]{new Vector3Int(8,-11,0),new Vector3Int(9,-11,0)})if(expectedMap.GetTile(p)==null||actualMap.GetTile(p)!=null)errors.Add("Declared two-cell seam mismatch: "+p);}var checkpoints=actual.Values')
(root/'Tools/Stage2-ForestCanopyNormalizedProof.cs.txt').write_text(s,encoding='utf-8')
