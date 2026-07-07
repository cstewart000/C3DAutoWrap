@echo off
setlocal
if "%Civil3DInstallDir%"=="" set Civil3DInstallDir=C:\Program Files\Autodesk\AutoCAD 2026
echo Building C3DAutoWrap for Civil 3D 2026 (.NET 8)
echo Civil3DInstallDir=%Civil3DInstallDir%
dotnet build C3DAutoWrap.sln -c Release
if errorlevel 1 exit /b 1
echo Output: src\C3DAutoWrap\bin\Release\net8.0-windows\C3DAutoWrap.dll
echo Load in Civil 3D 2026 with NETLOAD, then run AUTOBATTERWRAP
