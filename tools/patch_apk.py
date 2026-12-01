#!/usr/bin/env python3
"""Patch the APK so the client talks to the local emulator.

The URL literal "https://swat.rpg.kabam.com" is 26 characters. We replace it
in place (same length) in the DLL's #US heap, so no IL rebuilding is needed.
Short URLs are padded with trailing slashes; the server normalises those.

Steps:
  1. Patch Assembly-CSharp.dll inside the extracted APK working copy.
  2. Repack a copy of the APK, dropping the old v1 signature files.
  3. Sign the copy with a locally generated debug key (jarsigner).

Usage:
    python tools/patch_apk.py --url http://192.168.0.226:8080
"""

from __future__ import annotations

import argparse
import shutil
import subprocess
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
APK = ROOT / "star-wars-uprising-3-0-1.apk"
WORK = ROOT / "working" / "patched"
DLL_PATH = "assets/bin/Data/Managed/Assembly-CSharp.dll"
KEYSTORE = WORK / "emulator.keystore"
STORE_PASS = "emulator"
KEY_ALIAS = "emulator"
TARGET_URL = "https://swat.rpg.kabam.com"
TARGET_LENGTH = len(TARGET_URL)


def run(command: list[str]) -> None:
    print("+", " ".join(str(part) for part in command))
    subprocess.run([str(part) for part in command], check=True)


def padded_url(url: str) -> str:
    url = url.rstrip("/")
    if len(url) > TARGET_LENGTH or not url.startswith("http://"):
        raise SystemExit(
            f"URL must start with http:// and be at most {TARGET_LENGTH} chars "
            f"(before padding); got {url!r} ({len(url)} chars)"
        )
    return url + "/" * (TARGET_LENGTH - len(url))


def patch_dll(source: Path, patched_dll: Path, url: str) -> str:
    if not source.is_file():
        raise SystemExit(f"Missing {source} - run tools/decompile.py first")
    replacement = padded_url(url)
    data = bytearray(source.read_bytes())
    target = TARGET_URL.encode("utf-16-le")
    new = replacement.encode("utf-16-le")
    count = 0
    offset = 0
    while True:
        index = data.find(target, offset)
        if index < 0:
            break
        data[index : index + len(new)] = new
        count += 1
        offset = index + len(new)
    if count != 2:
        raise SystemExit(f"Expected 2 URL literals in DLL, found {count}")
    patched_dll.write_bytes(data)
    print(f"Patched {count} URL literals -> {replacement!r}")
    return replacement


def repack(patched_dll: Path, unsigned: Path) -> None:
    drop = (".sf", ".rsa", ".dsa", ".ec")
    with zipfile.ZipFile(APK) as original, zipfile.ZipFile(
        unsigned, "w", zipfile.ZIP_DEFLATED
    ) as output:
        for info in original.infolist():
            if info.filename.lower().endswith(drop):
                continue
            data = patched_dll.read_bytes() if info.filename == DLL_PATH else original.read(info)
            output.writestr(info, data)
    print(f"Repacked {unsigned} ({unsigned.stat().st_size} bytes)")


def sign(unsigned: Path, signed: Path, jarsigner: str, keytool: str) -> None:
    if not KEYSTORE.exists():
        run(
            [
                keytool,
                "-genkeypair",
                "-alias", KEY_ALIAS,
                "-keyalg", "RSA",
                "-keysize", "2048",
                "-validity", "10000",
                "-keystore", str(KEYSTORE),
                "-storepass", STORE_PASS,
                "-keypass", STORE_PASS,
                "-dname", "CN=ProjectUprising Emulator",
            ]
        )
    if signed.exists():
        signed.unlink()
    run(
        [
            jarsigner,
            "-keystore", str(KEYSTORE),
            "-storepass", STORE_PASS,
            "-keypass", STORE_PASS,
            "-signedjar", str(signed),
            str(unsigned),
            KEY_ALIAS,
        ]
    )


def main() -> None:
    global APK
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--url", default="http://192.168.0.226:8080")
    parser.add_argument("--apk", type=Path, default=APK)
    parser.add_argument("--out", type=Path, default=WORK / "star-wars-uprising-patched.apk")
    args = parser.parse_args()

    APK = args.apk.resolve()
    WORK.mkdir(parents=True, exist_ok=True)

    jarsigner = shutil.which("jarsigner")
    keytool = shutil.which("keytool")
    if not jarsigner or not keytool:
        raise SystemExit("jarsigner/keytool not found on PATH (install a JDK)")

    patched_dll = WORK / "Assembly-CSharp.dll"
    patch_dll(ROOT / "working" / "apk" / DLL_PATH, patched_dll, args.url)

    unsigned = WORK / "unsigned.apk"
    repack(patched_dll, unsigned)
    sign(unsigned, args.out.resolve(), jarsigner, keytool)
    print(f"\nPatched APK ready: {args.out.resolve()}")


if __name__ == "__main__":
    main()
