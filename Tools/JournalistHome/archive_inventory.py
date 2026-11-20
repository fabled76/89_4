"""Conservative, read-only dependency inventory. Never moves/deletes source files.

Run: python Tools/JournalistHome/archive_inventory.py [--home-verified]
Unresolved/dynamic paths intentionally force archival in place, not guessed repairs.
"""
from pathlib import Path
import argparse
import ast
import hashlib
import json
import os
import re
from collections import defaultdict, deque

ROOT = Path(__file__).resolve().parents[2]
HOME = "Assets/_Game/Scenes/JournalistHome.unity"
OUTPUT = ROOT / "output/journalist_home"
parser = argparse.ArgumentParser()
parser.add_argument("--home-verified", action="store_true")
options = parser.parse_args()
if options.home_verified:
    proof = json.loads((OUTPUT / "HOME_VERIFICATION.json").read_text(encoding="utf-8"))
    assert proof["result"] == "PASS"
    assert proof["sceneSHA256"] == hashlib.sha256((ROOT / HOME).read_bytes()).hexdigest()
    for name in ["PROBUILDER_HOME", "ENVIRONMENT_HOME", "CHARACTER_HOME", "AUDIO_HOME", "PROGRAMMER_HOME"]:
        assert (ROOT / "Docs/Handoffs" / (name + ".md")).is_file(), name

files = []
for directory in ["Assets", "Docs", "Tools", "AudioProduction", "output"]:
    for parent, directories, names in os.walk(ROOT / directory):
        directories[:] = [name for name in directories if name not in {".git", "validation"}]
        files.extend(Path(parent) / name for name in names if name != "ARCHIVE_INVENTORY.json")
relative = {p.relative_to(ROOT).as_posix(): p for p in files}
guid_to_path = {}
for name, path in relative.items():
    if path.suffix == ".meta":
        match = re.search(r"^guid: ([0-9a-f]{32})", path.read_text(encoding="utf-8", errors="replace"), re.M)
        if match:
            guid_to_path[match[1]] = name[:-5]

edges, dependents = defaultdict(set), defaultdict(set)
unresolved = []
extensions = {".cs", ".py", ".json", ".rpp", ".md", ".unity", ".prefab", ".asset", ".mat", ".asmdef", ".ps1", ".txt", ".shader"}
for name, path in relative.items():
    if path.suffix.lower() not in extensions or path.stat().st_size > 4_000_000:
        continue
    text = path.read_text(encoding="utf-8-sig", errors="replace")
    for guid in re.findall(r"guid: ([0-9a-f]{32})", text):
        if guid in guid_to_path:
            edges[name].add(guid_to_path[guid])
    # Literal path evidence includes scene paths/builders/tests and source manifests.
    literals = re.findall(r'"([^"\r\n]+)"', text)
    if path.suffix.lower() == ".rpp":
        literals += re.findall(r'^\s*FILE\s+"?([^"\r\n]+)', text, re.M)
    for literal in literals:
        value = literal.replace("\\\\", "/").replace("\\", "/")
        if "/" not in value and "." not in value:
            continue
        candidates = [ROOT / value, path.parent / value, path.parent.parent / value]
        found = False
        for candidate in candidates:
            try:
                canonical = candidate.resolve().relative_to(ROOT).as_posix()
            except (ValueError, OSError):
                continue
            if canonical in relative:
                edges[name].add(canonical); found = True; break
        if not found and (value.startswith(("Assets/", "output/", "AudioProduction/")) or path.suffix.lower() == ".rpp"):
            unresolved.append({"owner": name, "literal": value, "reason": "Missing, relative-base-dependent, directory or dynamic path; no move inferred"})
    if path.suffix == ".py":
        try:
            tree = ast.parse(text)
            for node in ast.walk(tree):
                module = node.module if isinstance(node, ast.ImportFrom) else None
                if module:
                    target = path.parent / (module.replace(".", "/") + ".py")
                    if target.is_file():
                        edges[name].add(target.relative_to(ROOT).as_posix())
        except SyntaxError:
            unresolved.append({"owner": name, "reason": "Python recipe not statically parsed; keep source chain in place"})
    for target in edges[name]:
        dependents[target].add(name)

active = set()
queue = deque([HOME]) if HOME in relative else deque()
while queue:
    node = queue.popleft()
    if node in active:
        continue
    active.add(node); queue.extend(edges[node])

records = []
for name, path in sorted(relative.items()):
    if path.suffix == ".meta":
        continue
    cache = path.suffix.lower() in {".pyc", ".reapeaks"} or "__pycache__" in path.parts
    critical = (name in active or name.startswith(("Assets/_Game/Scripts/Home/", "Assets/_Game/Scripts/Prologue/",
        "Assets/_Game/Shaders/SpriteLightLab/", "Assets/_Game/Scripts/Studies/SpriteLightLab/",
        "Assets/_Game/Art/JournalistHome/", "Assets/_Game/Data/JournalistHome/",
        "AudioProduction/PrologueAssignment/", "output/art/journalist_home_sources/",
        "output/art/sprite_room_furniture_batch01/", "output/art/protagonist_sprite_v01/delivery_home_r09_v1/")))
    character_chain = any(part in name for part in ["revision_02/", "revision_03_walk/source/", "revision_05_walk/three_quarter/source/", "revision_06_motion/", "revision_07_seams/", "revision_08_volume/", "revision_09_foot_notes/"])
    if cache:
        status, reason = "CACHE_CANDIDATE", "Regenerable cache only; not deleted by this inventory"
    elif critical or character_chain or name.startswith("Docs/"):
        status, reason = "KEEP", "Active home dependency, editable source/source chain, license or current handoff"
    elif not options.home_verified and name.startswith(("Assets/_Game/Scenes/Current", "Assets/_Game/Data/CurrentPlayable/")):
        status, reason = "KEEP", "Current route retained until actual verified home checkpoint"
    else:
        status, reason = "ARCHIVE_IN_PLACE", "Historical development/source; GUID, literal paths, recipes or media may depend on location"
    records.append({"path": name, "classification": status, "reason": reason,
                    "dependents": sorted(dependents[name]), "dependencies": sorted(edges[name]),
                    "destination": name, "physical_move": False, "bytes": path.stat().st_size})

report = {"phase": "VERIFIED_HOME" if options.home_verified else "PREPARATION_NOT_FINAL",
          "home": HOME, "homeExists": (ROOT / HOME).exists(), "physicalMoves": 0,
          "policy": "Archive in place is intentional. No GUID/string/import/RPP relocation is performed.",
          "scopeLimit": "Static evidence only; concatenated/dynamic imports and packed blend links cannot be proven safe to move.",
          "activeHomeClosure": sorted(active), "unresolvedLiteralEvidence": unresolved, "records": records}
OUTPUT.mkdir(parents=True, exist_ok=True)
(OUTPUT / "ARCHIVE_INVENTORY.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
print(json.dumps({"phase": report["phase"], "files": len(records), "activeHomeClosure": len(active), "physicalMoves": 0}))
