#!/usr/bin/env python3
"""Print crash reports captured by the emulator's request log."""

from __future__ import annotations

import json
from pathlib import Path

LOG = Path(__file__).resolve().parent.parent / "working" / "server_logs" / "requests.jsonl"


def main() -> None:
    lines = LOG.read_text(encoding="utf-8").splitlines() if LOG.exists() else []
    bugs = []
    for index, line in enumerate(lines):
        try:
            record = json.loads(line)
        except json.JSONDecodeError:
            continue
        if record.get("path") == "/bugs":
            bugs.append((index, record))
    print(f"crash reports: {len(bugs)}")
    for index, record in bugs[-3:]:
        body = record.get("body", "")
        print(f"\n--- line {index} at {record.get('time')} (body {len(body)} chars) ---")
        try:
            data = json.loads(body)
        except json.JSONDecodeError:
            print("(truncated) TAIL:", body[-1500:])
            continue
        print("condition:", data.get("condition"))
        print("error:", data.get("error"))
        for entry in data.get("log", [])[-12:]:
            print("  ", entry)


if __name__ == "__main__":
    main()
