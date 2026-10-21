@echo off
setlocal
cd /d "%~dp0"
if not exist "artifacts\tests" mkdir "artifacts\tests"
if not exist "artifacts\test-results" mkdir "artifacts\test-results"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:exe /main:PrototypeTests /out:artifacts\tests\PrototypeTests.exe @build\Common.rsp tests\*.cs
if errorlevel 1 exit /b 1
pushd "artifacts\test-results"
"%~dp0artifacts\tests\PrototypeTests.exe"
set "VERDELIA3D_RESULT=%errorlevel%"
popd
exit /b %VERDELIA3D_RESULT%

