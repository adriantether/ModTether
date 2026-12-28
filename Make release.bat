@echo off
rem Makes the version for players: Release\ModTether, and the same thing zipped as Release\ModTether.zip.
cd /d "%~dp0"

rem Start clean, so that nothing from trying out the last one, such as your own settings, ends up in the zip.
if exist "Release" rmdir /s /q "Release"
if exist "Release" goto failed

dotnet publish ModTether.csproj -p:PublishProfile=Folder
if errorlevel 1 goto failed

powershell -NoProfile -Command "Compress-Archive -Path 'Release\ModTether' -DestinationPath 'Release\ModTether.zip' -ErrorAction Stop"
if errorlevel 1 goto failed

echo.
echo Done. Release\ModTether.zip is ready to share.
echo Try it out from a copy somewhere else, not from the Release folder.
pause
exit /b 0

:failed
echo.
echo That didn't work. The message above says why. If a file is in use, close ModTether and try again.
pause
exit /b 1
