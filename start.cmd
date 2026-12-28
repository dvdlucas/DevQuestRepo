@echo off
cd /d "%~dp0"
if not exist artifacts\app\wwwroot\index.html (
  powershell.exe -NoProfile -File scripts\build.ps1
  if errorlevel 1 goto fail
)
cd artifacts\app
echo DevQuest - http://localhost:5187
dotnet DevQuest.API.dll
:fail
pause
