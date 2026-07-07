#!/usr/bin/env bash
set -euo pipefail
export Civil3DInstallDir="${Civil3DInstallDir:-/mnt/c/Program Files/Autodesk/AutoCAD 2026}"
echo "Building C3DAutoWrap for Civil 3D 2026 (.NET 8)"
echo "Civil3DInstallDir=$Civil3DInstallDir"
dotnet build C3DAutoWrap.sln -c Release
echo "Output: src/C3DAutoWrap/bin/Release/net8.0-windows/C3DAutoWrap.dll"
