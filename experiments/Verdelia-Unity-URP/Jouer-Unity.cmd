@echo off
cd /d "%~dp0"
if not exist "Builds\Game\Verdelia-Unity.exe" (
 echo Le jeu Unity doit etre compile avant son lancement.
 pause
 exit /b 1
)
start "Verdelia Unity" "Builds\Game\Verdelia-Unity.exe" -screen-fullscreen 0 -screen-width 1500 -screen-height 940
