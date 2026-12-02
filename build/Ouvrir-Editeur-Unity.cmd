@echo off
setlocal
set "VERDELIA_EDITOR=F:\Unity\Editors\6000.3.7f1\Editor\Unity.exe"
set "VERDELIA_PROJECT=%~dp0..\experiments\Verdelia-Unity-URP"
if not exist "%VERDELIA_EDITOR%" (
  echo Unity 6000.3.7f1 introuvable. Ouvrir ce projet depuis Unity Hub :
  echo %VERDELIA_PROJECT%
  pause
  exit /b 1
)
start "Verdelia - Editeur Unity" "%VERDELIA_EDITOR%" -projectPath "%VERDELIA_PROJECT%"
