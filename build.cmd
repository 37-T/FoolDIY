@echo off
REM Build only (compiles the .dll and copies it into the game mods folder). Fast; use after .cs changes.
pushd "%~dp0"
call "%~dp0..\..\tools\dotnet9.cmd" build %*
set RC=%ERRORLEVEL%
popd
if not "%RC%"=="0" pause
exit /b %RC%
