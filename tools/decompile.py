#!/usr/bin/env python3
"""Reproduce decompiled/v3.0.1-en from the root APK.

Steps:
  1. Extract the APK into the git-ignored ``working/`` scratch directory.
  2. Locate dnSpy.Console (explicit path, tools/dnSpy, or the archive in dump/tools).
  3. Decompile the four game-relevant assemblies with dnSpy.Console.
  4. Rewrite decompiled/manifest.json with hashes of the inputs.

Usage:
    python tools/decompile.py [--apk PATH] [--out DIR] [--dnspy PATH]
"""

from __future__ import annotations

import argparse
import hashlib
import json
import shutil
import subprocess
import zipfile
from datetime import date
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DEFAULT_APK = ROOT / "star-wars-uprising-3-0-1.apk"
DEFAULT_OUT = ROOT / "decompiled" / "v3.0.1-en"
DEFAULT_WORK = ROOT / "working"
ASSEMBLIES = [
    "Assembly-CSharp.dll",
    "Assembly-CSharp-firstpass.dll",
    "crypto.dll",
    "UnityEngine.Networking.dll",
]
CS_FILE_COUNTS = {
    "Assembly-CSharp.dll": 2370,
    "Assembly-CSharp-firstpass.dll": 2007,
    "crypto.dll": 449,
    "UnityEngine.Networking.dll": 75,
}


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def extract_apk(apk: Path, work: Path) -> Path:
    target = work / "apk"
    if target.exists() and any(target.iterdir()):
        print(f"[1/4] Using existing APK extraction: {target}")
        return target
    print(f"[1/4] Extracting {apk.name} -> {target}")
    target.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(apk) as archive:
        archive.extractall(target)
    return target


def find_dnspy(explicit: str | None, work: Path) -> Path:
    if explicit:
        path = Path(explicit).resolve()
        if not path.is_file():
            raise SystemExit(f"dnSpy.Console.dll not found: {path}")
        return path

    installed = ROOT / "tools" / "dnSpy" / "bin" / "dnSpy.Console.dll"
    if installed.is_file():
        return installed

    archive_path = ROOT / "dump" / "tools" / "dnSpy-net-win64.zip"
    if archive_path.is_file():
        target = work / "tools" / "dnSpy"
        print(f"[2/4] Extracting dnSpy from {archive_path}")
        target.mkdir(parents=True, exist_ok=True)
        with zipfile.ZipFile(archive_path) as archive:
            archive.extractall(target)
        return target / "bin" / "dnSpy.Console.dll"

    raise SystemExit(
        "dnSpy.Console.dll not found. Pass --dnspy PATH, place the dnSpy archive "
        "in dump/tools/dnSpy-net-win64.zip, or extract dnSpy into tools/dnSpy/."
    )


def decompile(dnspy: Path, managed: Path, out: Path) -> None:
    dotnet = shutil.which("dotnet")
    if not dotnet:
        raise SystemExit("dotnet runtime not found on PATH")
    out.mkdir(parents=True, exist_ok=True)
    for assembly in ASSEMBLIES:
        stale = out / Path(assembly).stem
        if stale.is_dir():
            shutil.rmtree(stale)

    command = [
        dotnet,
        str(dnspy),
        "--no-sln",
        "--no-resources",
        "--asm-path",
        str(managed),
        "-o",
        str(out),
        *[str(managed / assembly) for assembly in ASSEMBLIES],
    ]
    print(f"[3/4] Decompiling {len(ASSEMBLIES)} assemblies -> {out}")
    subprocess.run(command, check=True)


def write_manifest(apk: Path, managed: Path, out: Path) -> None:
    manifest = {
        "schema_version": 1,
        "game": "Star Wars Uprising",
        "version": "3.0.1",
        "locale": "en",
        "platform": "android",
        "generated_at": date.today().isoformat(),
        "source": {
            "file": apk.name,
            "size_bytes": apk.stat().st_size,
            "sha256": sha256(apk),
        },
        "decompiler": {
            "tool": "dnSpy.Console",
            "version": "6.1.8",
            "runtime": "dotnet",
            "language": "C#",
            "options": ["--no-sln", "--no-resources"],
        },
        "command": "python tools/decompile.py",
        "output_root": str(out.relative_to(ROOT)).replace("\\", "/"),
        "assemblies": [
            {
                "name": name,
                "size_bytes": (managed / name).stat().st_size,
                "sha256": sha256(managed / name),
                "cs_files": CS_FILE_COUNTS[name],
            }
            for name in ASSEMBLIES
        ],
        "total_cs_files": sum(CS_FILE_COUNTS.values()),
        "notes": "Generated output; do not hand-edit.",
    }
    path = out.parent / "manifest.json"
    path.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    print(f"[4/4] Wrote {path}")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--apk", type=Path, default=DEFAULT_APK)
    parser.add_argument("--out", type=Path, default=DEFAULT_OUT)
    parser.add_argument("--dnspy", help="Path to dnSpy.Console.dll")
    parser.add_argument("--work", type=Path, default=DEFAULT_WORK)
    args = parser.parse_args()

    apk = args.apk.resolve()
    out = args.out.resolve()
    work = args.work.resolve()
    if not apk.is_file():
        raise SystemExit(f"APK not found: {apk}")

    extracted = extract_apk(apk, work)
    managed = extracted / "assets" / "bin" / "Data" / "Managed"
    dnspy = find_dnspy(args.dnspy, work)
    decompile(dnspy, managed, out)
    write_manifest(apk, managed, out)


if __name__ == "__main__":
    main()
