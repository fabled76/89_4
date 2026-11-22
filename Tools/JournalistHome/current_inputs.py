"""Validate the kept home payload without LocalArchive or output dependencies."""
from pathlib import Path
import hashlib
import json
import re
import subprocess

ROOT = Path(__file__).resolve().parents[2]
CONFIG = Path(__file__).with_suffix(".json")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    config = json.loads(CONFIG.read_text(encoding="utf-8"))
    try:
        git_root = Path(subprocess.check_output(["git", "rev-parse", "--show-toplevel"], cwd=ROOT, stderr=subprocess.DEVNULL).decode().strip()).resolve()
    except subprocess.CalledProcessError:
        git_root = None
    missing = [name for name in config["kept_files"] if not (ROOT / name).is_file()]
    assert not missing, missing
    # A checkout-index export has no .git of its own; never mistake its parent repository for it.
    if git_root == ROOT:
        tracked = set(subprocess.check_output(["git", "ls-files", "-z"], cwd=ROOT).decode().split("\0"))
        untracked = set(config["kept_files"]) - tracked
        assert not untracked, sorted(untracked)
    guids = {}
    for meta in (ROOT / "Assets").rglob("*.meta"):
        match = re.search(r"^guid: (\w+)", meta.read_text(encoding="utf-8-sig"), re.M)
        if match:
            assert match[1] not in guids, (meta, guids.get(match[1]))
            guids[match[1]] = meta.with_suffix("")
    for name in config["kept_files"]:
        path = ROOT / name
        if name.startswith("Assets/") and not name.endswith(".meta") and not path.name.startswith("."):
            assert Path(str(path) + ".meta").is_file(), name
        if path.suffix == ".cs":
            text = path.read_text(encoding="utf-8-sig")
            assert '"output/' not in text and '"LocalArchive/' not in text, name
    source = ROOT / "SourceArt/JournalistHome/Character_R10"
    ready = json.loads((source / "READY.json").read_text())
    manifest_path = source / ready["manifest"]
    assert digest(manifest_path) == ready["manifest_sha256"]
    manifest = json.loads(manifest_path.read_text())
    for name, entry in manifest["files"].items():
        assert digest(source / name) == entry["sha256"], name
    runtime = ROOT / "Assets/_Game/Art/JournalistHome/Character_R10"
    frames = list(runtime.glob("*.png"))
    assert len(frames) == 34
    for frame in frames:
        assert frame.read_bytes() == (source / "runtime/character" / frame.name).read_bytes(), frame
    audio = ROOT / "AudioProduction/JournalistHome"
    references = 0
    for session in audio.rglob("*.rpp"):
        for name in re.findall(r'FILE "([^"]+)"', session.read_text(encoding="utf-8")):
            path = (session.parent / name.replace("\\", "/")).resolve()
            assert path.is_relative_to(audio.resolve()) and path.is_file(), name
            references += 1
    inputs = json.loads((ROOT / "SourceArt/JournalistHome/INPUTS.json").read_text())
    for entry in inputs["selected_files"]:
        assert digest(ROOT / entry["path"]) == entry["sha256"], entry["path"]
    print(json.dumps({"kept_files": len(config["kept_files"]), "runtime_R10_frames": len(frames),
                      "reaper_media_references": references, "unique_asset_guids": len(guids),
                      "scope": "repository" if git_root == ROOT else "source export", "result": "PASS"}))


if __name__ == "__main__":
    main()
