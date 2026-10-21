@echo off
setlocal
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /platform:x64 /target:exe /main:PrototypeTests /out:PrototypeTests.exe /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.dll GameModel.cs Landscape.cs RiverTrade.cs AmbientLife.cs Geometry.cs Models.cs RiverModels.cs Renderer.cs FramePump.cs Game.cs Hud.cs RiverHud.cs PrototypeTests.cs
if errorlevel 1 exit /b 1
PrototypeTests.exe
exit /b %errorlevel%
