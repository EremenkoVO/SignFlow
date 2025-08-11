@echo off
setlocal enabledelayedexpansion

echo 🔨 Сборка SignatureFlow Frontend...

:: Переходим в директорию frontend
cd /d "%~dp0..\frontend"

:: Проверяем наличие Node.js
node --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Node.js не установлен. Установите Node.js 18+ и попробуйте снова.
    pause
    exit /b 1
)

:: Устанавливаем зависимости если нужно
if not exist "node_modules" (
    echo 📦 Установка зависимостей...
    npm install
    
    if !errorlevel! neq 0 (
        echo ❌ Ошибка при установке зависимостей
        pause
        exit /b 1
    )
)

:: Проверяем типы TypeScript
echo 🔍 Проверка типов TypeScript...
npm run type-check

if %errorlevel% neq 0 (
    echo ❌ Ошибки TypeScript найдены. Исправьте их перед сборкой.
    pause
    exit /b 1
)

:: Собираем проект для продакшена
echo 🔨 Сборка проекта...
npm run build

if %errorlevel% neq 0 (
    echo ❌ Ошибка при сборке
    pause
    exit /b 1
)

:: Копируем собранные файлы в API проект
echo 📦 Копирование файлов в API проект...
cd /d "%~dp0.."

:: Очищаем wwwroot директорию
if exist "src\SignatureFlow.API\wwwroot" (
    rmdir /s /q "src\SignatureFlow.API\wwwroot"
)
mkdir "src\SignatureFlow.API\wwwroot"

:: Копируем собранные файлы
xcopy /e /i /y "frontend\dist\*" "src\SignatureFlow.API\wwwroot\"

if %errorlevel% neq 0 (
    echo ❌ Ошибка при копировании файлов
    pause
    exit /b 1
)

echo ✅ Сборка frontend завершена успешно!
echo 📁 Файлы скопированы в src\SignatureFlow.API\wwwroot\

pause