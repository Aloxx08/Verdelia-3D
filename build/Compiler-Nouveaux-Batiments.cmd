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
echo Preparation des nouveaux batiments puis verification en jeu.
"%VERDELIA_EDITOR%" -batchmode -quit -projectPath "%VERDELIA_PROJECT%" -executeMethod ArchitectureGameSetup.Build -logFile "%VERDELIA_PROJECT%\unity-architecture-game-user.log"
if errorlevel 1 (
 echo Compilation echouee : consulter unity-architecture-game-user.log.
 pause
 exit /b 1
)
pushd "%~dp0..\artifacts\player-architecture"
"Verdelia-Unity.exe" -verdeliaGameTest -verdeliaReview -experienceTest -experienceViewsOnly -architectureTest -force-d3d11 -screen-fullscreen 0 -screen-width 1120 -screen-height 740 -logFile architecture-validation.log
if errorlevel 1 (
 echo Verification echouee. La version habituelle reste selectionnee.
 popd
 pause
 exit /b 1
)
popd
echo Verification terminee. Captures dans artifacts\player-architecture\ExperienceValidation\1120.
echo Le lanceur habituel sera actualise apres examen des captures.
pause
