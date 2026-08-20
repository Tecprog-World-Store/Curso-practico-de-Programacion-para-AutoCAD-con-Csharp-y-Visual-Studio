@echo off
set "CAD=C:\Program Files\Autodesk\AutoCAD 2026"
if not exist "%CAD%\AcCoreMgd.dll" (
  echo No se encontro AutoCAD 2026 en:
  echo %CAD%
  echo Edite este archivo si su instalacion usa otra ruta.
  pause
  exit /b 1
)
setx AUTOCAD_DIR "%CAD%"
echo Variable AUTOCAD_DIR guardada:
echo %CAD%
echo Cierre y vuelva a abrir Visual Studio/terminal.
pause
