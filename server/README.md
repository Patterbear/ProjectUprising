# Local Sparx server emulator

Python stdlib-only server implementing the startup endpoints of the gutted
Sparx API so the client can be walked to its main menu.

## 1. Start the server

```powershell
python -m server.run
```

Defaults: binds `0.0.0.0:8080`, advertises `http://192.168.0.226:8080` to the
client, logs every request to `working/server_logs/requests.jsonl` (ignored by
git). Override without editing files:

```powershell
python -m server.run --public-url http://<host-ip>:8080 --port 8080
```

If Windows Firewall blocks the emulator, allow inbound TCP 8080 (admin shell):

```powershell
New-NetFirewallRule -DisplayName "SWAT Emulator 8080" -Direction Inbound -Protocol TCP -LocalPort 8080 -Action Allow
```

## 2. Patch and install the client

Build a patched, self-signed APK pointing at the server:

```powershell
python tools/patch_apk.py --url http://<host-ip>:8080
```

Output: `working/patched/star-wars-uprising-patched.apk`. Install it in
BlueStacks (drag & drop, or BlueStacks' ADB install). Re-run the patcher and
reinstall whenever the host IP changes.

The URL is patched in place into `Assembly-CSharp.dll` and short URLs are
padded with trailing slashes to keep the string length at 26 characters; the
server normalises repeated slashes.

## 3. Verify connectivity

From a BlueStacks shell (via its bundled `adb.exe`):

```powershell
adb shell ping -c 3 <host-ip>
adb shell curl http://<host-ip>:8080/public/api/android/3.0.1
```

If the host IP is unreachable, check the guest's gateway with
`adb shell ip route` — BlueStacks NAT sometimes uses a different subnet. The
emulator log will show whether requests are arriving at all.

## 4. OTA assets (required for the menu)

`GameStateLogin.CreateUI()` loads `UIPrefabs/General/MainHudUI`, which lives in
the `ota_main` bundle (not `ota_ui`). Both `ota_ui` and `ota_main` are therefore
advertised. Without them the client sits on "logging in" with:

```
ArgumentException: The thing you want to instantiate is null.
  at GameStateLogin.CreateUI ()
```

Extract the `ota_ui` WAD from `Star Wars Uprising v3.0.1 Data.zip` into
`working/assets/com.kabam.swat/files/asset_cache/` (a patcher helper does this
on demand). `/account/data` then advertises it to `OTAManager`, and the server
serves it at `GET /ota/ota_ui.wad`, so the client downloads and mounts it like
the original OTA CDN would. Add the other WADs to the same folder if further
bundles are needed. All WADs found there (plus custom ones in
`working/assets_custom/`) are advertised automatically.

`ota_loc_en` is a custom pack generated from the older EN 2.1.4 OBB by:

```powershell
python tools/build_locale_pack.py
```

It supplies `Bundles/Languages/en` so UI strings render instead of raw keys
like `ui_submit_button`. The packaged 3.0.1 APK is the Russian build and only
contains `Bundles/Languages/ru`.

## 5. Iterate

Each request is logged with its query string, JSON body, and whether the
HMAC-SHA1 `sig` matches the client's hardcoded API key. Signature checking is
off by default (`--verify-signatures` to enable).

The current `/auth/init`, `/auth/prelogin`, `/auth/login`, `/account/data` and
`/util/ping` replies are deliberately minimal. As the client reports errors,
fill in the missing fields in `server/app.py::SparxServer.route`. Client-side
errors are best read from logcat:

```powershell
adb logcat -s Unity DEBUG
```

## Implemented endpoints

| Endpoint | Purpose |
| --- | --- |
| `GET /public/api/<platform>/<version>` | Bootstrap; returns `api.url` |
| `POST /auth/init` | Authenticator/SDK config; only `device` enabled |
| `POST /auth/prelogin` | Returns `salt` (anti-tamper challenge) |
| `POST /auth/login` | Returns `user`, `auth_data`, `stoken`, `server_tag` |
| `GET /account/data` | Per-manager data blob (currently empty) |
| `POST /util/ping` | Keep-alive |

Everything else is logged and answered with an empty success so startup keeps
going and we can discover what else the client calls.
