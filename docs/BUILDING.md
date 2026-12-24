# Building NodeLock

The Windows build uses Python 3.11+, .NET SDK 10, KSA 2026.12.16.6121 and StarMap 0.5.4. The StarMap directory must contain `StarMap.API.dll` and `0Harmony.dll`.

```powershell
python tools/build.py --game-dir "C:/path/to/KSA" --loader-dir "C:/path/to/StarMap"
python tools/package_release.py
```

The build runs the selection, state, rotation and native editor probes. The packager writes `release/0.1.5/NodeLock-0.1.5.zip` and `release/0.1.5/SHA256SUMS.txt`.

To check the bundled XML patches against the game's content merger:

```powershell
dotnet run --project tools/VerifyContent -p:GameDir="C:/path/to/KSA" -- "C:/path/to/KSA" "C:/path/to/PurrlineTessera" content/TankBayCompat.xml
```

The runtime checks the supported KSA.dll hash before applying Harmony patches. Supporting another game build requires reviewing the editor bindings and updating this check. Game and loader binaries are not included in the repository or release.

## Compatibility sweep from 6067 to 6121

The Windows `KSA.dll` has SHA-256 `66C4BF2F5B3CF269A9082D8B8F33150570179A27F31B8B7E7C1A4CAF25EEF238` and MVID `b549c9a1-7c1b-41cf-9d40-38b597298655`. The bundled notes declare 6067 to 6121, with individual entries numbered 6068 through 6117. The comparison used the editor code from both builds and the installed 6121 assembly and Core content.

| Area | Comparison and Windows headless checks |
| --- | --- |
| Input and recovery | The GLFW key queue, game key and focus handlers, kFS typing guard and editor key handling retain their behavior. The probe checked modified Tab, typing, release ownership across reset, and stale preview and gesture guards. |
| Hover and display | Camera projection, viewport coordinates, connector ring drawing and mesh lookup retain their behavior. The new sequence highlight colors affect part tinting. Check ring visibility alongside these highlights in the editor. The offset and scaled viewport probe passed. |
| Placement | The decompiled VehicleEditor and EditorSnapMath match 6067. Connector compatibility and traversal are unchanged. All fourteen hooks installed and unloaded. Native seating, source selection, battery rotation, symmetry settings and ghost transform checks passed. |
| Bay patches | The native merger passed for both batteries, both stock RCS spheres and all four PurrlineTessera 1.1.3 spheres. The stock-only run produced no errors or phantom Tessera parts. |

## Historical compatibility sweep from 5949 to 6067

The inspected Windows `KSA.dll` has SHA-256 `1580B79945F28ABDCDBFAACA8124C3CC605CEF62E7CE9F36E98CBD6FA621568B` and MVID `48996a0c-d26d-4611-901c-e061b9089e29`. The bundled release notes cover 5949 through 6067. The following checks used the 5949 and 6067 editor decompilations and the installed 6067 assembly and Core content.

| Area | Change and evidence |
| --- | --- |
| Input | The GLFW callback still queues one ImGui key event before forwarding to the game. KSA now checks whether the kFS widget owns typing. NodeLock checks the same flag before claiming Tab. A headless native ImGui test exercised both edges of Tab in the widget's one-frame grace period with ordinary capture flags clear. Regression checks also cover modified Tab through the editor guard and release of a claimed Tab after placement resets. |
| Hover and feedback | KSA can display a viewport image at a different size from its render target. Hit testing, foreground clipping and error centering now use the camera's screen dimensions, which also drive connector projection. The probe checked the hit boundaries of an offset viewport at twice its render size. |
| Placement | The native snap resolver, stack seat, connector compatibility, symmetry ghost calculation, preview and commit methods retain their behavior. The grabbed-root update now marks static mass dirty. All fourteen hooks installed and unloaded. The seat, directional rotation, ghost transform and stale-gesture probes passed. |
| Bay patches | The 6067 content merger passed for both batteries, both stock RCS spheres and the four Tessera 1.1.2 sphere variants. A stock-only merge produced zero Tessera parts and zero errors. |

## Windows editor testing on 6121

The tester reported a successful editor session with NodeLock 0.1.5 and StarMap 0.5.4 in Borea. The checklist below covers regression testing. Individual results for symmetry inheritance, undo and save/reload remain unconfirmed.

With a copy of a craft, lock a small or medium radial battery to an angled bay node. Press Q/E and Shift+Q/E in both directions. The battery should turn in place with its back flush, and clicking should attach it in the previewed orientation. The 0.1.5 headless regression uses both stock battery definitions, the 6121 editor key handler and the resulting stack target.

Try W/A/S/D on a part with multiple connectors and a missing side. Check the yellow and cyan markers with MASS and Engineering visible and after resizing. Trigger an error and time its centered 2.5-second display. Test Tab and modified Tab while typing in kFS, then hold a click across focus loss and confirm placement requires a fresh gesture.

Place two parents with native symmetry and attach a child with inheritance enabled. Inspect each copy's connector pair, undo the placement, redo it and save/reload. Linux and macOS remain unverified.
