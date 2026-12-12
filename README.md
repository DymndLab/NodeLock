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

[Download NodeLock 0.1.4 for KSA 6067](release/0.1.4/NodeLock-0.1.4.zip) · [Download 0.1.1 for KSA 5949](release/0.1.1/NodeLock-0.1.1.zip) · [Published releases](https://github.com/DymndLab/NodeLock/releases)

NodeLock 0.1.4 targets **KSA 2026.12.7.6067** and **StarMap 0.5.4+**. Windows headless tests passed with StarMap 0.5.4. Tab locking, tank rotation and placement were demonstrated in the Windows editor. Live symmetry inheritance and save/reload checks remain pending. Linux and macOS are unverified.

Close KSA, extract the `NodeLock` folder into your active profile's `mods` folder, enable it in the mod manifest/manager, and launch with StarMap. In Borea, use the selected instance's mods folder. Load NodeLock after Core and after PurrlineTessera if installed. Disable the former standalone battery and tank bay patches before enabling the bundle.

## Bay compatibility

Included connector adjustments let small and medium radial batteries, the two stock spherical RCS tanks, and the optional Tessera spherical propellant tank attach to smaller bay nodes. PurrlineTessera is optional and is not included.

[Build instructions](docs/BUILDING.md) · [Report an issue](https://github.com/DymndLab/NodeLock/issues) · [MIT license](LICENSE)
