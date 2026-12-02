@echo off
setlocal
set "VERDELIA_EDITOR=F:\Unity\Editors\6000.3.7f1\Editor\Unity.exe"
set "VERDELIA_PROJECT=%~dp0..\experiments\Verdelia-Unity-URP"
if not exist "%VERDELIA_EDITOR%" (
 echo Unity 6000.3.7f1 introuvable.
 pause
 exit /b 1
)
echo Ferme l'editeur Unity avant cette compilation.
echo La version jouable actuelle reste disponible pendant la preparation.
echo La compilation peut prendre plusieurs minutes.
"%VERDELIA_EDITOR%" -batchmode -quit -projectPath "%VERDELIA_PROJECT%" -executeMethod NaturePilotSetup.Build -logFile "%VERDELIA_PROJECT%\unity-nature-user-build.log"
if errorlevel 1 (
 echo La compilation a echoue. Consulter unity-nature-user-build.log.
 pause
 exit /b 1
)
echo Compilation terminee. La nouvelle version doit encore etre verifiee.
pause
