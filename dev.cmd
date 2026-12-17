@echo off
rem dev.cmd - atajo para los scripts de dev/.  Uso: dev start ^| dev release
setlocal
if /i "%~1"=="start"   set "SCRIPT=dev-start.ps1"
if /i "%~1"=="release" set "SCRIPT=release.ps1"
if not defined SCRIPT (
    echo Uso: dev start ^| dev release
    exit /b 1
)
pwsh -NoProfile -ExecutionPolicy Bypass -File "%~dp0dev\%SCRIPT%"
exit /b %ERRORLEVEL%
