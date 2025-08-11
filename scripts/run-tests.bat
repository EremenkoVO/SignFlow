@echo off
setlocal enabledelayedexpansion

echo 🧪 Запуск тестов SignatureFlow...

:: Переходим в корневую директорию проекта
cd /d "%~dp0.."

:: Проверяем наличие .NET SDK
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ .NET SDK не установлен. Установите .NET 9 SDK и попробуйте снова.
    pause
    exit /b 1
)

echo 🔨 Сборка решения...
dotnet build

if %errorlevel% neq 0 (
    echo ❌ Ошибка при сборке решения
    pause
    exit /b 1
)

echo 🧪 Запуск unit тестов...
dotnet test --verbosity normal

if %errorlevel% neq 0 (
    echo ❌ Некоторые тесты завершились неудачей
    pause
    exit /b 1
)

echo ✅ Все тесты прошли успешно!

pause