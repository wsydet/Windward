"""Bake verified original room cells once; Mountain remains read-only."""
import json, hashlib, re, struct, sys
from pathlib import Path
root = Path(__file__).resolve().parents[1]
read = lambda p: json.loads(p.read_text(encoding="utf-8-sig"))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
old = root.parent / "Mountain"
physics = old / "ProjectSettings/Physics2DSettings.asset"
matrix = bytes.fromhex(re.search(r"m_LayerCollisionMatrix: (\w+)", physics.read_text())[1])
rows = struct.unpack("<32I", matrix)
assert all(not (rows[11] & (1 << i)) for i in (0,3,6,7,9,10,12))
assert rows[11] & (1 << 8)
catalog = read(root / "Migration/Mountain/room-reconstruction-catalog.json")
room_id = sys.argv[1] if len(sys.argv)>1 else "forest/1778836078"
room = next(r for r in catalog["rooms"] if r["id"] == room_id)
boxes, maps = [], []
for entry in room["maps"]:
    if not entry["activeTerrainCandidate"]: continue
    path = root / entry["path"]
    assert sha(path) == entry["sha256"]
    data = read(path); spans = {}
    for c in data["cells"]:
        assert c["tileSource"] == "Assets/Level/TempLevel/tempTile.asset"
        q = c["worldGridQuad"]
        x0,x1 = min(v["x"] for v in q),max(v["x"] for v in q)
        y0,y1 = min(v["y"] for v in q),max(v["y"] for v in q)
        assert abs(x1-x0-1)<1e-6 and abs(y1-y0-1)<1e-6
        spans.setdefault((y0,y1),[]).append((x0,x1))
    for (y0,y1), pieces in sorted(spans.items()):
        merged=[]
        for a,b in sorted(pieces):
            if merged and abs(merged[-1][1]-a)<1e-6: merged[-1][1]=b
            else: merged.append([a,b])
        boxes += [dict(x=(a+b)/2,y=(y0+y1)/2,w=b-a,h=y1-y0) for a,b in merged]
    maps.append(entry)
mechanisms=read(root / "Migration/Mountain/mechanism-source-catalog.json")
flowers=[m for m in mechanisms["mechanisms"] if m["kind"]=="dandelion" and m["id"] in room["objectIds"]]
assert flowers
first=max(flowers,key=lambda m:m["worldPosition"]["y"])
spawn=dict(x=first["worldPosition"]["x"],y=first["worldPosition"]["y"]+2.5)
if room_id=="forest/1547666139": spawn=dict(x=192,y=80) # Highest flower has original solid wall overhead.
assert not any(abs(b["x"]-spawn["x"])<b["w"]/2+.5 and abs(b["y"]-spawn["y"])<b["h"]/2+1 for b in boxes), "Diagnostic spawn intersects original terrain"
if room_id=="forest/1778836078": spawn=dict(x=250,y=155.5)
result=dict(sourceRoom=room["id"],sourceName=room["sourceName"],spawn=spawn,
            boxes=boxes,flowers=[dict(id=m["id"],position=m["worldPosition"]) for m in flowers],maps=maps,
            excluded=["collapsing platforms","directional mushrooms","checkpoint logic","hidden wall presentation","visual-only maps"],
            scope="Original static collision and dandelions only; diagnostic spawn above highest flower; not full route",
            excludedMechanisms=[dict(id=m["id"],kind=m["kind"]) for m in mechanisms["mechanisms"] if m["id"] in room["objectIds"] and m["kind"]!="dandelion"],
            sourcePhysics=dict(sha256=sha(physics),row11=hex(rows[11]),
                               enabledLayers=[i for i in range(32) if rows[11]>>i&1],
                               player3=False,ground0=False,machine9=False,wind8=True),
            sourceFiles={p:sha(old/p) for p in ["Assets/Prefab/Temp/Pugy.prefab","Assets/Prefab/Wind.prefab","ProjectSettings/TagManager.asset",
                                               "Assets/Script/Machine/DandelionControl.cs","Assets/Script/Machine/DandelionCollsion.cs"]})
(root/("Migration/Mountain/s3-dandelion-original-room.json" if room_id=="forest/1778836078" else "Migration/Mountain/s3-dandelion-room-"+room_id.split("/")[1]+".json")).write_text(json.dumps(result,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
print(room_id, len(boxes),len(flowers),spawn)
