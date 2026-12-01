"""Sparx HTTP protocol helpers.

Mirrors EB.Sparx.HttpEndPoint / EB.QueryString / EB.Hmac from the client so we
can validate signatures and build responses the client can parse.
"""

from __future__ import annotations

import base64
import hashlib
import hmac
import time
import urllib.parse
from typing import Any


def envelope(result: Any = None, error: str | None = None, **extra: Any) -> dict[str, Any]:
    """Build the JSON envelope expected by EB.Sparx.Response.Parse."""
    payload: dict[str, Any] = {
        "result": {} if result is None else result,
        "ts": int(time.time()),
        "qos": -1,
    }
    if error is not None:
        payload["err"] = error
    payload.update(extra)
    return payload


def _escape(value: str) -> str:
    """Equivalent of QueryString.Escape (RFC 3986 unreserved set)."""
    safe = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_.!~*'()"
    return "".join(c if c in safe else f"%{ord(c):02X}" for c in value)


def stringify_sorted(query: dict[str, str]) -> str:
    """Equivalent of QueryString.StringifySorted(Dot.Flatten(query))."""
    return "&".join(
        f"{_escape(key)}={_escape(query[key])}" for key in sorted(query.keys())
    )


def compute_signature(
    api_key: str,
    method: str,
    host: str,
    path: str,
    query: dict[str, str],
    body: bytes | None,
) -> str:
    """Equivalent of HttpEndPoint.Sign (HMAC-SHA1, base64)."""
    query = {k: v for k, v in query.items() if k != "sig"}
    data = stringify_sorted(query)
    parts = [method, host, path, data]
    if body is not None:
        parts.append(body.decode("utf-8", errors="replace"))
    message = "\n".join(parts) + "\n"
    digest = hmac.new(api_key.encode("utf-8"), message.encode("utf-8"), hashlib.sha1)
    return base64.b64encode(digest.digest()).decode("ascii")


def parse_query(raw_query: str) -> dict[str, str]:
    """Equivalent of QueryString.Parse (uses WWW.UnEscapeURL)."""
    result: dict[str, str] = {}
    for pair in raw_query.lstrip("?").split("&"):
        if not pair:
            continue
        bits = pair.split("=")
        key = urllib.parse.unquote(bits[0])
        result[key] = urllib.parse.unquote(bits[1]) if len(bits) == 2 else ""
    return result
