"""Validate the checked-in Web player against the Unity inputs before deploying."""
from pathlib import Path
import gzip
import hashlib
import json
import math
import re
import sys

root = Path(__file__).resolve().parents[1]
manifest = root / "Documentation" / "release.json"
data = json.loads((root / "Assets/Resources/Archive.json").read_text(encoding="utf-8"))
sources = {item["id"]: item for item in data["sources"]}
assert len(data["entries"]) == 10 and len(data["recent"]) == 8
entries = data["entries"] + data["recent"]
diagram = json.loads((root / "Assets/Resources/Present.json").read_text(encoding="utf-8"))
assert len(diagram["lots"]) == 58 and len(diagram["aux"]) == 17
places = diagram["lots"] + diagram["aux"]
for locale in ("name", "jp", "en"):
    labels = {lot[locale] for lot in places}
    assert len(labels) == len(places) and all(labels)
for lot in places:
    assert lot["n"] > 0 and lot["w"] > 0 and lot["d"] > 0
    assert 30 < lot["x"] < 1970 and 65 < lot["y"] < 1465
assert all(b["n"] == 1 for b in diagram["aux"])
assert next(b for b in places if b["kind"] == "library")["n"] == 5
wings = [(b, w) for b in diagram["lots"] for w in b["wings"]]
assert len(wings) == 49
assert all(min(w["w"], w["d"]) >= 9 for _, w in wings)
levels = [b["n"] for b in places] + [7 if b["kind"] == "tower" else b["n"] for b, _ in wings]
floors = sum(levels)
cars = [n for n in levels if n > 1]
assert floors == 626 and len(cars) == 107 and sum(cars) == 609
assert max(cars) <= 15  # Five rows of three controls in the cabin
assert next(b for b in places if b["kind"] == "arena")["n"] == 4
for name in ("Elevator", "Ride", "Windows", "Yifu"):
    path = root / "Assets/Scripts" / (name + ".cs")
    assert path.is_file() and path.with_suffix(".cs.meta").is_file()
areas = places + [w for _, w in wings]
for i, a in enumerate(areas):
    for b in areas[:i]:
        assert any(2 * abs(a[axis]-b[axis]) >= a[span]+b[span]
                   for axis, span in (("x", "w"), ("y", "d"))), (a, b)
for entry in data["recent"]:
    assert abs(entry["x"]) < 970 * .64 and abs(entry["z"]) < 700 * .64
    assert (entry["px"]-entry["x"])**2 + (entry["pz"]-entry["z"])**2 < 7.5**2
doors = [p.get("doors", "S") for p in places]
assert sum(map(len, doors)) == 83
assert all(row and set(row) <= set("SNWE") and len(set(row)) == len(row) for row in doors)
assert doors[1] == "SN" and places[21]["n"] == 5
# Test the full width, including the diagonals and the bends around Moon Lake.
# Coordinates are in plan units. The two glass halls are elliptical.
assert len(diagram["roads"]) == 148
for lane in diagram["roads"]:
    x, y = lane["x"], lane["y"]
    vx, vy = lane["a"]-x, lane["b"]-y
    radius = lane["w"]/2
    n = math.ceil(math.hypot(vx, vy))
    assert n and radius > 0
    for i, lot in enumerate(areas):
        w, d = lot["w"]/2, lot["d"]/2
        dx, dy = lot["x"]-x, lot["y"]-y
        if abs(dx-.5*vx) > w+radius+.5*abs(vx) or abs(dy-.5*vy) > d+radius+.5*abs(vy):
            continue
        for j in range(n+1):
            u, v = abs(dx-j*vx/n), abs(dy-j*vy/n)
            edge = (math.hypot(u/w, v/d)-1)*d if i in (5, 6) else max(u-w, v-d)
            assert edge >= radius-.15, (lane, lot)
assert list(sources) == list("ABCDEFGHIJKLMNOPQRSTUVWXYZ")
for item in sources.values():
    assert item["url"].startswith("https://") and len(item["title"]) == 3
for record in entries:
    for key in ("name", "text", "place", "note"):
        assert len(record[key]) == 3 and all(record[key]), record
    assert 1 <= len(record["refs"]) <= 3 and set(record["refs"]) <= sources.keys()
floor_guide = (root / "Assets/Scripts/Lift.cs").read_text(encoding="utf-8")
assert all(f'"{refs}"' in floor_guide for refs in ("WY", "RZ", "QX", "QR"))
assert set("".join(item["refs"] for item in entries) + data["broadcastSource"] + data["printSource"] + "WXYZ") == set(sources)
assert data["broadcastSource"] == "O"
assert data["printSource"] == "P"
art = root / "Assets/Resources/Ink"
plates = {"Plate"+str(i) for i in range(len(entries))}
assert {p.stem for p in art.glob("Plate*.png")} == plates
for name in plates | set("Stamp Masthead Badge Clock School Record Plan Gazette Guide Last Year Autumn Arrow Flight Fold "
                         "Star West East Campus24 Compass Locate Chart News Speaker Skip".split()):
    p = art / (name+".png")
    assert p.read_bytes()[:8] == bytes.fromhex("89504e470d0a1a0a") and p.with_suffix(".png.meta").is_file(), name
# Resources.Load resolves a missing map to null even when the player builds.
daylight = root / "Assets/Resources/Daylight"
bindings = re.findall(r'Map\("(_\w+)","(\w+)"\);', (root / "Assets/Scripts/Daylight.cs").read_text())
assert len({uniform for uniform, name in bindings}) == len(bindings) == 11
for uniform, name in bindings:
    sky = uniform in {"_Afternoon", "_Sunset"}
    path = daylight / (name + (".hdr" if sky else ".jpg"))
    with path.open("rb") as f:
        assert f.read(10).startswith(b"#?RADIANCE" if sky else b"\xff\xd8\xff"), name
    assert path.with_suffix(path.suffix + ".meta").is_file(), name
# The modern canopy clips on alpha in both shadow and colour passes. Each
# precinct of the reflection atlas must contain eight square views.
modern_maps = {"Ginkgo", "CampusHorizon"}
lightbox = (root / "Assets/Scripts/Lightbox.cs").read_text()
assert set(re.findall(r'Resources.Load<Texture2D>\("Daylight/(\w+)"\)', lightbox)) == modern_maps
for name in modern_maps:
    path = daylight / (name + ".png")
    with path.open("rb") as f:
        header = f.read(26)
    assert header.startswith(b"\x89PNG\r\n\x1a\n") and header[24:26] == b"\x08\x06", name
    w, h = int.from_bytes(header[16:20], "big"), int.from_bytes(header[20:24], "big")
    assert (w == h and w >= 512) if name == "Ginkgo" else (w == h*2 and h % 4 == 0 and h >= 512), name
    assert path.with_suffix(".png.meta").is_file(), name
clips = {"Poplars", "Canal", "Lamps", "Crickets", "FourTen", "Sparrows", "Paper", "Bowls",
         "Slate", "Yard", "Recess", "Avenue", "Keyboard"}
for surface in ("Plank", "Grass", "Gravel", "Tile", "Stair"):
    clips.update(surface+str(n) for n in range(4))
announcements = data["broadcasts"] + data["messages"]
assert len(data["broadcasts"]) == 6 and len(data["messages"]) == 4
assert len({b["clip"] for b in announcements}) == len(announcements)
for notice in announcements:
    assert len(notice["caption"]) == 3 and all(notice["caption"])
    clips.update(notice["clip"]+layer for layer in ("Horn", "Return"))
sounds = root / "Assets/Resources/Sound"
assert {p.stem for p in sounds.glob("*.ogg")} == clips
for name in clips:
    path = sounds / (name+".ogg")
    assert path.read_bytes()[:4] == b"OggS" and path.stat().st_size > 4000, name
    assert path.with_suffix(".ogg.meta").is_file(), name
assert "Assets/Scenes/Pingleyuan.unity" in (root / "ProjectSettings/EditorBuildSettings.asset").read_text()
index = (root / "Web/index.html").read_text(encoding="utf-8")
assert "{{{" not in index
for name in ["loader.js", "data.unityweb", "framework.js.unityweb", "wasm.unityweb"]:
    asset = root / "Web/Build" / ("Web." + name)
    assert "Build/" + asset.name in index and asset.stat().st_size > 1000, name
    if name.endswith("unityweb"):
        raw = gzip.decompress(asset.read_bytes())
        assert len(raw) > 1000
        if name == "wasm.unityweb":
            assert raw[:4] == b"\0asm"

def fingerprint(directory):
    h = hashlib.sha256()
    for path in sorted((root / directory).rglob("*")):
        if not path.is_file() or path.name == ".DS_Store":
            continue
        h.update(path.relative_to(root).as_posix().encode() + b"\0")
        h.update(hashlib.sha256(path.read_bytes()).digest())
    return h.hexdigest()

now = {part: fingerprint(part) for part in ["Assets", "Packages", "ProjectSettings", "Web"]}
if sys.argv[1:] == ["--record"]:
    manifest.write_text(json.dumps(now, indent=2)+"\n")
else:
    for part, value in json.loads(manifest.read_text()).items():
        if now[part] != value:
            sys.exit(f"{part} changed. Rebuild the player, then run Tools/release.py --record")
    assert now == json.loads(manifest.read_text())
print(f"Checked WebGL files, project fingerprints, {len(diagram['roads'])} road segments, {sum(map(len, doors))} entrances, {len(places)} building entries, {len(wings)} wings, {floors} floor destinations, {len(cars)} elevators with {sum(cars)} stops, 18 illustrated trilingual notes, 10 broadcasts, {len(clips)} sounds, {len(bindings)+len(modern_maps)} daylight textures and {len(sources)} references.")
