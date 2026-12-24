# NodeLock

<img src="art/icon.png" width="256" alt="NodeLock">

Lock an attachment node in Kitten Space Agency's vehicle editor and keep your part seated there while you rotate it.

## Controls

1. Pick up a part and hover near an attachment node. Its ring turns yellow.
2. Tap **Tab** to lock the node.
3. Press **Q/E** to spin around the locked node. A radial battery keeps its back flush with the mount. Use **W/A/S/D** to turn the part toward another compatible connector. Missing sides are skipped, or the previous orientation is restored. Ordinary turns use 90-degree steps and require an aligned connector. Hold **Shift** for 5-degree adjustments, including deliberate tilts.
4. Click to attach, or tap **Tab** again to unlock.

Yellow marks the destination node; cyan marks the carried part's connector. If a change of context clears the lock, tap Tab to resume placement.

## Installation

[Download NodeLock 0.1.5 for KSA 6121](release/0.1.5/NodeLock-0.1.5.zip) · [0.1.4 for KSA 6067](release/0.1.4/NodeLock-0.1.4.zip) · [0.1.1 for KSA 5949](release/0.1.1/NodeLock-0.1.1.zip) · [Published releases](https://github.com/DymndLab/NodeLock/releases)

NodeLock 0.1.5 targets **KSA 2026.12.16.6121** and **StarMap 0.5.4+**. Choose the download that matches your game build. NodeLock disables its editor hooks if the game DLL differs from the inspected version. Windows headless checks and an in-game editor smoke test passed with StarMap 0.5.4. Symmetry inheritance and save/reload remain unconfirmed. Linux and macOS are unverified.

Close KSA, extract the `NodeLock` folder into your active profile's `mods` folder, enable it in the mod manifest/manager, and launch with StarMap. In Borea, use the selected instance's mods folder. Load NodeLock after Core and after PurrlineTessera if installed. Disable the former standalone battery and tank bay patches before enabling the bundle.

## Bay compatibility

Included connector adjustments let small and medium radial batteries, the two stock spherical RCS tanks, and the optional Tessera spherical propellant tank attach to smaller bay nodes. PurrlineTessera is optional and is not included.

[Build instructions](docs/BUILDING.md) · [Report an issue](https://github.com/DymndLab/NodeLock/issues) · [MIT license](LICENSE)
