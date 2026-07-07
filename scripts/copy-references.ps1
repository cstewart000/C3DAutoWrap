$src = "C:\Program Files\Autodesk\AutoCAD 2026"
$dst = Join-Path $PSScriptRoot "..\lib\civil3d-2026"
New-Item -ItemType Directory -Force -Path $dst | Out-Null
$files = @(
    "accoremgd.dll", "acdbmgd.dll", "acmgd.dll",
    "C3D\AeccDbMgd.dll", "C3D\AeccLandMgd.dll"
)
foreach ($f in $files) {
    Copy-Item (Join-Path $src $f) $dst -Force
    Write-Host "Copied $f"
}
Write-Host "Done. Run build.bat from repo root."
