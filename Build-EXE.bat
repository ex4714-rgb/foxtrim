@echo off
setlocal EnableExtensions
cd /d "%~dp0"
title FoxTrim - Local Mini-EXE Builder
color 0F

echo ============================================================
echo   FoxTrim - Compiling FirefoxFluidTuner.exe locally
echo   Uses Windows built-in .NET Framework compiler
echo   Zero downloads, zero installers, zero background services.
echo ============================================================
echo.
echo [##--------]  20%%  Checking Windows .NET compiler...
ping -n 2 127.0.0.1 >nul

set "CSC="
if exist "%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if "%CSC%"=="" if exist "%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"

if "%CSC%"=="" goto :no_csc

echo [#####-----]  50%%  Verifying FoxTrim source file...
ping -n 2 127.0.0.1 >nul

if not exist "%~dp0FirefoxFluidTuner.cs" goto :no_source

echo [########--]  80%%  Compiling FirefoxFluidTuner.exe...
echo Compiler: %CSC%
echo.

"%CSC%" /nologo /target:exe /platform:anycpu /optimize+ /out:"%~dp0FirefoxFluidTuner.exe" "%~dp0FirefoxFluidTuner.cs"
if errorlevel 1 goto :compile_fail
if not exist "%~dp0FirefoxFluidTuner.exe" goto :compile_fail

echo [########--]  80%%  Applying auto-tuned settings to Firefox...
echo.

"%~dp0FirefoxFluidTuner.exe" --apply
if errorlevel 1 goto :apply_warn

echo.
echo All done! Reopen Firefox normally and enjoy.
echo Tip: Double-click FirefoxFluidTuner.exe anytime to re-apply or type M for extras.
echo.
pause
exit /b 0

:apply_warn
echo.
echo NOTE: FirefoxFluidTuner.exe was created, but auto-apply reported an issue above.
echo Close Firefox completely and double-click FirefoxFluidTuner.exe to retry.
echo.
pause
exit /b 1

:no_csc
echo.
echo ERROR: Could not locate csc.exe from .NET Framework 4.x.
echo Windows 10 and 11 include it by default. You can still copy user.js manually.
echo.
pause
exit /b 1

:no_source
echo.
echo ERROR: FirefoxFluidTuner.cs must be in the same folder as Build-EXE.bat.
echo Make sure you extracted the whole zip folder first.
echo.
pause
exit /b 1

:compile_fail
echo.
echo ERROR: Compilation failed. Check the messages above.
echo.
pause
exit /b 1
