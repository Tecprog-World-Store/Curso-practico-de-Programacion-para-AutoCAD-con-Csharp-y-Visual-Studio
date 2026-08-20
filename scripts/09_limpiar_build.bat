@echo off
for /d /r %%D in (bin,obj) do @if exist "%%D" rd /s /q "%%D"
echo Carpetas bin/obj eliminadas.
