"""Configuration for the local Sparx emulator.

Values can be set in server/config.json or overridden with environment
variables prefixed with SWAT_ (e.g. SWAT_PUBLIC_URL).
"""

from __future__ import annotations

import json
import os
from dataclasses import dataclass, asdict
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
CONFIG_PATH = ROOT / "server" / "config.json"

# Hardcoded in GameStateStart.InitializeSparx (Assembly-CSharp).
API_KEY = "fWE$+rVB>KIq7xz[8-&|Kcw?4`}N`@*#&pn>FS-Z-(E9i8Y+J*3y+/G{r6x1H< O"


@dataclass
class Config:
    bind_host: str = "0.0.0.0"
    port: int = 8080
    # URL the client must be patched to use. Must be reachable from BlueStacks.
    public_url: str = "http://192.168.0.226:8080"
    api_key: str = API_KEY
    verify_signatures: bool = False
    log_dir: str = "working/server_logs"


def load_config() -> Config:
    cfg = Config()
    if CONFIG_PATH.is_file():
        data = json.loads(CONFIG_PATH.read_text(encoding="utf-8"))
        for key, value in data.items():
            if hasattr(cfg, key):
                setattr(cfg, key, value)
    env_map = {
        "BIND_HOST": "bind_host",
        "PORT": "port",
        "PUBLIC_URL": "public_url",
        "API_KEY": "api_key",
        "VERIFY_SIGNATURES": "verify_signatures",
        "LOG_DIR": "log_dir",
    }
    for env, field in env_map.items():
        raw = os.environ.get(f"SWAT_{env}")
        if raw is None:
            continue
        current = getattr(cfg, field)
        if isinstance(current, bool):
            setattr(cfg, field, raw.lower() in ("1", "true", "yes"))
        elif isinstance(current, int):
            setattr(cfg, field, int(raw))
        else:
            setattr(cfg, field, raw)
    return cfg


def save_default_config(path: Path = CONFIG_PATH) -> None:
    if not path.exists():
        path.write_text(json.dumps(asdict(Config()), indent=2) + "\n", encoding="utf-8")
