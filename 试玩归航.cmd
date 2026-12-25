@echo off
call "%~dp0build.cmd"
if errorlevel 1 (pause & exit /b 1)
if "%1"=="test" (
 "%GODOT:.exe=_console.exe%" --headless --path Game --quit-after 5
) else (
 start "" "%GODOT%" --path Game
)
