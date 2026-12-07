#!/usr/bin/env python3
"""Build a local OTA locale pack from the older EN build's language bundle.

The 3.0.1 APK we patched is the Russian build, so it only ships
`Bundles/Languages/ru`. The client asks for `en` and leaves UI keys untranslated.
This script repackages `languages_en.assetbundle` from the EN 2.1.4 OBB into a
WAD the emulator can serve as `ota_loc_en`.

Output: working/assets_custom/ota_loc_en.wad
"""

from __future__ import annotations

import json
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OBB = ROOT / "exported" / "extracted (EN) 2.1.4" / "main.687824.com.kabam.swat.obb"
OUT = ROOT / "working" / "assets_custom" / "ota_loc_en.wad"
BUNDLE = "languages_en"


def main() -> None:
    if not OBB.is_file():
        raise SystemExit(f"Missing English OBB: {OBB}")
    with zipfile.ZipFile(OBB) as obb:
        assetbundle = obb.read(f"languages/{BUNDLE}.assetbundle")
        toc = json.loads(obb.read("languages/toc.txt").decode("utf-8"))

    OUT.parent.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(OUT, "w", zipfile.ZIP_DEFLATED) as wad:
        wad.writestr(
            "ota_loc_en/packs.txt",
            json.dumps({"packs": {BUNDLE: BUNDLE}}, indent=4) + "\n",
        )
        wad.writestr(f"ota_loc_en/{BUNDLE}/{BUNDLE}.assetbundle", assetbundle)
        wad.writestr(
            f"ota_loc_en/{BUNDLE}/toc.txt",
            json.dumps(
                {
                    "bundles": {BUNDLE: toc["bundles"][BUNDLE]},
                    "files": [],
                    "version": "3.0.1.734205",
                    "scenes": {},
                },
                indent=4,
            )
            + "\n",
        )
    print(f"Built {OUT} ({OUT.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
