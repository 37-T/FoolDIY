@echo off
REM Full publish: compile .dll, export .pck with MegaDot, copy all three files into the game mods folder.
REM Use this after changing images or text.
pushd "%~dp0"
call "%~dp0..\..\tools\dotnet9.cmd" publish %*
set RC=%ERRORLEVEL%
popd
if not "%RC%"=="0" pause
exit /b %RC%
