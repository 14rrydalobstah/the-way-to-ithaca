@echo off
call "%~dp0env.cmd"
start "" "%GODOT%" --editor --language en --max-threads 4 --path Game
