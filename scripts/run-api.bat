@echo off
setlocal enabledelayedexpansion

echo 🚀 Запуск SignatureFlow API...

:: Переходим в директорию API проекта
cd /d "%~dp0..\src\SignatureFlow.API"

:: Проверяем наличие .NET SDK
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ .NET SDK не установлен. Установите .NET 9 SDK и попробуйте снова.
    pause
    exit /b 1
)

:: Восстанавливаем зависимости
echo 📦 Восстановление зависимостей...
dotnet restore

if %errorlevel% neq 0 (
    echo ❌ Ошибка при восстановлении зависимостей
    pause
    exit /b 1
)

:: Применяем миграции базы данных
echo 🗄️ Применение миграций базы данных...
dotnet ef database update

if %errorlevel% neq 0 (
    echo ⚠️ Не удалось применить миграции. Убедитесь, что PostgreSQL запущен.
    echo Для запуска БД выполните: scripts\dev-up.bat
)

:: Запускаем приложение
echo 🚀 Запуск API сервера...
echo.
echo 🔗 API будет доступно по адресу:
echo    🌐 API: https://localhost:5001
echo    📚 Swagger: https://localhost:5001/swagger
echo    📊 Scalar: https://localhost:5001/scalar
echo.

dotnet run

pause