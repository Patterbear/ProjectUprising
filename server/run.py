#!/usr/bin/env python3
"""Run the local Sparx emulator.

    python -m server.run --public-url http://192.168.0.226:8080
"""

from __future__ import annotations

import argparse

from .app import EmulatorHTTPServer, SparxServer
from .config import load_config


def main() -> None:
    config = load_config()
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--bind", default=config.bind_host)
    parser.add_argument("--port", type=int, default=config.port)
    parser.add_argument("--public-url", default=config.public_url)
    parser.add_argument("--verify-signatures", action="store_true")
    parser.add_argument("--log-dir", default=config.log_dir)
    args = parser.parse_args()

    config.bind_host = args.bind
    config.port = args.port
    config.public_url = args.public_url.rstrip("/")
    config.verify_signatures = args.verify_signatures or config.verify_signatures
    config.log_dir = args.log_dir

    emulator = SparxServer(config)
    httpd = EmulatorHTTPServer((config.bind_host, config.port), emulator)
    print(f"Sparx emulator listening on {config.bind_host}:{config.port}")
    print(f"Public URL (patch client to this): {config.public_url}")
    print(f"Request log: {emulator.log_path}")
    try:
        httpd.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        httpd.server_close()


if __name__ == "__main__":
    main()
