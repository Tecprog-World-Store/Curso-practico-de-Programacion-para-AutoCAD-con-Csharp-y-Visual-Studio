$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$dist = Join-Path $root "dist"
New-Item -ItemType Directory -Force -Path $dist | Out-Null

$projects = @(
 "modules\Modulo01_PrimerComando\TW.AutoCAD.Mod01",
 "modules\Modulo02_Entidades\TW.AutoCAD.Mod02",
 "modules\Modulo03_BloquesDatos\TW.AutoCAD.Mod03",
 "modules\Modulo04_ProyectoFinal\TW.AutoCAD.FluidTools"
)

foreach ($rel in $projects) {
  $folder = Join-Path $root $rel
  dotnet build $folder -c Release
  Get-ChildItem $folder -Recurse -Filter "TW.AutoCAD*.dll" |
    Where-Object { $_.FullName -match "\\bin\\Release\\" } |
    Copy-Item -Destination $dist -Force
}

Write-Host "DLL propias copiadas a $dist"
