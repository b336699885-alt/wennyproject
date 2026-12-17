@echo off
title Mochi Backend (Keep This Window Open)
cd /d "%~dp0mochi_dual\backend"
"C:\Users\b3366\miniconda3\envs\wenny_mochi\python.exe" app.py
echo.
echo Mochi backend stopped. Press any key to close this window.
pause >nul
