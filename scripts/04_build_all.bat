@echo off
if "%AUTOCAD_DIR%"=="" (
  echo ERROR: AUTOCAD_DIR no esta definido.
  echo Ejecute scripts\02_configurar_autocad_dir_2026.bat
  exit /b 1
)
dotnet build TW.AutoCAD.Course.sln -c Debug
