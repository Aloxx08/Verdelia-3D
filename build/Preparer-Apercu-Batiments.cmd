@echo off
setlocal
set "VERDELIA_EDITOR=F:\Unity\Editors\6000.3.7f1\Editor\Unity.exe"
set "VERDELIA_PROJECT=%~dp0..\experiments\Verdelia-Unity-URP"
if not exist "%VERDELIA_EDITOR%" (
 echo Unity 6000.3.7f1 introuvable.
 pause
 exit /b 1
)
echo Ferme l'editeur Unity avant cette preparation.
echo Premiere importation : plusieurs minutes peuvent etre necessaires.
"%VERDELIA_EDITOR%" -batchmode -quit -projectPath "%VERDELIA_PROJECT%" -executeMethod ArchitectureReviewSetup.Build -logFile "%VERDELIA_PROJECT%\unity-architecture-review-user.log"
if errorlevel 1 (
 echo Preparation echouee : consulter unity-architecture-review-user.log.
 pause
 exit /b 1
)
"%~dp0..\artifacts\architecture-review\Apercu-Batiments.exe" -captureArchitecture -screen-fullscreen 0 -screen-width 1440 -screen-height 900
echo Apercus disponibles dans artifacts\architecture-review\Captures.
pause
