# Stream Deck Bridge for Kerbal Space Program

A mod for **Kerbal Space Program 1** that sends live flight data to a local WebSocket server and accepts commands from it. It is the game-side half of the **Flight Program** plugin for Elgato Stream Deck (Stream Deck + and 15-key models), which turns the data into keys and dials: altitude, speed, fuel, staging, SAS modes, maneuver nodes, action groups, science and more.

Looking for Kerbal Space Program 2? See [ksp2_streamdeck](https://github.com/exesiis/ksp2_streamdeck).

Any other WebSocket client can use it too: the protocol is described in [PROTOCOL.md](PROTOCOL.md).

```
KSP + this mod  <-- JSON over WebSocket, 127.0.0.1 -->  Flight Program (Stream Deck plugin)
```

> Unofficial. Not affiliated with, endorsed by or sponsored by Squad, Intercept Games, Take-Two Interactive or Elgato.

## Download

**[Download the latest version](https://github.com/exesiis/ksp_streamdeck/releases/latest)** (the `ksp_streamdeck-x.y.z.zip` file, under *Assets*), then follow [Installation](#installation).

## Requirements

- Kerbal Space Program **1.12.5** (the version it was tested with), Windows
- To use a Stream Deck: the Stream Deck app (7.1 or later) and the **Flight Program** plugin **0.4.0 or later**, from the Elgato Marketplace

No other mod is needed.

## Installation

1. Close the game.
2. Extract the zip and copy the `ksp_streamdeck` folder into the game's `GameData` folder.
3. Start the game and fly a vessel.

No port setting is needed: the mod and the plugin find each other on their own.

To check that the mod is running, `KSP.log` (in the game folder) should contain:

```
[ksp_streamdeck] serveur WebSocket sur ws://127.0.0.1:8765
```

(The log messages are in French.)

## What differs from KSP2

- The **Research Inventory** key runs the science experiments of the vessel. It lights up when results are on board. Hold it for 3 seconds to reset the experiments (their results are **discarded**).
- **Mission Tracker** opens the contracts window (career mode).
- There are no Up / Down / North / South SAS directions: the keys keep Normal, Anti-normal and Radial.
- KSP has fewer time warp levels.
- Keys for features your career has not unlocked yet are dimmed or do nothing.

## Troubleshooting

| Symptom | What to check |
|---|---|
| No `ksp_streamdeck` line in `KSP.log` | The mod is not loaded. Check that `GameData\ksp_streamdeck\Ksp1StreamDeck.dll` exists. |
| `port ... indisponible` (port unavailable) | Normal if another program holds that port: the mod takes the next one. |
| A value stays at `0` or is wrong | Look for `lecture '...' impossible` in `KSP.log`. |
| A key does nothing | Look for the command and its refusal in `KSP.log`. |

## Building from source

Requirements: the .NET 8 SDK and a game installation.

```
powershell -ExecutionPolicy Bypass -File deploy.ps1
```

The script builds the mod against your game installation and copies it to `GameData\ksp_streamdeck\`. It looks for the game in your Steam libraries; for another location, use `-GameDir "C:\path\to\the\game"`.

## Security

- The server listens on `127.0.0.1` only and refuses any request carrying an `Origin` header, so a web page open in a browser cannot send commands to it.
- Only whitelisted commands are executed.

## License

[MIT](LICENSE). Contributions and issues are welcome.
