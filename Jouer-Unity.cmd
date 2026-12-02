@echo off
setlocal
cd /d "%~dp0"
if not exist "artifacts\player-architecture\Verdelia-Unity.exe" (
  echo La version Unity actualisee doit d'abord etre preparee.
  echo Version attendue : artifacts\player-architecture
  pause
  exit /b 1
)
start "Verdelia" /D "%~dp0artifacts\player-architecture" "%~dp0artifacts\player-architecture\Verdelia-Unity.exe" %*
