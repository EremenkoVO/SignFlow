@echo off
setlocal enabledelayedexpansion

echo 🛑 Остановка среды разработки SignatureFlow...

:: Переходим в корневую директорию проекта
cd /d "%~dp0.."

:: Останавливаем услуги разработки
docker-compose -f docker-compose.dev.yml down

echo ✅ Среда разработки остановлена!

pause