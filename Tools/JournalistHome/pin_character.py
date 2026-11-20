"""Pin the published home R09 runtime/clip data without touching a Unity scene."""
from pathlib import Path
import hashlib
import json

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "output/art/protagonist_sprite_v01/delivery_home_r09_v1"
ART = ROOT / "Assets/_Game/Art/JournalistHome/Character_R09"
DATA = ROOT / "Assets/_Game/Data/JournalistHome/Integration/Character_R09"

ready = json.loads((SOURCE / "READY.json").read_text(encoding="utf-8"))
raw = (SOURCE / ready["manifest"]).read_bytes()
assert hashlib.sha256(raw).hexdigest() == ready["manifest_sha256"]
manifest = json.loads(raw)
assert manifest["delivery_id"] == "CHARACTER_HOME_R09_V1" and manifest["runtime_self_contained"]
for relative, entry in manifest["files"].items():
    path = (SOURCE / relative).resolve()
    assert path.is_relative_to(SOURCE.resolve()), relative
    assert path.is_file() and hashlib.sha256(path.read_bytes()).hexdigest() == entry["sha256"], relative

ART.mkdir(parents=True, exist_ok=True); DATA.mkdir(parents=True, exist_ok=True)
def write_preserving(path, content):
    if path.exists():
        assert path.read_bytes() == content, f"Existing pinned content differs: {path}"
    else:
        path.write_bytes(content)

for name in ["manifest.json", "READY.json", "audit.json", "source_dependencies.json"]:
    write_preserving(DATA / name, (SOURCE / name).read_bytes())
write_preserving(DATA / "clips.json", (SOURCE / "contracts/clips.json").read_bytes())
write_preserving(DATA / "rig.json", (SOURCE / "contracts/rig.json").read_bytes())
write_preserving(DATA / ".gitattributes", b"*.json -text\n")
mapping = []
for relative, entry in manifest["files"].items():
    if not relative.startswith("runtime/character/") or not relative.endswith(".png"):
        continue
    destination = ART / Path(relative).name
    write_preserving(destination, (SOURCE / relative).read_bytes())
    mapping.append({"source": (SOURCE / relative).relative_to(ROOT).as_posix(),
                    "asset": destination.relative_to(ROOT).as_posix(), "sha256": entry["sha256"]})
assert len(mapping) == 34
clips = []
for role, source in manifest["clips"].items():
    clips.append({"role": role, "endRootMetres": source["end_root_displacement_m"],
                  "frames": [{"asset": (ART / Path(name).name).relative_to(ROOT).as_posix(),
                              "seconds": seconds, "rootMetres": root}
                             for name, seconds, root in zip(source["frames"], source["frame_durations_s"], source["root_samples_m"])]})
config = {"delivery": manifest["delivery_id"], "ppu": manifest["registration"]["pixels_per_unit"],
          "pivot": manifest["registration"]["pivot_normalized_bottom_left"], "clips": clips,
          "mirroring": "Working integration option; source independently validates right-facing only",
          "frames": mapping}
write_preserving(DATA / "import.json", (json.dumps(config, indent=2) + "\n").encode("utf-8"))
print(json.dumps({"delivery": manifest["delivery_id"], "runtimeFrames": len(mapping),
                  "manifestSHA256": ready["manifest_sha256"], "sceneWrites": 0}))
