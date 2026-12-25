@echo off
call "%~dp0env.cmd"
dotnet build Game\Ithaca.sln --nologo || exit /b 1
"%GODOT:.exe=_console.exe%" --headless --path Game --import --language en --max-threads 4 || exit /b 1
