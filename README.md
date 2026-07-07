# Civil3D AutoBatter Wrap

A Civil 3D .NET plugin that automatically creates batter/slope wrap-arounds at retaining wall ends. It generates transition feature lines and applies grading so slopes daylights cleanly to a target surface — reducing manual grading work where walls terminate abruptly.

## Requirements

- **Autodesk Civil 3D 2026** (64-bit)
- **.NET 8 SDK** (Visual Studio 2022 v17.10+ recommended)
- **ObjectARX / Civil 3D API DLLs** from the 2026 install (referenced at build time, not copied)

## Build

Set `Civil3DInstallDir` to your AutoCAD 2026 install path, then build:

```bat
set Civil3DInstallDir=C:\Program Files\Autodesk\AutoCAD 2026
build.bat
```

Linux/WSL (with Civil 3D installed on Windows):

```bash
export Civil3DInstallDir="/mnt/c/Program Files/Autodesk/AutoCAD 2026"
./build.sh
```

Or build directly with the .NET CLI:

```bat
dotnet build C3DAutoWrap.sln -c Release
```

Output DLL:

```
src\C3DAutoWrap\bin\Release\net8.0-windows\C3DAutoWrap.dll
```

Or copy API DLLs into `lib/civil3d-2026/` (see `lib/civil3d-2026/README.md`) or run:

```powershell
.\scripts\copy-references.ps1
```

## Installation

1. Open Civil 3D.
2. Run `NETLOAD` at the command line.
3. Browse to `C3DAutoWrap.dll` and load it.
4. Run the command `AUTOBATTERWRAP`.

The plugin loads on startup when added to an application bundle or toolbox macro (optional).

## Usage

```
Command: AUTOBATTERWRAP
```

| Step | Action |
|------|--------|
| 1 | Select retaining wall feature line(s) (top/bottom of wall) |
| 2 | Select adjacent grading feature line(s) that terminate unnaturally |
| 3 | Select the target TIN surface |
| 4 | Enter batter slope as `rise:run` (default `2:1`) |
| 5 | Enter transition length (default `20`) |
| 6 | Enter grading criteria name, or press Enter for default |

The tool creates transition feature lines at each end of the wall, calculates daylight to the target surface, and queues `CreateGrading` for each transition line.

On success, the command line reports the number of transition lines and gradings created.

## Configuration

Edit `C3DAutoWrap.config.json` (deployed next to the DLL):

| Setting | Default | Description |
|---------|---------|-------------|
| `DefaultBatterSlope` | `2:1` | Default rise:run slope |
| `MinTransitionDistance` | `5.0` | Minimum transition length |
| `DefaultTransitionLength` | `20.0` | Default transition length |
| `WallOffsetDistance` | `0.5` | Horizontal offset from wall face |
| `DaylightStepSize` | `1.0` | Step size when searching for daylight |
| `MaxDaylightSearchDistance` | `200.0` | Max horizontal search distance |

## How It Works

```
Wall FL ends  →  Perpendicular transition FLs  →  Daylight to surface  →  Grading
```

1. **Selection & validation** — Confirms feature lines and a TIN surface are selected.
2. **Transition builder** — At each wall endpoint, creates a feature line perpendicular to the wall, offset toward the grading side.
3. **Daylight calculator** — Marches along the batter slope (cut or fill) until it intersects the target surface elevation.
4. **Grading builder** — Pre-selects each transition line and invokes Civil 3D `CreateGrading`.

All database changes run inside a single transaction with rollback on error.

## Project Structure

```
src/C3DAutoWrap/
├── Commands/AutoBatterWrapCommand.cs   # AUTOBATTERWRAP command
├── Services/
│   ├── SelectionService.cs             # User picks wall, grading, surface
│   ├── TransitionBuilder.cs            # Wrap-around geometry
│   ├── DaylightCalculator.cs           # Slope-to-surface intersection
│   ├── GradingBuilder.cs               # Grading creation workflow
│   ├── ValidationService.cs            # Input checks
│   └── ...
├── Config/PluginConfig.cs              # JSON config loader
└── C3DAutoWrap.config.json
```

## Known Limitations

- **Grading API** — Civil 3D’s .NET API does not fully expose grading object creation. The plugin automates transition geometry and queues `CreateGrading`; you may need to confirm slope and surface prompts in the Civil 3D UI.
- **MVP scope** — Straight walls only. No auto-detection, corridor integration, or batch processing (planned for future releases).

## Future Enhancements

- Auto-detection of wall ends without user selection
- Closed feature lines / pad support
- Grading Optimization integration
- Batch processing for multiple walls
- Ribbon panel with settings

## License

See repository license (if applicable).
