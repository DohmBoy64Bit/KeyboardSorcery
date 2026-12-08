# KeyboardSorcery

KeyboardSorcery is a ThunderScript mod for Blade & Sorcery that maps the game's
virtual head and hands to a keyboard and mouse. It is intended for playing or
testing the game without a VR headset.

**Status:** early proof of concept, verified against Blade & Sorcery 1.4.1.42042
on 2026-12-08. There is no packaged release or license yet, and no support
channel is configured.

## Compatibility

- Blade & Sorcery 1.4.1.42042 (Steam app 629730), Windows Steam build.
- Uses the game's Mono `ThunderRoad.dll`.
- Launch the game with `-vrmode none` to select the game's no-XR fallback.
- Other game versions, platforms, and VR configurations are untested.

## Requirements

- Blade & Sorcery 1.4.1.42042 installed.
- Windows, matching the tested build.
- .NET SDK with .NET Framework 4.7.2 reference assemblies, if building from source.
- Write access to the game's `BladeAndSorcery_Data/StreamingAssets/Mods` folder.

## Installation

### Build from source

From the repository root:

```powershell
dotnet build .\KeyboardSorcery\KeyboardSorcery.csproj -c Release
```

The project references DLLs from the game's `Managed` folder. If the game is
installed outside the default Steam path, set `GameManaged`:

```powershell
dotnet build .\KeyboardSorcery\KeyboardSorcery.csproj -c Release -p:GameManaged="D:\Steam\steamapps\common\Blade & Sorcery\BladeAndSorcery_Data\Managed"
```

### Install the mod

Close the game. Copy the build output and manifest into:

```text
<Game>\BladeAndSorcery_Data\StreamingAssets\Mods\KeyboardSorcery\
  KeyboardSorcery.dll
  manifest.json
  bindings.example.json
```

`bindings.example.json` is optional at runtime, but it documents the default
bindings. Copy it to `bindings.json` in the same folder if you want the
mod-folder config to take precedence.

Start the game with `-vrmode none`.

To confirm the mod loaded, open
`%USERPROFILE%\AppData\LocalLow\Warpfrog\BladeAndSorcery\Player.log` and look for:

```text
No XR loader could be initialized!
[ModManager][ThunderScript][KeyboardSorcery] Loaded ThunderScript: KeyboardSorcery.KeyboardSorceryMod
```

If the second line is missing, check the folder layout and `manifest.json`.

## Controls

Defaults are shown. All bindings can be changed in `bindings.json`.

### Movement and view

| Input | Action |
| --- | --- |
| `W` `A` `S` `D` | Move |
| `Q` / `E` | Turn left / right |
| Mouse | Head look when no hand button is held |
| `Shift` | Sprint |
| Mouse wheel while holding a hand button | Hand depth |

### Hands and actions

| Input | Action |
| --- | --- |
| Hold `LMB` / `RMB` + mouse | Move left / right hand |
| `Shift` + held mouse button + mouse | Rotate that hand |
| `1` / `2` | Left / right trigger: use, cast, telekinesis pull, pinch |
| `3` / `4` | Left / right grip: grab, telekinesis catch, release |
| Hold `Z` / `C` | Left X / right A: spell wheel, alternate use, telekinesis repel |
| `X` / `V` | Left Y / right B: `UsePower` |
| `G` | Kick |

### Interface

| Input | Action |
| --- | --- |
| `Tab` | Player menu; the cursor appears |
| `H` | Toggle cursor lock and visibility |
| `F10` | Reload `bindings.json` |
| `F` | Jump |
| `Left Ctrl` | Crouch toggle |
| Hold `Left Alt` | Chain modifier |

`Shift` is both sprint and the hand-rotation modifier by default. While a hand
button is held, `Shift` rotates that hand; otherwise it sprints.

### Chain modifier

Hold `Left Alt` while pressing a face button:

- `Z` or `C` primary: on the locomotion-controller side, take a screenshot; on
  the other side, toggle external-view lock. With the default left locomotion
  side, `Z` takes a screenshot and `C` toggles external-view lock.
- `X` or `V` secondary: toggle external view instead of using the hand power.

Spell selection and `UsePower` are suppressed while the chain modifier is held.
The primary split follows the game's locomotion-controller side.

## Examples

### Cast a spell

1. Hold `Z` (left) or `C` (right) to open that hand's spell wheel.
2. Keep it held and move the matching hand with `LMB` or `RMB` plus the mouse.
3. Release `Z`/`C` to load the highlighted spell.
4. Aim the hand: hold its mouse button and move the mouse. `Shift` + mouse
   rotates the hand, the wheel changes depth, and `Q`/`E` turn.
5. Hold `1` (left) or `2` (right) to charge. Release to cast. Channeled spells
   such as lightning remain active while the trigger is held.

### Pull and push with telekinesis

1. Aim the hand at the object with the matching mouse button.
2. Press `3` (left) or `4` (right) to catch it with telekinesis.
3. While it is caught:
   - Hold `1`/`2` to pull it toward the hand.
   - Hold `Z`/`C` to push or repel it. This does not open the spell wheel while
     a telekinesis object is caught.
   - Move the hand to move the object; `Q`/`E` turn.
4. Release `3`/`4` to release or throw it.

If the grip grabs the object physically instead of catching it with telekinesis,
move the hand closer or check that the intended object is being aimed at.

### Bring a weapon into your hand

The trigger pulls a telekinetically caught weapon, but it does not grab by
itself.

1. Aim the hand at the weapon: hold `RMB` for the right hand or `LMB` for the
   left. Move the mouse, and use `Q`/`E` to turn.
2. Hold `4` (right) or `3` (left) to catch the weapon with telekinesis. Keep
   holding it.
3. While still holding grip, hold `2` (right) or `1` (left) to pull it toward
   the hand.
4. When it touches the hand, the game transfers it to a normal grip. Keep the
   grip key held.
5. Release `4`/`3` to drop or throw it.

If it does not transfer, keep pulling until the weapon touches the hand. If that
still fails, release the grip key, move the hand onto the weapon, and press it
again to grab physically.

A weapon already within reach can be grabbed directly with `4`/`3`. If a spell
is equipped, the trigger may cast it instead of pulling; use the other hand or
an empty hand.

### Pinch interaction

Some interactables and hand states accept a pinch input separately from the
normal grip. The trigger sets the same `pinchPressed` state that the VR input
uses.

1. Aim the matching hand at the object or surface.
2. Hold `1` (left) or `2` (right) trigger to pinch.
3. Release the trigger to clear the pinch.

Use `3`/`4` for normal grabbing. Pinch is for objects or states that specifically
accept a pinch, such as configured latches and some climb handling.

### Kick

1. Move within kicking range of the target.
2. Hold `G` to kick.
3. Release `G` to stop the kick.

Kick uses the game's foot kick path, the same action as a VR stick click.

### Chain modifier actions

Hold `Left Alt` while pressing a face button. With the default left locomotion
side:

- **Screenshot:** hold `Left Alt`, press `Z`.
- **External-view lock:** hold `Left Alt`, press `C`.
- **Toggle external view:** hold `Left Alt`, press `X` or `V`.

External-view actions require external view to be enabled in the game options.
Spell selection, casting, and `UsePower` are suppressed while `Left Alt` is held.

## Configuration

### Bindings

The mod reads `bindings.json` from the first location that exists:

1. `<Game>\BladeAndSorcery_Data\StreamingAssets\Mods\KeyboardSorcery\bindings.json`
   is an optional mod-folder override. The mod reads it and never writes to it.
2. `%USERPROFILE%\AppData\LocalLow\Warpfrog\BladeAndSorcery\KeyboardSorcery\bindings.json`
   is the default live config. The mod creates it with defaults if missing.

The repository includes [bindings.example.json](./KeyboardSorcery/bindings.example.json).
Copy it to `bindings.json` in the mod folder for a self-contained config.

Edit the active file and press `F10` in game to reload it. `F10` re-runs the
search order, so adding a mod-folder config takes effect immediately.

The default file:

```json
{
  "MoveForward": "W",
  "MoveBackward": "S",
  "MoveLeft": "A",
  "MoveRight": "D",
  "TurnLeft": "Q",
  "TurnRight": "E",
  "Jump": "F",
  "Kick": "G",
  "Crouch": "LeftCtrl",
  "Sprint": "LeftShift",
  "HandRotateModifier": "LeftShift",
  "Menu": "Tab",
  "ReloadBindings": "F10",
  "ToggleCursor": "H",
  "ChainModifier": "LeftAlt",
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

Keyboard values are Input System `Key` names such as `W`, `Tab`, `LeftCtrl`,
`LeftShift`, and `Digit1`. Short aliases are accepted: `0`-`9` map to
`Digit0`-`Digit9`; `Ctrl`, `Shift`, `Alt`, `Esc`, and `Spacebar` are also
recognized. Hand buttons use `LeftMouse`, `RightMouse`, `MiddleMouse`, or
`None`; `LMB`, `RMB`, and `MMB` also work.

Unknown values log a warning and fall back to that binding's default.

### ModOptions

Both options are in the in-game mods menu under **KeyboardSorcery**.

| Option | Default | Effect |
| --- | --- | --- |
| Turn Speed | 90°/s | Q/E turn speed; range 30-360°/s |
| Debug Logging | Off | Writes `[KeyboardSorcery]` info lines to `Player.log`; warnings and errors always log |

### Game key conflicts

The game handles two keys directly, so the mod avoids them by default:

- The game's Spectator component reads `Space` directly and toggles pause, even outside spectator mode. Jump defaults to `F`.
- `F5` opens the game's debug panel. Binding reload defaults to `F10`.

`Tab` opens the player menu and releases the cursor. `H` toggles cursor lock.

## Troubleshooting

- **No movement or look:** confirm the game was started with `-vrmode none` and
  that `Player.log` contains the two lines from Installation.
- **Jump pauses the game:** if you rebound `Jump` to `Space`, the game also
  pauses. Use `F` or another key. The mod logs a warning when Jump is set to
  Space.
- **Cursor is stuck or invisible:** press `H`. The cursor is shown while the
  player menu or pause screen is open.
- **Bindings are ignored:** the mod-folder `bindings.json` takes precedence over
  the AppData file. Check which file exists, then press `F10`.
- **Unknown key warnings:** check `Player.log`; the affected binding falls back
  to its default.

### Uninstall

Delete the `KeyboardSorcery` folder from
`BladeAndSorcery_Data/StreamingAssets/Mods/`.

Optionally delete
`%USERPROFILE%\AppData\LocalLow\Warpfrog\BladeAndSorcery\KeyboardSorcery\bindings.json`.

## Development

The mod replaces `PlayerControl.input` with `KSInput`, an `InputGamepad`
subclass. `KSInput.Update` writes `Player.local.GetHand(side).grip.transform`
and rotates `Player.local.head.transform`, then calls the game's `Use`, `Grip`,
`Cast`, `TelekinesisPull`, `SpellSelection`, and related input methods. It uses
the game's no-XR fallback; no VR runtime or injected tracking driver is
required.

The game's own non-VR gamepad mode uses the same grip and head transform path.

### Source layout

| Path | Purpose |
| --- | --- |
| `KeyboardSorcery/KeyboardSorceryMod.cs` | ThunderScript entry point |
| `KeyboardSorcery/KSInput.cs` | Per-frame input and hand/head pose |
| `KeyboardSorcery/Bindings.cs` | JSON binding loader |
| `KeyboardSorcery/ModOptions.cs` | In-game ModOptions |
| `KeyboardSorcery/KSLog.cs` | Toggleable logging |
| `KeyboardSorcery/bindings.example.json` | Default binding template |
| `KeyboardSorcery/manifest.json` | Mod manifest |

### Build notes

- The project targets .NET Framework 4.7.2 and references the game's Managed
  assemblies.
- `manifest.json` `GameVersion` must equal the game's `minModVersion`
  (`1.0.0.0` in the tested build), not the game build number.
- No automated tests are included.

## Known limitations

- Only Blade & Sorcery 1.4.1.42042 has been tested. Other versions may change
  the input or hand-pose APIs.
- Menus and UI interaction are minimally handled and not fully tested.
- Hand targets are set directly each frame. The physical hand can drift or clip
  when the virtual grip intersects level geometry.
- Debug logging is off by default. Enable it in ModOptions to write hand-pose and
  button-state lines.
- This is a proof of concept, not a complete non-VR conversion of the game.

## Support

This repository has no issue tracker or support channel configured.

## License

No license file is included in this repository. Do not assume permission to use,
modify, or redistribute the code.

Blade & Sorcery and ThunderRoad are the property of WarpFrog. This is an
unofficial mod and is not affiliated with or endorsed by WarpFrog.

No third-party code or assets are included in the tracked repository. The NoVR
mod was consulted as prior art during development; its code is not part of this
project.
