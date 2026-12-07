"""Minimal Sparx HTTP server for Star Wars Uprising v3.0.1.

Implements just enough of the endpoints the client calls during startup to
reach the main menu. Everything is logged to disk so response shapes can be
refined against the real client.
"""

from __future__ import annotations

import json
import re
import secrets
import threading
import time
import zipfile
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import urlsplit

from .config import ROOT, Config
from .protocol import compute_signature, envelope, parse_query


class SparxServer:
    def __init__(self, config: Config) -> None:
        self.config = config
        self.log_dir = (Path(__file__).resolve().parent.parent / config.log_dir).resolve()
        self.log_dir.mkdir(parents=True, exist_ok=True)
        self.log_path = self.log_dir / "requests.jsonl"
        self._log_lock = threading.Lock()
        self._state_lock = threading.Lock()
        self._next_uid = 1000000001
        self._users: dict[str, int] = {}
        self._sessions: dict[str, int] = {}
        self.ota_dir = ROOT / "working" / "assets" / "com.kabam.swat" / "files" / "asset_cache"
        self.ota_custom_dir = ROOT / "working" / "assets_custom"
        self._ota_map: dict[str, Path] = {}

    def log(self, entry: dict) -> None:
        entry["time"] = time.strftime("%Y-%m-%dT%H:%M:%S")
        with self._log_lock, self.log_path.open("a", encoding="utf-8") as handle:
            handle.write(json.dumps(entry, ensure_ascii=False) + "\n")

    def user_for(self, udid: str) -> int:
        with self._state_lock:
            if udid not in self._users:
                self._users[udid] = self._next_uid
                self._next_uid += 1
            return self._users[udid]

    def _build_ota_map(self) -> dict[str, Path]:
        if self._ota_map:
            return self._ota_map
        wads = list(self.ota_dir.glob("*.wad")) if self.ota_dir.is_dir() else []
        wads += list(self.ota_custom_dir.glob("*.wad")) if self.ota_custom_dir.is_dir() else []
        for wad in wads:
            try:
                with zipfile.ZipFile(wad) as archive:
                    for entry in archive.namelist():
                        name = entry.split("/", 1)[0]
                        if name and name not in self._ota_map:
                            self._ota_map[name] = wad
                        break
            except (OSError, zipfile.BadZipFile):
                continue
        return self._ota_map

    def _ota_file(self, name: str) -> dict | None:
        wad = self._build_ota_map().get(name)
        if wad is None:
            return None
        return {
            "url": f"{self.config.public_url}/ota/{name}.wad",
            "name": name,
            "size": wad.stat().st_size,
            "uncompressed": 0,
            "background": False,
            "clientAction": 0,
            "cl": "local",
        }

    def ota_bytes(self, filename: str) -> bytes | None:
        name = filename[:-4] if filename.endswith(".wad") else filename
        wad = self._build_ota_map().get(name)
        return wad.read_bytes() if wad is not None else None

    def _user_object(self, udid: str) -> dict:
        return {
            "uid": self.user_for(udid),
            "name": "Guest",
            "naid": udid,
            "level": 1,
            "geo": "GB",
            "geo_join": "GB",
            "cohort": 0,
            "revenue": 0,
            "time_revenue": 0,
            "time_last": int(time.time()),
        }

    def route(self, method: str, path: str, query: dict[str, str], body: bytes) -> dict:
        """Return the `result` object for a known endpoint."""
        if method == "GET" and path.startswith("/public/api/"):
            return {"api.url": self.config.public_url}

        if method == "POST" and path == "/auth/init":
            # Dot.Find treats dots as nested paths, so `auth.google` must be a
            # nested object rather than a flat key. Keep only `device`; the
            # others need external SDKs and cause the client to hang/crash.
            names = ("device", "gamecenter", "facebook", "wske", "google")
            result: dict[str, object] = {
                "auth": {name: name == "device" for name in names},
                "deeplinking": {"enabled": False},
            }
            for name in names:
                result[name] = {"enabled": name == "device"}
            return result

        if method == "POST" and path == "/auth/enumerate":
            data = json.loads(body.decode("utf-8", errors="replace") or "{}")
            auth = data.get("auth") or {}
            device = auth.get("device") or {}
            udid = str(device.get("udid", "unknown"))
            return [
                {
                    "user": self._user_object(udid),
                    "auth": {
                        "device": {
                            "udid": udid,
                            "deviceName": str(device.get("deviceName", "<unknown>")),
                            "deviceModel": str(device.get("deviceModel", "unknown")),
                        }
                    },
                }
            ]

        if method == "POST" and path == "/auth/prelogin":
            return {"salt": "local-salt"}

        if method == "POST" and path == "/auth/login":
            data = json.loads(body.decode("utf-8", errors="replace") or "{}")
            credentials = data.get("credentials") or {}
            udid = str(credentials.get("udid", data.get("authenticator", "unknown")))
            uid = self.user_for(udid)
            token = secrets.token_hex(16)
            with self._state_lock:
                self._sessions[token] = uid
            return {
                "user": self._user_object(udid),
                "auth_data": {"udid": udid},
                "server_tag": "local",
                "stoken": token,
                "install": True,
                "prelogin_data": {},
            }

        if method == "GET" and path == "/account/data":
            # `tuning` as an empty array stops TuningManager from issuing a
            # separate /tuning request and keeps its parser happy.
            result: dict[str, object] = {"tuning": []}
            names = sorted(self._build_ota_map())
            files = [f for f in (self._ota_file(name) for name in names) if f]
            if files:
                result["ota"] = {
                    "check": "local-ota-7",
                    "refresh": 86400,
                    "ota": {"files": files},
                }
            return result


        if method == "GET" and path == "/tuning":
            return []

        if method == "GET" and path == "/master/list":
            # GameManager.FatalError(ID_SPARX_ERROR_UNKNOWN) if this is empty.
            return [
                {
                    "endpoint": self.config.public_url,
                    "token": "local-master-token",
                    "name": "Local",
                    "pingPort": 8090,
                }
            ]

        if method == "GET" and path == "/push/token":
            # PushManager sets SubSystemState.Error when `websocket` is missing,
            # which makes Hub raise ID_SPARX_ERROR_UNKNOWN ("mynocks").
            websocket = self.config.public_url.replace("http://", "ws://").replace(
                "https://", "wss://"
            )
            return {"websocket": websocket + "/push"}

        if method == "POST" and path == "/util/ping":
            return {}

        # Unknown endpoints: respond successfully so startup can continue and
        # the request shows up in the log for later implementation.
        return {}

    def check_signature(
        self, method: str, host: str, path: str, query: dict[str, str], body: bytes
    ) -> tuple[bool, str, str]:
        provided = query.get("sig", "")
        expected = compute_signature(
            self.config.api_key, method, host, path, query, body if method == "POST" else None
        )
        valid = bool(provided) and secrets.compare_digest(provided, expected)
        return valid, provided, expected


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"
    server_version = "SparxEmu/0.1"

    @property
    def emulator(self) -> SparxServer:
        return self.server.emulator  # type: ignore[attr-defined]

    def log_message(self, fmt: str, *args: object) -> None:
        pass  # Requests are logged to JSONL instead.

    def _handle(self, method: str) -> None:
        split = urlsplit(self.path)
        raw_path = split.path
        # A padded URL may produce '//auth/init'; sign the raw path but route
        # on a normalised one.
        path = re.sub(r"/+", "/", raw_path)
        query = parse_query(split.query)
        length = int(self.headers.get("Content-Length", "0") or "0")
        body = self.rfile.read(length) if length else b""

        if method == "GET" and path.startswith("/ota/"):
            data = self.emulator.ota_bytes(path.rsplit("/", 1)[-1])
            if data is None:
                self._send_raw(404, b"not found", "text/plain")
            else:
                self._send_raw(200, data, "application/octet-stream")
            return

        host = self.headers.get("Host", "").split(":")[0]
        valid, provided, expected = self.emulator.check_signature(
            method, host, raw_path, query, body
        )
        self.emulator.log(
            {
                "method": method,
                "path": raw_path,
                "query": query,
                "body": body.decode("utf-8", errors="replace")[:500000],
                "sig_valid": valid,
                "sig_provided": provided,
                "sig_expected": expected,
            }
        )
        if self.emulator.config.verify_signatures and not valid:
            payload = envelope(error="invalid_signature")
            self._send(403, payload)
            return

        try:
            result = self.emulator.route(method, path, query, body)
            payload = envelope(result)
        except Exception as exc:  # keep the client alive and log the failure
            self.emulator.log({"error": repr(exc), "path": raw_path})
            payload = envelope(error="internal_error")
        self.emulator.log(
            {
                "response": json.dumps(payload, ensure_ascii=False)[:20000],
                "path": raw_path,
                "method": method,
            }
        )
        self._send(200, payload)

    def _send_raw(self, status: int, data: bytes, content_type: str) -> None:
        self.send_response(status)
        self.send_header("Content-Type", content_type)
        self.send_header("Content-Length", str(len(data)))
        self.send_header("Connection", "keep-alive")
        self.end_headers()
        self.wfile.write(data)

    def _send(self, status: int, payload: dict) -> None:
        raw = json.dumps(payload, separators=(",", ":")).encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(raw)))
        self.send_header("Connection", "keep-alive")
        self.end_headers()
        self.wfile.write(raw)

    def do_GET(self) -> None:
        self._handle("GET")

    def do_POST(self) -> None:
        self._handle("POST")


class EmulatorHTTPServer(ThreadingHTTPServer):
    daemon_threads = True

    def __init__(self, address: tuple[str, int], emulator: SparxServer) -> None:
        self.emulator = emulator
        super().__init__(address, Handler)
