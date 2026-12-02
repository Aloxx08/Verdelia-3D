@echo off
setlocal
cd /d "%~dp0.."
call Compiler.cmd
if errorlevel 1 (
 echo Ferme le prototype 3D s'il est ouvert, puis reessaie.
 pause
 exit /b 1
)
start "Ancien prototype Verdelia 3D" "%~dp0..\artifacts\ancien-prototype\Verdelia3D.exe"
