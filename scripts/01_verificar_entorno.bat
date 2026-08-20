@echo off
echo === .NET SDK ===
dotnet --info
echo.
echo === Visual Studio / MSBuild ===
where msbuild
echo.
echo === AutoCAD Dir ===
echo AUTOCAD_DIR=%AUTOCAD_DIR%
if exist "%AUTOCAD_DIR%\AcCoreMgd.dll" echo [OK] AcCoreMgd.dll
if exist "%AUTOCAD_DIR%\AcDbMgd.dll" echo [OK] AcDbMgd.dll
if exist "%AUTOCAD_DIR%\AcMgd.dll" echo [OK] AcMgd.dll
pause
