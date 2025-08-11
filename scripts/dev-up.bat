@echo off
setlocal enabledelayedexpansion

echo 🚀 Запуск среды разработки SignatureFlow...

:: Проверяем наличие Docker
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker не установлен. Установите Docker Desktop и попробуйте снова.
    pause
    exit /b 1
)

:: Проверяем наличие Docker Compose
docker-compose --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker Compose не установлен. Установите Docker Desktop с Docker Compose и попробуйте снова.
    pause
    exit /b 1
)

:: Переходим в корневую директорию проекта
cd /d "%~dp0.."

:: Запускаем услуги разработки (PostgreSQL, Redis, Adminer, MailHog)
echo 📦 Запуск услуг разработки...
docker-compose -f docker-compose.dev.yml up -d

:: Ждем готовности PostgreSQL
echo ⏳ Ожидание готовности PostgreSQL...
timeout /t 10 /nobreak >nul

:: Показываем статус
docker-compose -f docker-compose.dev.yml ps

echo.
echo ✅ Среда разработки запущена!
echo.
echo 🔗 Доступные сервисы:
echo    📊 Adminer (управление БД): http://localhost:8080
echo    📧 MailHog (тестирование email): http://localhost:8025
echo    🗄️  PostgreSQL: localhost:5433 (postgres/postgres)
echo    🔄 Redis: localhost:6380
echo.
echo Для запуска API выполните:
echo    cd src\SignatureFlow.API
echo    dotnet run
echo.
echo Для запуска frontend выполните:
echo    cd frontend
echo    npm install ^&^& npm run dev
echo.
echo Для остановки выполните: scripts\dev-down.bat

pause