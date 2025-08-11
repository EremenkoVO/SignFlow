@echo off
setlocal enabledelayedexpansion

echo 🚀 Первоначальная настройка среды разработки SignatureFlow...

:: Переходим в корневую директорию проекта
cd /d "%~dp0.."

:: Проверяем наличие .NET SDK
echo 🔍 Проверка .NET SDK...
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ .NET SDK не установлен.
    echo 💡 Скачайте и установите .NET 9 SDK с https://dotnet.microsoft.com/download/dotnet/9.0
    pause
    exit /b 1
) else (
    echo ✅ .NET SDK найден
)

:: Проверяем наличие Node.js
echo 🔍 Проверка Node.js...
node --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Node.js не установлен.
    echo 💡 Скачайте и установите Node.js 18+ с https://nodejs.org
    pause
    exit /b 1
) else (
    echo ✅ Node.js найден
)

:: Проверяем наличие Docker
echo 🔍 Проверка Docker...
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker не установлен.
    echo 💡 Скачайте и установите Docker Desktop с https://www.docker.com/products/docker-desktop
    pause
    exit /b 1
) else (
    echo ✅ Docker найден
)

:: Устанавливаем Entity Framework инструменты
echo 🔧 Установка EF Core инструментов...
dotnet tool list -g | findstr "dotnet-ef" >nul
if %errorlevel% neq 0 (
    dotnet tool install -g dotnet-ef
    if !errorlevel! neq 0 (
        echo ❌ Ошибка при установке dotnet-ef
        pause
        exit /b 1
    )
    echo ✅ Entity Framework инструменты установлены
) else (
    echo ✅ Entity Framework инструменты уже установлены
)

:: Восстанавливаем NuGet пакеты
echo 📦 Восстановление NuGet пакетов...
dotnet restore
if %errorlevel% neq 0 (
    echo ❌ Ошибка при восстановлении NuGet пакетов
    pause
    exit /b 1
)

:: Устанавливаем npm зависимости для frontend
echo 📦 Установка npm зависимостей...
cd frontend
npm install
if %errorlevel% neq 0 (
    echo ❌ Ошибка при установке npm зависимостей
    pause
    exit /b 1
)
cd ..

:: Запускаем среду разработки (БД и сервисы)
echo 🚀 Запуск среды разработки...
call scripts\dev-up.bat

:: Ждем готовности БД
echo ⏳ Ожидание готовности базы данных...
timeout /t 15 /nobreak >nul

:: Применяем миграции
echo 🗄️ Создание и применение миграций базы данных...
cd src\SignatureFlow.API
dotnet ef migrations add InitialCreate -o Data/Migrations
dotnet ef database update
if %errorlevel% neq 0 (
    echo ⚠️ Не удалось применить миграции. БД может быть недоступна.
    echo Попробуйте позже выполнить: dotnet ef database update
)
cd ..\..

echo.
echo ✅ Настройка среды разработки завершена!
echo.
echo 🎯 Следующие шаги:
echo.
echo 1. Запустите API сервер:
echo    scripts\run-api.bat
echo.
echo 2. В другом терминале запустите frontend:
echo    scripts\run-frontend.bat
echo.
echo 3. Откройте приложение: http://localhost:5173
echo.
echo 🔗 Полезные ссылки:
echo    📊 Adminer (управление БД): http://localhost:8080
echo    📧 MailHog (тестирование email): http://localhost:8025
echo    📚 API документация: https://localhost:5001/swagger
echo.

pause