#!/usr/bin/env python3
"""Search extracted assets for a byte string (e.g. a prefab name)."""

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
needle = sys.argv[1].encode() if len(sys.argv) > 1 else b"MainHudUI"
roots = [ROOT / "working" / "assets", ROOT / "working" / "apk" / "assets"]

for root in roots:
    if not root.exists():
        continue
    for path in root.rglob("*"):
        if not path.is_file():
            continue
        try:
            data = path.read_bytes()
        except OSError:
            continue
        if needle in data:
            index = data.find(needle)
            print(path.relative_to(ROOT), f"count={data.count(needle)}")
            print("   ", data[max(0, index - 90) : index + 90])
