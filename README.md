# KeyboardSorcery

Proof-of-concept ThunderScript mod that replaces Blade & Sorcery's input system
and drives the game's own non-VR head/hand pose path from keyboard and mouse.

## Status — working checkpoint (2026-12-08)

Verified in the installed game (Blade & Sorcery 1.4.1.42042, Steam app 629730,
buildid 27125791):

- The mod loads from `BladeAndSorcery_Data/StreamingAssets/Mods/KeyboardSorcery/`.
- `PlayerControl.input` is replaced with `KeyboardSorcery.KSInput`.
- `PlayerControl.loader = Loader.None`, `controller = Keyboard`,
  `vrEnabled = false`, `userPresence = false`.
- `KSInput.Update` runs every frame in-game and is logged from `Player.log`.
- Right-hand mouse control verified from the log: with the head stationary, the
  right `PlayerHand.grip` moved about 0.24 m after a synthetic RMB drag.

Pending manual test: full WASD/look/grab/trigger set, left hand, UI.

## Target

- Blade & Sorcery 1.4.1.42042 (Unity Mono, ThunderRoad.dll).
- Launch with `-vrmode none` to force the game's no-XR fallback
  (`No XR loader could be initialized!` → `Using keyboard & mouse input system`).

## Build

```powershell
dotnet build .\KeyboardSorcery\KeyboardSorcery.csproj -c Release
```

`GameManaged` defaults to the Steam install path; override it for another install:

```powershell
dotnet build .\KeyboardSorcery\KeyboardSorcery.csproj -c Release -p:GameManaged="D:\Steam\steamapps\common\Blade & Sorcery\BladeAndSorcery_Data\Managed"
```

## Install

Copy the built DLL and manifest to:

```
<Game>/BladeAndSorcery_Data/StreamingAssets/Mods/KeyboardSorcery/
  KeyboardSorcery.dll
  manifest.json
```

The manifest `GameVersion` must equal the game's `minModVersion` (currently
`1.0.0.0`), not the build number.

## Controls (current proof build)

| Input | Action |
| --- | --- |
| `W A S D` | Move |
| Mouse (no buttons) | Head look |
| Hold `RMB` + mouse | Move right hand |
| Hold `LMB` + mouse | Move left hand |
| `Shift` + held mouse button + mouse | Rotate that hand |
| Wheel while holding a mouse button | Hand depth |
| `1` / `2` | Left / right trigger |
| `3` / `4` | Left / right grip |
| `Z` | Left X: spell selection + alternate use + telekinesis repel (hold) |
| `C` | Right A: spell selection + alternate use + telekinesis repel (hold) |
| `X` | Left Y: `UsePower` |
| `V` | Right B: `UsePower` |
| `Tab` | Menu button: toggle player menu (mouse becomes cursor) |
| `Space` | Jump |
| `Left Ctrl` | Crouch toggle |

## Known limitations

- Cursor is not locked or hidden yet; at a screen edge, relative mouse movement
  stops registering.
- Left-hand pose and button state are not logged yet; only the right grip is.
- UI/menu interaction in no-VR mode is untested.
- Hand targets are teleported each frame, which can cause physics drift when the
  virtual grip intersects the world.

## Design route (proven from the shipped binary)

`PlayerControl.input` is a public static `InputBase`; `PlayerControl.ManagedUpdate`
calls `input.Update()` every frame. `InputGamepad.UpdateHand` already writes
`Player.local.GetHand(side).grip.transform` from the head pose in the game's own
non-VR gamepad mode, and `InputGamepad.Look` rotates `Player.local.head.transform`.
KeyboardSorcery reuses that path instead of the NoVR-style transform reparenting
hack.

ReversePort proof case: `can-keyboardsorcery-drive-blade-sorcery`
(`%USERPROFILE%\.reverseport\cases\can-keyboardsorcery-drive-blade-sorcery\REPORT.md`).

## Third-party reference

`References/NoVR` is local decompiled prior art used only for research. It is
excluded from git because its published permissions restrict forks and
AI-assisted modifications.
