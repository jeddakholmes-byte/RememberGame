@echo off
setlocal
set "game=%~dp0Build\Windows\RememberMe.exe"
if exist "%game%" (
    start "" "%game%"
    exit /b 0
)
echo Open the local Windows package and start RememberMe.exe, or build this project into Build\Windows.
pause
