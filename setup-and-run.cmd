@echo off
rem Sabra - setup and run (double-click me)
rem Arabic messages come from setup-and-run.ps1
title Sabra - Setup and Run
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0setup-and-run.ps1" %*
if errorlevel 1 (
  echo.
  echo The script stopped with an error. Read the message above.
  pause
)
