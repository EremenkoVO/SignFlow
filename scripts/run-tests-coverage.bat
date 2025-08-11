@echo off
setlocal enabledelayedexpansion

echo 🧪 Запуск тестов с покрытием кода...

:: Переходим в корневую директорию проекта
cd /d "%~dp0.."

:: Проверяем наличие .NET SDK
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ .NET SDK не установлен. Установите .NET 9 SDK и попробуйте снова.
    pause
    exit /b 1
)

:: Устанавливаем инструменты для coverage если нужно
echo 🔧 Проверка инструментов coverage...
dotnet tool list -g | findstr "reportgenerator" >nul
if %errorlevel% neq 0 (
    echo 📦 Установка ReportGenerator...
    dotnet tool install -g dotnet-reportgenerator-globaltool
)

echo 🔨 Сборка решения...
dotnet build

if %errorlevel% neq 0 (
    echo ❌ Ошибка при сборке решения
    pause
    exit /b 1
)

echo 🧪 Запуск тестов с измерением покрытия...
dotnet test --collect:"XPlat Code Coverage" --results-directory:TestResults

if %errorlevel% neq 0 (
    echo ❌ Некоторые тесты завершились неудачей
    pause
    exit /b 1
)

:: Генерируем HTML отчет о покрытии
echo 📊 Генерация HTML отчета о покрытии...
reportgenerator -reports:"TestResults\*\coverage.cobertura.xml" -targetdir:"TestResults\CoverageReport" -reporttypes:Html

if %errorlevel% neq 0 (
    echo ⚠️ Не удалось сгенерировать отчет о покрытии
) else (
    echo ✅ Отчет о покрытии создан: TestResults\CoverageReport\index.html
    
    :: Спрашиваем пользователя, открыть ли отчет
    set /p open_report="Открыть отчет в браузере? (y/n): "
    if /i "!open_report!"=="y" (
        start "" "TestResults\CoverageReport\index.html"
    )
)

echo ✅ Тесты завершены!

pause