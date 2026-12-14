# Protocol: KSP mod <-> Stream Deck plugin

Local WebSocket: `ws://127.0.0.1:<port>` (the mod is the server). The mod takes the first free port between **8765 and 8774**, then asks Windows for a free port. It writes the open port to `%LOCALAPPDATA%\ksp_streamdeck\port.txt` (deleted when the game closes). Messages are JSON. The protocol is the one of [ksp2_streamdeck](https://github.com/exesiis/ksp2_streamdeck), with the differences below.

## Mod -> client (10 Hz)

```json
{"type":"telemetry","data":{
  "game":"ksp1","vessel":"Jeb 1","situation":"Orbiting",
  "altitude":194000,"altitudeSurface":193600,"altitudeSeaLevel":194000,"altitudeMode":"orbit","onPad":false,"paused":false,
  "speedSurface":1870.2,"speedOrbital":2101.7,"speed":2101.7,"speedMode":"orbit","heading":88.8,"stageCount":2,"stageReady":true,
  "apoapsis":194364,"periapsis":184206,"timeToApoapsis":25,"timeToPeriapsis":1197,
  "deltaV":4836,"fuelPct":0.45,"fuel":12.4,"fuelMax":27.6,"throttle":0,"ec":1041,"ecMax":1050,"mp":0.26,"mpMax":0.52,
  "sas":true,"sasMode":"Prograde","sasAvailable":"StabilityAssist,Prograde","rcs":false,"gear":false,"lights":false,
  "timeWarp":1,"timeWarpIndex":0,"timeWarpLevels":8,"timeWarpMax":4,
  "hasTarget":false,"view":"flight","groups":"1,3","apps":"research","appsAvailable":"research,resources",
  "hasNode":false,"nodeTime":0,"nodeDv":0
}}
```

`data` is `null` outside flight. Altitudes are in m, speeds in m/s, times in s, fuel and monopropellant in tonnes. `apoapsis` and `periapsis` are `null` on the ground.

| Field | Meaning |
|---|---|
| `game` | `"ksp1"` |
| `appsAvailable` | windows or actions that can be used now |
| `apps` | `research`: science results are on board; `missions` (contracts) and `resources`: the window is open |

## Client -> mod

| Message | Effect |
|---|---|
| `{"cmd":"stage"}` / `{"cmd":"launch"}` | Next stage / first stage if the vessel is on the ground |
| `{"cmd":"toggle","name":"rcs|gear|lights"}` | Toggle |
| `{"cmd":"actionGroup","index":1}` | Custom action group 1..10 |
| `{"cmd":"throttle","value":0.5}` or `{"cmd":"throttle","delta":0.05}` | Throttle 0..1 |
| `{"cmd":"sas","mode":"Prograde"}` / `{"cmd":"sas","value":false}` | SAS mode / SAS on or off. Modes: `StabilityAssist`, `Prograde`, `Retrograde`, `Normal`, `Antinormal`, `RadialIn`, `RadialOut`, `Target`, `AntiTarget`, `Maneuver` |
| `{"cmd":"speedMode","mode":"orbit|surface|target"}` | Speed display mode |
| `{"cmd":"view","name":"flight|map"}` | Flight view or map view |
| `{"cmd":"warp","delta":1}` / `{"cmd":"warp","stop":true}` | Time warp |
| `{"cmd":"pause","value":true}` | Pause or resume |
| `{"cmd":"node","op":"warpTo|delete"}` | Warp to one minute before the next node / delete the nodes |
| `{"cmd":"app","name":"research"}` | Runs the available science experiments |
| `{"cmd":"app","name":"missions|resources"}` | Opens or closes the window |
| `{"cmd":"scienceReset"}` | Resets the experiments; their results are discarded |
