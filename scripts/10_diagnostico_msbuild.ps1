Write-Host "AUTOCAD_DIR = $env:AUTOCAD_DIR"
$files = "AcCoreMgd.dll","AcDbMgd.dll","AcMgd.dll"
foreach ($f in $files) {
  $p = Join-Path $env:AUTOCAD_DIR $f
  if (Test-Path $p) {
    Write-Host "[OK] $p" -ForegroundColor Green
  } else {
    Write-Host "[FALTA] $p" -ForegroundColor Red
  }
}
dotnet --version
