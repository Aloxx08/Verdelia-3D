@echo off
cd /d "%~dp0"
if not exist "Builds\Verdelia-Unity.exe" (
 echo Compiler le prototype dans Unity avant de le lancer.
 pause
 exit /b 1
)
start "Verdelia - Unity" "Builds\Verdelia-Unity.exe" -screen-fullscreen 0 -screen-width 1600 -screen-height 900
