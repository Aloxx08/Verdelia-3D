@echo off
setlocal
cd /d "%~dp0"
set "VERDELIA3D_CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%VERDELIA3D_CSC%" (
 echo Windows 64 bits et .NET Framework 4.x sont necessaires.
 exit /b 1
)
"%VERDELIA3D_CSC%" /nologo /optimize+ /platform:x64 /target:winexe /main:Verdelia3D.Program /win32manifest:app.manifest /win32icon:Verdelia.ico /out:Verdelia3D.exe /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.dll GameModel.cs Landscape.cs RiverTrade.cs AmbientLife.cs Geometry.cs Models.cs RiverModels.cs Renderer.cs FramePump.cs Game.cs Hud.cs RiverHud.cs > compilation-3d.log 2>&1
if errorlevel 1 (
 type compilation-3d.log
 exit /b 1
)
echo Prototype Verdelia 3D compile. La version 2.5D reste independante.
exit /b 0
