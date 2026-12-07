#!/usr/bin/env python3
"""List the OTA bundle names discovered in working/assets."""

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))

from server.app import SparxServer
from server.config import Config

if __name__ == "__main__":
    emulator = SparxServer(Config())
    for name, path in sorted(emulator._build_ota_map().items()):
        print(f"{name:40} {path.name} {path.stat().st_size}")
