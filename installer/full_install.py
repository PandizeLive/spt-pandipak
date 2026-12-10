"""Prepare the exact pinned player files, then use Pandipak's transactional installer."""
from pathlib import Path
from functools import lru_cache
import hashlib
import importlib.util
import json
import lzma
import msvcrt
import os
import shutil
import subprocess
import sys
import tempfile
import time
import zipfile
import zlib

KIT = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("pack_setup",KIT/"setup.py")
setup = importlib.util.module_from_spec(spec)
spec.loader.exec_module(setup)

@lru_cache(maxsize=1)
def archive_hashes():
    return setup.read_json(KIT/"archive-hashes.json")


def copy_slice(archive, part, target):
    with archive.open("rb") as source, target.open("wb") as dest:
        source.seek(part["start"])
        remaining = part["length"]
        while remaining:
            chunk = source.read(min(1024 * 1024, remaining))
            if not chunk:
                raise ValueError("The source archive ended inside a pinned range.")
            dest.write(chunk)
            remaining -= len(chunk)


class Progress:
    """One running total for the whole installation. The launcher turns "done / total" into its progress bar."""
    total = done = 0
    last = 0.0

    @classmethod
    def show(cls, text, received=0, force=False):
        if not force and time.monotonic() - cls.last < 2:
            return
        cls.last = time.monotonic()
        done = min(cls.done + received, cls.total)
        print(f'{text}: {done//1000000:,} / {cls.total//1000000:,} MB', flush=True)


# Curl failures worth another try: the connection dropped, stalled or never opened.
RETRY = {5, 6, 7, 16, 18, 28, 35, 52, 55, 56, 92}


def download(group, part, partial):
    """Fill the partial file from where the last attempt stopped. False means the host refused a byte range."""
    curl = Path(os.environ["SystemRoot"])/"System32/curl.exe"
    url, failures, refused = group["url"], 0, 0
    while True:
        have = partial.stat().st_size if partial.exists() else 0
        if have > part["length"]:
            partial.unlink()
            continue
        left = part["length"] - have
        if not left:
            return True
        ranged = have > 0 or part["length"] != group["size"]
        args = [str(curl), "-q", "--fail", "--location", "--proto", "=https", "--proto-redir", "=https",
                "--silent", "--show-error", "--connect-timeout", "25", "--speed-time", "90",
                "--speed-limit", "512", "--max-filesize", str(left)]
        if ranged:
            start = part["start"] + have
            args += ["--range", f'{start}-{start+left-1}']
        # Curl can drop Range on a cross-host redirect. Its final URL comes back on stderr, so a second
        # request can start there with the range.
        args += ["--write-out", "%{stderr}\n%{http_code} %{url_effective}", "--globoff", "--", url]
        with partial.open("ab") as output, subprocess.Popen(args, stdout=output, stderr=subprocess.PIPE) as process:
            try:
                while True:
                    try:
                        _, report = process.communicate(timeout=2)
                        break
                    except subprocess.TimeoutExpired:
                        Progress.show("Downloading " + group["name"], partial.stat().st_size)
            except BaseException:   # the launcher was closed
                process.kill()
                raise
        status = process.returncode
        code, _, final = report.decode("utf-8", "replace").strip().rpartition("\n")[2].partition(" ")
        now = partial.stat().st_size
        if ranged and code == "200":
            # The host sent the whole file: whatever was appended is not the range asked for.
            with partial.open("r+b") as f:
                f.truncate(have)
            # Some hosts honor a range only now and then, so ask again before giving up on it.
            refused += 1
            if refused > 4:
                return False
            url = final if url == group["url"] and final.startswith("https://") else group["url"]
            time.sleep(refused)
            continue
        if status == 0 and now == part["length"]:
            return True
        url = group["url"]   # a signed download address may have expired
        failures = 0 if now - have > 8*1024*1024 else failures + 1
        if status not in RETRY and not (status == 22 and code in ("429", "500", "502", "503", "504")) or failures > 8:
            raise RuntimeError(f"Download failed (curl {status}, HTTP {code}). Click Install again to continue from here.")
        print(f'Connection to {group["name"]} dropped. Continuing from {now//1000000:,} MB.', flush=True)
        time.sleep(min(30, 2 ** failures))


def fetch(group, part, cache, fetched):
    path = cache/part["sha"]
    if path.is_file() and (path in fetched or setup.digest(path) == part["sha"]):
        Progress.done += part["length"]
        return path
    partial = cache/(part["sha"] + ".part")
    sliced = part["length"] != group["size"]
    whole = dict(start=0, length=group["size"], sha=archive_hashes()[group["url"]]) if sliced else None
    use_whole = sliced and (cache/whole["sha"]).is_file()
    Progress.show("Downloading " + group["name"], partial.stat().st_size if partial.exists() else 0, force=True)
    if not use_whole and not download(group, part, partial):
        partial.unlink(missing_ok=True)
        if sliced:
            print(f'{group["name"]} needs its full archive.', flush=True)
            use_whole = True
        elif not download(group, part, partial):
            raise RuntimeError("The download host refused this file. Retry the installation.")
    if use_whole:
        archive = cache/whole["sha"]
        if archive not in fetched:
            before = Progress.done
            archive = fetch(group, whole, cache, fetched)
            Progress.done = before
            fetched.add(archive)
        copy_slice(archive, part, partial)
    if partial.stat().st_size != part["length"] or setup.digest(partial) != part["sha"]:
        partial.unlink()
        raise ValueError("The downloaded bytes differ from the pinned release for "+group["name"]+".")
    os.replace(partial, path)
    Progress.done += part["length"]
    return path

def write_zip_slice(data,entry,dest):
    data.seek(entry["offset"])
    remaining=entry["compressed"]
    decoder=zlib.decompressobj(-15) if entry["method"]==zipfile.ZIP_DEFLATED else None
    if not decoder and entry["method"]!=zipfile.ZIP_STORED:raise ValueError("Unsupported ZIP method")
    with dest.open("wb") as output:
        while remaining:
            chunk=data.read(min(remaining,256*1024))
            if not chunk:raise ValueError("Incomplete ZIP member.")
            remaining-=len(chunk)
            output.write(decoder.decompress(chunk) if decoder else chunk)
        if decoder:
            output.write(decoder.flush())
            if not decoder.eof:raise ValueError("Incomplete deflate stream.")

def unpack(group,part,path,folder,files):
    def target(rel):
        if rel not in files or files[rel]["mode"]!="file" or not setup.allowed(rel):
            raise ValueError("Unexpected player file in source recipe.")
        dest=setup.safe(folder,rel)
        dest.parent.mkdir(parents=True,exist_ok=True)
        return dest
    if part["kind"]=="solid":
        filters=[]
        if part["bcj"]:filters.append({"id":lzma.FILTER_X86})
        filters.append({"id":lzma.FILTER_LZMA2,"dict_size":part["dictionary"]})
        decoder=lzma.LZMADecompressor(format=lzma.FORMAT_RAW,filters=filters)
        cursor=0
        with path.open("rb") as data,tempfile.TemporaryFile() as raw:
            while cursor<part["end"]:
                chunk=data.read(256*1024) if decoder.needs_input else b""
                if not chunk and decoder.needs_input:raise ValueError("Incomplete 7z block.")
                decoded=decoder.decompress(chunk,min(1024*1024,part["end"]-cursor))
                cursor+=len(decoded)
                raw.write(decoded)
            for e in part["entries"]:
                raw.seek(e["offset"])
                with target(e["path"]).open("wb") as dest:
                    left=e["size"]
                    while left:
                        b=raw.read(min(1024*1024,left))
                        if not b:raise ValueError("Incomplete player file.")
                        dest.write(b)
                        left-=len(b)
    elif part["kind"]=="zip-slice":
        with path.open("rb") as data:
            for e in part["entries"]:write_zip_slice(data,e,target(e["path"]))
    elif zipfile.is_zipfile(path):
        with zipfile.ZipFile(path) as archive:
            for e in part["entries"]:
                with archive.open(e["member"]) as src,target(e["path"]).open("wb") as dest:
                    shutil.copyfileobj(src,dest,1024*1024)
    else:
        tar=Path(os.environ["SystemRoot"])/"System32/tar.exe"
        for e in part["entries"]:
            with target(e["path"]).open("wb") as out:
                subprocess.run([tar,"-xOf",path,"--",e["member"]],stdout=out,check=True)
    for e in part["entries"]:
        if setup.digest(target(e["path"]))!=files[e["path"]]["sha"]:
            raise ValueError("Source file differs from the pack: "+e["path"])

def prepare_sources(groups, game, files, cache, fetched):
    for g in groups:
        for part in g["parts"]:
            if all((game/e["path"]).is_file() and setup.digest(game/e["path"])==files[e["path"]]["sha"]
                   for e in part["entries"]):
                Progress.done += part["length"]
                continue
            try:
                archive=fetch(g,part,cache,fetched)
                Progress.show("Unpacking "+g["name"],force=True)
                unpack(g,part,archive,KIT/"files",files)
                fetched.add(archive)
            except Exception as error:
                raise RuntimeError(f'{g["name"]}: {error}') from error


def prepare_volume(volume, game, files, cache, fetched):
    name = volume["name"]
    print("Preparing " + name, flush=True)
    for directory in (KIT, KIT.parent):
        archive = directory / (name + ".zip")
        if archive.exists():
            if setup.digest(archive) != volume["sha256"]:
                raise ValueError("Checksum mismatch in local " + archive.name)
            break
    else:
        part = dict(sha=volume["sha256"], length=volume["size"], start=0)
        archive = fetch(volume, part, cache, fetched)
        fetched.add(archive)
    with zipfile.ZipFile(archive) as z:
        if z.namelist() == ["sources.json"]:
            prepare_sources(json.loads(z.read("sources.json")), game, files, cache, fetched)
            return
        for entry in z.infolist():
            rel = entry.filename.removeprefix("files/")
            if rel == entry.filename or not setup.allowed(rel) or files.get(rel, {}).get("mode") != "file":
                raise ValueError("Unexpected file in " + name)
            dest = setup.safe(KIT/"files", rel)
            dest.parent.mkdir(parents=True, exist_ok=True)
            with z.open(entry) as reader, dest.open("wb") as writer:
                shutil.copyfileobj(reader, writer, 1024 * 1024)
            if setup.digest(dest) != files[rel]["sha"]:
                raise ValueError("Wrong content for " + rel)


def main(game):
    setup.check_install(game)
    files=setup.read_json(KIT/"manifest.json")["files"]
    cache=Path(os.environ["LOCALAPPDATA"])/"SPTpp"/"Downloads"
    cache.mkdir(parents=True,exist_ok=True)
    lock=(cache/"lock").open("a+b")
    for attempt in range(8):
        try:
            lock.seek(0)
            msvcrt.locking(lock.fileno(),msvcrt.LK_NBLCK,1)
            break
        except OSError:
            if attempt==7:raise RuntimeError("Another Pandipak installation is still running. Close it, then try again.")
            time.sleep(2)
    fetched=set()
    bundles = setup.read_json(KIT/"bundle-cache.json") if (KIT/"bundle-cache.json").is_file() else []
    sources = setup.read_json(KIT/"sources.json")
    Progress.total = sum(g["size"] for g in bundles) + sum(p["length"] for g in sources for p in g["parts"])
    if bundles:
        module = importlib.util.spec_from_file_location("bundle_cache", KIT/"bundle_cache.py")
        bundle_cache = importlib.util.module_from_spec(module)
        module.loader.exec_module(bundle_cache)
        bundle_cache.install(bundles, game, cache, fetched, fetch, setup, Progress)
    if (KIT/"volumes.json").is_file():
        volumes = setup.read_json(KIT/"volumes.json")
        if [v["name"] for v in volumes] != ["Backports1", "Backports2", "Backports3"]:
            raise ValueError("Incomplete backport volume list.")
        for volume in volumes:
            prepare_volume(volume, game, files, cache, fetched)
    prepare_sources(sources, game, files, cache, fetched)
    print("Checking and installing every file", flush=True)
    setup.install(game,KIT)
    for archive in fetched:
        try:archive.unlink(missing_ok=True)
        except OSError:pass

if __name__=="__main__":
    try:main(Path(sys.argv[1]).resolve())
    except Exception as error:
        print("Installation stopped:",error,file=sys.stderr)
        sys.exit(1)
