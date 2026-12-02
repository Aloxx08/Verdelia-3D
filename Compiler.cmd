@echo off
setlocal
cd /d "%~dp0"
set "VERDELIA3D_CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%VERDELIA3D_CSC%" (
 echo Windows 64 bits et .NET Framework 4.x sont necessaires.
 exit /b 1
)
if not exist "artifacts\logs" mkdir "artifacts\logs"
if not exist "artifacts\ancien-prototype" mkdir "artifacts\ancien-prototype"
"%VERDELIA3D_CSC%" /target:winexe /main:Verdelia3D.Program /win32manifest:assets\app.manifest /win32icon:assets\Verdelia.ico /out:artifacts\ancien-prototype\Verdelia3D.exe @build\Common.rsp > artifacts\logs\compilation-3d.log 2>&1
if errorlevel 1 (
 type artifacts\logs\compilation-3d.log
 exit /b 1
)
echo Prototype Verdelia 3D compile. La version 2.5D reste independante.
exit /b 0

