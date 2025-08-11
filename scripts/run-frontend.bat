@echo off
setlocal enabledelayedexpansion

echo 🚀 Запуск SignatureFlow Frontend...

:: Переходим в директорию frontend
cd /d "%~dp0..\frontend"

:: Проверяем наличие Node.js
node --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Node.js не установлен. Установите Node.js 18+ и попробуйте снова.
    pause
    exit /b 1
)

:: Проверяем наличие npm
npm --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ npm не найден. Переустановите Node.js.
    pause
    exit /b 1
)

:: Проверяем наличие node_modules
if not exist "node_modules" (
    echo 📦 Установка зависимостей...
    npm install
    
    if !errorlevel! neq 0 (
        echo ❌ Ошибка при установке зависимостей
        pause
        exit /b 1
    )
) else (
    echo ✅ Зависимости уже установлены
)

:: Запускаем dev сервер
echo 🚀 Запуск сервера разработки...
echo.
echo 🔗 Приложение будет доступно по адресу:
echo    🌐 Frontend: http://localhost:5173
echo.
echo Для остановки нажмите Ctrl+C
echo.

npm run dev

pause