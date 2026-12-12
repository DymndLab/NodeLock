# Building NodeLock

The Windows build uses Python 3.11+, .NET SDK 10, KSA 2026.12.7.6067 and StarMap 0.5.4. The StarMap directory must contain `StarMap.API.dll` and `0Harmony.dll`.

```powershell
python tools/build.py --game-dir "C:/path/to/KSA" --loader-dir "C:/path/to/StarMap"
python tools/package_release.py
```

The build runs the selection, state, rotation and native editor probes. The packager writes `release/0.1.4/NodeLock-0.1.4.zip` and `release/0.1.4/SHA256SUMS.txt`.

To check the bundled XML patches against the game's content merger:

```powershell
dotnet run --project tools/VerifyContent -p:GameDir="C:/path/to/KSA" -- "C:/path/to/KSA" "C:/path/to/PurrlineTessera" content/TankBayCompat.xml
```

The runtime checks the supported KSA.dll hash before applying Harmony patches. Supporting another game build requires reviewing the editor bindings and updating this check. Game and loader binaries are not included in the repository or release.

## Compatibility sweep from 5949 to 6067

The inspected Windows `KSA.dll` has SHA-256 `1580B79945F28ABDCDBFAACA8124C3CC605CEF62E7CE9F36E98CBD6FA621568B` and MVID `48996a0c-d26d-4611-901c-e061b9089e29`. The bundled release notes cover 5949 through 6067. The following checks used the 5949 and 6067 editor decompilations and the installed 6067 assembly and Core content.

| Area | Change and evidence |
| --- | --- |
| Input | The GLFW callback still queues one ImGui key event before forwarding to the game. KSA now checks whether the kFS widget owns typing. NodeLock checks the same flag before claiming Tab. A headless native ImGui test exercised both edges of Tab in the widget's one-frame grace period with ordinary capture flags clear. Regression checks also cover modified Tab through the editor guard and release of a claimed Tab after placement resets. |
| Hover and feedback | KSA can display a viewport image at a different size from its render target. Hit testing, foreground clipping and error centering now use the camera's screen dimensions, which also drive connector projection. The probe checked the hit boundaries of an offset viewport at twice its render size. |
| Placement | The native snap resolver, stack seat, connector compatibility, symmetry ghost calculation, preview and commit methods retain their behavior. The grabbed-root update now marks static mass dirty. All fourteen hooks installed and unloaded. The seat, directional rotation, ghost transform and stale-gesture probes passed. |
| Bay patches | The 6067 content merger passed for both batteries, both stock RCS spheres and the four Tessera 1.1.2 sphere variants. A stock-only merge produced zero Tessera parts and zero errors. |

### Pending editor checks on Windows

With a copy of a craft, lock a small or medium radial battery to an angled bay node. Press Q/E and Shift+Q/E in both directions. The battery should turn in place with its back flush, and clicking should attach it in the previewed orientation. The 0.1.4 headless regression uses both stock battery definitions, the 6067 editor key handler and the resulting stack target.

Try W/A/S/D on a part with multiple connectors and a missing side. Check the yellow and cyan markers with MASS and Engineering visible and after resizing. Trigger an error and time its centered 2.5-second display. Test Tab and modified Tab while typing in kFS, then hold a click across focus loss and confirm placement requires a fresh gesture.

Place two parents with native symmetry and attach a child with inheritance enabled. Inspect each copy's connector pair, undo the placement, redo it and save/reload. The earlier positive Windows editor report applies to build 5949. Live 6067 results and Linux/macOS validation are pending.
