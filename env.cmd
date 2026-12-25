@echo off
cd /d "%~dp0"
set "DOTNET_ROOT=%CD%\..\.tools\sdk"
set "PATH=%DOTNET_ROOT%;%PATH%"
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"
set "GODOT=%CD%\..\.tools\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64.exe"
