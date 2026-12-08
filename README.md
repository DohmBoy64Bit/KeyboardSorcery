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
  bindings.example.json
```

`bindings.example.json` is a template; copy it to `bindings.json` in that
folder if you want the mod-folder config to take precedence.

The manifest `GameVersion` must equal the game's `minModVersion` (currently
`1.0.0.0`), not the build number.

## Bindings

The mod checks these locations in order:

1. `<Game>/BladeAndSorcery_Data/StreamingAssets/Mods/KeyboardSorcery/bindings.json`
   — optional mod-folder override. If present, it is read and never written.
2. `%USERPROFILE%\AppData\LocalLow\Warpfrog\BladeAndSorcery\KeyboardSorcery\bindings.json`
   — default live config; created with defaults if missing.

A `bindings.example.json` ships next to the DLL. Copy it to `bindings.json` in
the mod folder if you want a portable, self-contained config. The mod folder can
be read-only (for example under Program Files), which is why the default live
config lives in user data.

Edit the active file and press `F10` to reload (or relaunch). `F10` re-runs the
search order, so creating a mod-folder `bindings.json` takes effect immediately.
Missing or unknown values fall back to that binding's default and log a warning.

Keyboard values are Input System `Key` names: `W`, `A`, `S`, `D`, `Tab`,
`LeftCtrl`, `LeftShift`, `Digit1`, `F10`, and so on. Short aliases are accepted:
`1`–`9` → `Digit1`–`Digit9`, `Ctrl` → `LeftCtrl`, `Shift`, `Alt`, `Esc`,
`Spacebar`. Hand-control buttons use `LeftMouse`, `RightMouse`, `MiddleMouse`
or `None` (`LMB` / `RMB` / `MMB` also work).

```json
{
  "MoveForward": "W",
  "MoveBackward": "S",
  "MoveLeft": "A",
  "MoveRight": "D",
  "TurnLeft": "Q",
  "TurnRight": "E",
  "Jump": "F",
  "Crouch": "LeftCtrl",
  "Sprint": "LeftShift",
  "HandRotateModifier": "LeftShift",
  "Menu": "Tab",
  "ReloadBindings": "F10",
  "ToggleCursor": "H",
  "LeftTrigger": "Digit1",
  "RightTrigger": "Digit2",
  "LeftGrip": "Digit3",
  "RightGrip": "Digit4",
  "LeftPrimary": "Z",
  "RightPrimary": "C",
  "LeftSecondary": "X",
  "RightSecondary": "V",
  "LeftHandButton": "LeftMouse",
  "RightHandButton": "RightMouse"
}
```

`LeftPrimary`/`RightPrimary` are the VR X/A buttons; `LeftSecondary`/`RightSecondary`
are Y/B. Mouse X turns the head only when no hand button is held; use `Q`/`E` to
turn while positioning a hand. The cursor is locked and hidden during play;
`ToggleCursor` (default `H`) releases it. The cursor is always shown while the
player menu or pause screen is open.

**Do not bind Jump to `Space`.** The game's `Spectator.ManagedUpdate` reads Space
directly and toggles pause, even outside spectator mode, which makes the camera
behave as if it went underground. The default Jump is `F`; the mod logs a warning
if you set it back to Space.

## ModOptions

`Turn Speed` (30–360°/s, default 90) appears in the in-game mods menu under
**KeyboardSorcery**. It controls Q/E keyboard turning and applies live. Key
bindings themselves remain in `bindings.json`.

`Debug Logging` (default **off**) toggles the `[KeyboardSorcery]` info lines in
`Player.log`, including the periodic hand/button state. Warnings and errors are
always logged.

## Controls (defaults; all bindings are configurable)

| Input | Action |
| --- | --- |
| `W A S D` | Move |
| `Q` / `E` | Turn left / right (works while holding a hand button) |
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
| `F10` | Reload `bindings.json` |
| `H` | Toggle cursor lock/hide |
| `F` | Jump |
| `Left Ctrl` | Crouch toggle |

## Examples (default controls)

### Cast a spell

1. Hold `Z` (left hand) or `C` (right hand) to open that hand’s spell wheel.
2. Keep it held and move the matching hand with `LMB` (left) or `RMB` (right)
   plus mouse movement.
3. Release `Z`/`C` to load the highlighted spell into that hand.
4. Aim the hand: hold its mouse button and move the mouse; `Shift` + mouse
   rotates the hand, the wheel changes depth, and `Q`/`E` turn.
5. Hold `1` (left) or `2` (right) trigger to charge. **Release to cast.**
   Channeled spells such as lightning stay active while the trigger is held.

### Telekinesis — pull and push

1. Aim the hand at the object with `LMB`/`RMB` + mouse.
2. Press `3` (left) or `4` (right) grip to catch it with telekinesis.
3. While it is caught:
   - Hold `1`/`2` trigger to **pull** it toward the hand.
   - Hold `Z`/`C` primary to **push/repel** it away. While a telekinesis
     object is caught, this button does not open the spell wheel.
   - Move the hand to move the object; `Q`/`E` turn.
4. Release `3`/`4` to release or throw it.

If grip grabs the object physically instead of catching it with telekinesis,
move the hand closer or make sure the object is the one being aimed at.

## Known limitations

- Debug logging is off by default; enable it in ModOptions to write both hand
  grip positions and use/grip/cast/alternate/pinch button states. Finger curl
  values are not logged.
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
