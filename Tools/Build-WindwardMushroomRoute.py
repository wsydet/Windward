"""Read-only original room input for a bounded mushroom-to-ledge traversal."""
import json
import hashlib
from pathlib import Path

root = Path(__file__).resolve().parents[1]
catalog_path = root / "Migration/Mountain/room-reconstruction-catalog.json"
catalog = json.loads(catalog_path.read_text(encoding="utf-8-sig"))
room = next(r for r in catalog["rooms"] if r["id"] == "forest/75565365")
boxes, evidence = [], []
for entry in room["maps"]:
    if not entry["activeTerrainCandidate"]:
        continue
    path = root / entry["path"]
    assert hashlib.sha256(path.read_bytes()).hexdigest() == entry["sha256"]
    data = json.loads(path.read_text(encoding="utf-8-sig"))
    rows = {}
    for cell in data["cells"]:
        # This room's collision map consists of the same square source tempTile.
        assert cell["tileSource"] == "Assets/Level/TempLevel/tempTile.asset"
        vertices = cell["worldGridQuad"]
        x0, x1 = min(v["x"] for v in vertices), max(v["x"] for v in vertices)
        y0, y1 = min(v["y"] for v in vertices), max(v["y"] for v in vertices)
        assert abs(x1-x0-1) < 1e-6 and abs(y1-y0-1) < 1e-6
        rows.setdefault((y0, y1), []).append((x0, x1))
    for (y0, y1), spans in sorted(rows.items()):
        merged = []
        for x0, x1 in sorted(spans):
            if merged and abs(merged[-1][1]-x0) < 1e-6:
                merged[-1][1] = x1
            else:
                merged.append([x0, x1])
        boxes.extend({"x": (a+b)/2, "y": (y0+y1)/2, "w": b-a, "h": y1-y0}
                     for a, b in merged)
    evidence.append(entry)
assert sum(b["w"]*b["h"] for b in boxes) == 333
result = {"sourceRoom": room["id"], "sourceName": room["sourceName"],
          "scope": "Original active collision-grid whitebox, mushroom to right ledge only; no full room completion claim",
          "spawn": {"x": 33.5, "y": 27}, "mushroom": {"x": 36, "y": 27.75},
          "target": {"minX": 42, "maxX": 44, "topY": 29.75},
          "boxes": boxes, "maps": evidence,
          "excluded": ["secret walls", "checkpoint logic", "sticker", "visual-only maps"],
          "sourceCatalogSha256": hashlib.sha256(catalog_path.read_bytes()).hexdigest()}
output = root / "Migration/Mountain/s3-mushroom-original-route.json"
output.write_text(json.dumps(result, ensure_ascii=False, indent=2)+"\n", encoding="utf-8")
print(f"333 original cells -> {len(boxes)} row boxes; mushroom (36,27.75), target x42..44 top29.75")
