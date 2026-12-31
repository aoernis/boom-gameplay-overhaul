# BOOM - Gameplay Overhaul

A Timberborn mod. While it is enabled, starting or loading a settlement launches a classic 1993-style
shooter instead. That is the whole mod.

Timberborn's main menu stays open underneath: no settlement is loaded and no Timberborn save is
touched. Quit from the BOOM menu (Escape, Quit Game, Y) to get back to it. Disable the mod to play
Timberborn again.

## Controls

| Action | Keys |
|---|---|
| Move | WASD (physical position, so ZQSD on AZERTY) or arrows |
| Fire | Left click or Ctrl |
| Open / use | E, Space or right click |
| Weapons | 1 to 7 |
| Menu | Escape |

There is no music. BOOM keeps its settings and saves in `Documents/Timberborn/Boom`.

## Building

Requires the .NET SDK. Copy the assemblies from Timberborn's `Managed` folder, plus `0Harmony.dll`
from the Harmony mod, into `~/.timberborn-refs/1.1/`, then run `./build.sh`. The `mod/` folder is the
installable mod: copy or link it into `Documents/Timberborn/Mods/`.

## Credits and licenses

- **BOOM** is free software under the GNU GPL, version 2 or later. See `LICENSE`.
- **Engine:** [managed-doom](https://github.com/sinshu/managed-doom) by Nobuaki Tanaka (GPLv2 or
  later), itself based on the source code released by id Software. The copy in `vendor/` is commit
  `9365696eb44326a3aab72c4bab217f7db8a87c96`, unmodified; its tests and screenshots are left out.
  `src/UnitySound.cs` and `src/UnityUserInput.cs` are derived from it.
- **Game data:** [Freedoom: Phase 1](https://freedoom.github.io/) 0.13.0 (BSD). See `mod/Licenses/`.

Not affiliated with or endorsed by Mechanistry, id Software, Bethesda or the Freedoom project.
