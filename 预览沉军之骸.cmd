@echo off
call "%~dp0build.cmd"
if errorlevel 1 (pause & exit /b 1)
start "" "%GODOT%" --path Game -- --legion-preview
