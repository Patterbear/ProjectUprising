# Decompiled game assemblies

Generated C# source for **Star Wars Uprising v3.0.1 (EN, Android)**. This is
**generated output**, not hand-maintained source. It was produced from
`star-wars-uprising-3-0-1.apk`.

Do not edit these files by hand: a regeneration will overwrite them. Put
analysis, annotations and findings in `../notes/` (or a separate document) and
reference file paths + token/RVA comments instead.

## Layout

```
decompiled/
  README.md              this file
  manifest.json          provenance: source hashes, tool versions, regeneration command
  v3.0.1-en/             one directory per game version / locale
    Assembly-CSharp/             game logic (2,370 files)
    Assembly-CSharp-firstpass/   Sparx framework, ENet/replication (2,007 files)
    crypto/                      BouncyCastle TLS provider (449 files)
    UnityEngine.Networking/      Unity UNET references (75 files)
```

Version directories make it possible to add `v2.1.4-en/` (or other locales)
later without mixing sources.

## Regeneration

```powershell
python tools/decompile.py
```

The script extracts the APK into the ignored `working/` scratch directory,
locates `dnSpy.Console` (see `--help`), decompiles the four assemblies above,
and rewrites `manifest.json`. It needs the .NET runtime and the dnSpy archive
(the copy in `dump/tools/dnSpy-net-win64.zip` is used if present; `dump/` is
git-ignored).

Equivalent manual command:

```powershell
dotnet <dnSpy.Console.dll> --no-sln --no-resources `
  --asm-path working/apk/assets/bin/Data/Managed `
  -o decompiled/v3.0.1-en `
  working/apk/assets/bin/Data/Managed/Assembly-CSharp.dll `
  working/apk/assets/bin/Data/Managed/Assembly-CSharp-firstpass.dll `
  working/apk/assets/bin/Data/Managed/crypto.dll `
  working/apk/assets/bin/Data/Managed/UnityEngine.Networking.dll
```

## Orientation: network-related entry points

Useful starting points for the emulator work (paths are relative to
`v3.0.1-en/`):

| Concern | File |
| --- | --- |
| Endpoint / server selection | `Assembly-CSharp/ServerController.cs`, `ServerAddress.cs`, `ServerConstants.cs` |
| Sparx bootstrap, API key, auth config | `Assembly-CSharp/GameStateStart.cs` (`InitializeSparx`) |
| API discovery (`/public/api/...`) | `Assembly-CSharp/GameEngine.cs` (`CheckApiRequest`) |
| HTTP signing, queue, response envelope | `Assembly-CSharp-firstpass/EB/Sparx/HttpEndPoint.cs`, `Request.cs`, `Response.cs` |
| Login flow | `Assembly-CSharp-firstpass/EB/Sparx/LoginAPI.cs`, `LoginManager.cs` |
| Real-time transport (ENet UDP) | `Assembly-CSharp-firstpass/EB/Sparx/NetworkENet.cs`, `Network.cs` |
| Packet framing / HMAC helpers | `Assembly-CSharp-firstpass/EB/Buffer.cs`, `Hmac.cs`, `Crypto.cs`, `Encoding.cs`, `QueryString.cs` |
| Master server / game servers | `Assembly-CSharp-firstpass/EB/Sparx/MasterServer.cs`, `GameManager.cs` |

See `manifest.json` for exact input hashes.
