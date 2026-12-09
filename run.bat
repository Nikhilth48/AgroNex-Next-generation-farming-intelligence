@echo off
color 0a
title Farm AI - Full Stack Launcher

echo ==========================================
echo       FARM AI PROJECT LAUNCHER
echo ==========================================
echo.

echo [1/4] Installing backend dependencies...
call npm install

echo [2/4] Installing frontend dependencies...
cd client
call npm install
cd ..

echo [3/4] Starting backend server (Node.js)...
start cmd /k "title Farm AI Backend Server && echo Starting Backend... && node server.js"

echo [4/4] Starting frontend client (Vite/React)...
cd client
start cmd /k "title Farm AI Frontend Client && echo Starting Frontend... && npm run dev"
cd ..

echo.
echo ==========================================
echo   Both servers are starting in new windows!
echo   Close this window when you're ready.
echo ==========================================
pause
