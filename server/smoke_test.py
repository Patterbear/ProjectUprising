#!/usr/bin/env python3
"""Local smoke test: start the emulator in-process and call its endpoints."""

from __future__ import annotations

import json
import threading
import urllib.request

from .app import EmulatorHTTPServer, SparxServer
from .config import Config
from .protocol import compute_signature


def main() -> None:
    cfg = Config(
        port=18080,
        public_url="http://127.0.0.1:18080",
        log_dir="working/server_logs_test",
    )
    emulator = SparxServer(cfg)
    httpd = EmulatorHTTPServer(("127.0.0.1", cfg.port), emulator)
    threading.Thread(target=httpd.serve_forever, daemon=True).start()

    try:
        cases = [
            ("/public/api/android/3.0.1", None),
            ("/auth/init", b"{}"),
            ("/auth/enumerate", b'{"auth":{"device":{"udid":"abc"}}}'),
            ("/auth/prelogin", b"{}"),
            (
                "/auth/login",
                b'{"authenticator":"device","credentials":{"udid":"abc"}}',
            ),
            ("/account/data", None),
            ("/tuning", None),
            ("/master/list", None),
            ("/push/token", None),
            ("/util/ping", b"{}"),
        ]
        for path, data in cases:
            request = urllib.request.Request(
                f"http://127.0.0.1:{cfg.port}{path}",
                data=data,
                headers={"Content-Type": "application/json"} if data else {},
            )
            with urllib.request.urlopen(request, timeout=5) as response:
                body = json.loads(response.read())
            print(path, response.status, json.dumps(body)[:240])
            if path == "/account/data":
                files = body["result"].get("ota", {}).get("ota", {}).get("files", [])
                print("   OTA bundles:", len(files), [f["name"] for f in files])

        with urllib.request.urlopen(
            f"http://127.0.0.1:{cfg.port}/ota/ota_ui.wad", timeout=20
        ) as response:
            wad = response.read()
        print("ota_ui.wad:", response.status, len(wad), "bytes, zip:", wad[:2] == b"PK")

        print(
            "sig sample:",
            compute_signature(cfg.api_key, "GET", "127.0.0.1", "/x", {"a": "1"}, None)[:16],
        )
        print("log:", emulator.log_path)
    finally:
        httpd.shutdown()
        httpd.server_close()


if __name__ == "__main__":
    main()
