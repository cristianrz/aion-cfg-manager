@echo off
rem Builds AionConfigProfiles.exe with the C# compiler that comes with Windows.
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
"%CSC%" /noconfig /win32manifest:src\app.manifest /out:AionConfigProfiles.exe @build.rsp || (echo Build failed. Close the app if it is open, then try again. & pause & exit /b 1)
echo Done. You can open AionConfigProfiles.exe now.
pause
