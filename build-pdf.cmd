@echo off
cd /d "%~dp0"
where node >nul 2>nul
if errorlevel 1 (
  echo Node.js is not installed. Get it from https://nodejs.org and run this again.
  pause
  exit /b 1
)
if not exist node_modules call npm install
if errorlevel 1 goto failed
call npm run build
if errorlevel 1 goto failed
echo.
echo Done. books.json shows where each PDF is.
pause
exit /b 0
:failed
echo.
echo The build did not finish. The message above says why.
pause
exit /b 1
