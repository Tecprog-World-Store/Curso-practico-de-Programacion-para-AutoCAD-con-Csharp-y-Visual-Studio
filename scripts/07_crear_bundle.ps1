$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "modules\Modulo04_ProyectoFinal\TW.AutoCAD.FluidTools"
$bundle = Join-Path $project "TW.AutoCAD.FluidTools.bundle"
$dest = Join-Path $bundle "Contents\Windows"
$bin = Join-Path $project "bin\Release\net8.0-windows"
$core = Join-Path $root "modules\Common\TW.AutoCAD.Core\bin\Release\net8.0"

dotnet build (Join-Path $project "TW.AutoCAD.FluidTools.csproj") -c Release
if ($LASTEXITCODE -ne 0) { throw "Compilacion fallida" }

Copy-Item (Join-Path $bin "TW.AutoCAD.FluidTools.dll") $dest -Force
Copy-Item (Join-Path $core "TW.AutoCAD.Core.dll") $dest -Force

Write-Host "Bundle preparado en:" -ForegroundColor Green
Write-Host $bundle
Write-Host "NO se copiaron DLL de AutoCAD."
