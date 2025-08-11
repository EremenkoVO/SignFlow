@echo off
setlocal enabledelayedexpansion

echo 🚀 Развертывание SignatureFlow в продакшене...

:: Переходим в корневую директорию проекта
cd /d "%~dp0.."

:: Проверяем наличие необходимых файлов
if not exist "docker-compose.yml" (
    echo ❌ docker-compose.yml не найден
    pause
    exit /b 1
)

:: Проверяем наличие Docker
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker не установлен. Установите Docker Desktop и попробуйте снова.
    pause
    exit /b 1
)

:: Создаем директории для логов и SSL
if not exist "logs" mkdir logs
if not exist "ssl" mkdir ssl

:: Собираем frontend
echo 🔨 Сборка frontend...
cd frontend

:: Проверяем наличие Node.js
node --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Node.js не установлен. Установите Node.js 18+ и попробуйте снова.
    pause
    exit /b 1
)

npm install
if %errorlevel% neq 0 (
    echo ❌ Ошибка при установке зависимостей frontend
    pause
    exit /b 1
)

npm run build
if %errorlevel% neq 0 (
    echo ❌ Ошибка при сборке frontend
    pause
    exit /b 1
)

cd ..

:: Копируем собранный frontend в API проект
echo 📦 Копирование frontend в API...
if exist "src\SignatureFlow.API\wwwroot" (
    rmdir /s /q "src\SignatureFlow.API\wwwroot"
)
mkdir "src\SignatureFlow.API\wwwroot"
xcopy /e /i /y "frontend\dist\*" "src\SignatureFlow.API\wwwroot\"

:: Останавливаем старые контейнеры
echo 🛑 Остановка старых контейнеров...
docker-compose down

:: Собираем и запускаем новые контейнеры
echo 🔨 Сборка и запуск контейнеров...
docker-compose up --build -d

:: Ждем готовности сервисов
echo ⏳ Ожидание готовности сервисов...
timeout /t 30 /nobreak >nul

:: Применяем миграции базы данных
echo 🗄️ Применение миграций базы данных...
docker-compose exec -T api dotnet ef database update

:: Показываем статус
docker-compose ps

echo.
echo ✅ Развертывание завершено!
echo.
echo 🔗 Доступные URL:
echo    🌐 Приложение: http://localhost
echo    📚 API документация: http://localhost/swagger
echo    📊 Scalar API UI: http://localhost/scalar
echo.
echo 📋 Логи можно посмотреть командой:
echo    docker-compose logs -f
echo.
echo Нажмите любую клавишу для выхода...

pause