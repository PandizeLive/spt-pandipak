"""Build the file list SPTpp Launcher uses to change an SPT install from one version to another.

    python tools/build_spt_change.py FROM_DIR FROM_VERSION TO_DIR TO_VERSION TO_ARCHIVE TO_URL --out spt

FROM_DIR and TO_DIR are the two official SPT archives fully extracted (7-Zip). TO_ARCHIVE is the official archive
of the target version and TO_URL its public download. Writes spt/spt-FROM-to-TO.json:

  delete   files the old version has and the new one doesn't
  extract  files the new version adds or changes, with their SHA-256 (the launcher checks each one)
  dirs     folders that only the old version had, removed when they end up empty

Run it once per pair of versions, both ways, when the pack moves to a new SPT. The launcher then knows exactly what to
replace and needs no scan of the player's folder.
"""
import argparse, base64, hashlib, json
from pathlib import Path


def tree(root):
    files, dirs = {}, set()
    for p in sorted(root.rglob("*")):
        rel = p.relative_to(root).as_posix()
        if p.is_dir():
            dirs.add(rel)
        else:
            files[rel] = hashlib.sha256(p.read_bytes()).hexdigest()
    return files, dirs


def digest(path, algorithm):
    h = hashlib.new(algorithm)
    with path.open("rb") as f:
        for block in iter(lambda: f.read(1 << 20), b""):
            h.update(block)
    return h


def main():
    a = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    for name in ("from_dir", "from_version", "to_dir", "to_version", "to_archive", "to_url"):
        a.add_argument(name)
    a.add_argument("--eft-build", type=int, default=40743)
    a.add_argument("--out", type=Path, default=Path("spt"))
    o = a.parse_args()
    old, old_dirs = tree(Path(o.from_dir))
    new, new_dirs = tree(Path(o.to_dir))
    archive = Path(o.to_archive)
    if not o.to_url.startswith("https://github.com/SP-Tushonka/"):
        raise SystemExit("Use the official SPT download on GitHub.")
    plan = {
        "schema": 1,
        "from": o.from_version,
        "to": o.to_version,
        "eftBuild": o.eft_build,
        "check": {"path": "SPT_Runtime/SPT.Launcher.exe", "fileVersion": o.to_version + ".0"},
        "archive": {
            "url": o.to_url,
            "size": archive.stat().st_size,
            "sha256": digest(archive, "sha256").hexdigest(),
            "md5b64": base64.b64encode(digest(archive, "md5").digest()).decode(),
        },
        "delete": sorted(set(old) - set(new)),
        "dirs": sorted(old_dirs - new_dirs, key=lambda d: (-d.count("/"), d)),
        "extract": {p: h for p, h in sorted(new.items()) if old.get(p) != h},
    }
    if plan["check"]["path"] not in plan["extract"]:
        raise SystemExit("The SPT launcher must change between versions, the launcher uses it to tell them apart.")
    o.out.mkdir(parents=True, exist_ok=True)
    target = o.out / f"spt-{o.from_version}-to-{o.to_version}.json"
    target.write_text(json.dumps(plan, indent=1) + "\n", encoding="utf-8", newline="\n")
    print(f"{target}: delete {len(plan['delete'])}, extract {len(plan['extract'])}, dirs {len(plan['dirs'])}")


if __name__ == "__main__":
    main()
