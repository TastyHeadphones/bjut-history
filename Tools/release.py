"""Validate the checked-in Web player against the Unity inputs before deploying."""
from pathlib import Path
import gzip
import hashlib
import json
import sys

root = Path(__file__).resolve().parents[1]
manifest = root / "Documentation" / "release.json"
data = json.loads((root / "Assets/Resources/Archive.json").read_text(encoding="utf-8"))
sources = {item["id"]: item for item in data["sources"]}
assert len(data["entries"]) == 10
assert list(sources) == list("ABCDEFGHIJKLMN")
for item in sources.values():
    assert item["url"].startswith("https://") and len(item["title"]) == 3
for record in data["entries"]:
    for key in ("name", "text", "place", "note"):
        assert len(record[key]) == 3 and all(record[key]), record
    assert 1 <= len(record["refs"]) <= 3 and set(record["refs"]) <= sources.keys()
assert set("".join(item["refs"] for item in data["entries"])) == set(sources)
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
print(f"Checked WebGL files, project fingerprints, 10 trilingual notes and {len(sources)} references.")
