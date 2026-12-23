@echo off
setlocal EnableExtensions
cd /d "%~dp0"
title FoxTrim - Restore Firefox Defaults
color 0F

if exist "%~dp0FirefoxFluidTuner.exe" goto :run_exe

echo FirefoxFluidTuner.exe is not compiled yet.
echo [###-------]  30%%  Checking your Firefox Profiles folder...
ping -n 2 127.0.0.1 >nul
set "PROFILES=%APPDATA%\Mozilla\Firefox\Profiles"
if not exist "%PROFILES%" goto :no_profiles

echo [#######---]  70%%  Restoring previous user.js backup...
for /d %%D in ("%PROFILES%\*") do (
    if exist "%%D\user.js.foxtrim.bak" (
        copy /Y "%%D\user.js.foxtrim.bak" "%%D\user.js" >nul
        del "%%D\user.js.foxtrim.bak"
        echo Restored original user.js in: %%D
    ) else if exist "%%D\user.js" (
        findstr /C:"FoxTrim" "%%D\user.js" >nul
        if not errorlevel 1 (
            del "%%D\user.js"
            echo Removed FoxTrim user.js from: %%D
        )
    )
)

echo [##########] 100%%  Restored! Enjoy!
echo.
echo Done. Restart Firefox to reload defaults.
pause
exit /b 0

:run_exe
"%~dp0FirefoxFluidTuner.exe" --restore
echo.
pause
exit /b %ERRORLEVEL%

:no_profiles
echo.
echo ERROR: Firefox Profiles folder not found.
echo.
pause
exit /b 1
