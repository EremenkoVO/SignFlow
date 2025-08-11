@echo off
setlocal enabledelayedexpansion

echo 📋 Просмотр логов Docker контейнеров SignatureFlow...

:: Переходим в корневую директорию проекта
cd /d "%~dp0.."

:: Проверяем, какие контейнеры запущены
echo 📦 Статус контейнеров:
docker-compose ps

echo.
echo Выберите режим просмотра логов:
echo 1. Все контейнеры (следить за новыми)
echo 2. Все контейнеры (только существующие)
echo 3. Только API
echo 4. Только PostgreSQL
echo 5. Только Nginx
echo 0. Выход
echo.

set /p choice="Ваш выбор (1-5, 0 для выхода): "

if "%choice%"=="1" (
    echo 📋 Следим за логами всех контейнеров...
    docker-compose logs -f
) else if "%choice%"=="2" (
    echo 📋 Показываем логи всех контейнеров...
    docker-compose logs
) else if "%choice%"=="3" (
    echo 📋 Следим за логами API...
    docker-compose logs -f api
) else if "%choice%"=="4" (
    echo 📋 Следим за логами PostgreSQL...
    docker-compose logs -f postgres
) else if "%choice%"=="5" (
    echo 📋 Следим за логами Nginx...
    docker-compose logs -f nginx
) else if "%choice%"=="0" (
    echo Выход...
    exit /b 0
) else (
    echo ❌ Неверный выбор
    pause
    exit /b 1
)

pause