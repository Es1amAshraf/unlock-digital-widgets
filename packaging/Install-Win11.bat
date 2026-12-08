@echo off
title UNLOCK DIGITAL Desktop Widgets v1.5.0 - Windows 11 Installer
color 0B
echo.
echo  ============================================================
echo   UNLOCK DIGITAL Desktop Widgets v1.5.0 (Windows 11 Setup)
echo  ============================================================
echo.
echo  Launching WPF Setup Wizard...
echo.
powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File "%~dp0setup\Install.ps1"
if errorlevel 1 (
    echo.
    echo  [!] Setup exited with an error. Press any key to close...
    pause >nul
)
