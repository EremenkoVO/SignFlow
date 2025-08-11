@echo off
setlocal enabledelayedexpansion

echo 🧹 Очистка SignatureFlow проекта...

:: Переходим в корневую директорию проекта
cd /d "%~dp0.."

echo 🗑️ Удаление директорий bin и obj...
for /d /r . %%d in (bin,obj) do @if exist "%%d" (
    echo Удаление: %%d
    rmdir /s /q "%%d" 2>nul
)

echo 🗑️ Удаление node_modules...
if exist "frontend\node_modules" (
    echo Удаление: frontend\node_modules
    rmdir /s /q "frontend\node_modules" 2>nul
)

echo 🗑️ Удаление dist...
if exist "frontend\dist" (
    echo Удаление: frontend\dist
    rmdir /s /q "frontend\dist" 2>nul
)

echo 🗑️ Удаление wwwroot...
if exist "src\SignatureFlow.API\wwwroot" (
    echo Удаление: src\SignatureFlow.API\wwwroot
    rmdir /s /q "src\SignatureFlow.API\wwwroot" 2>nul
)

echo 🗑️ Удаление логов...
if exist "logs" (
    echo Удаление: logs
    rmdir /s /q "logs" 2>nul
)

echo 🗑️ Удаление результатов тестов...
if exist "TestResults" (
    echo Удаление: TestResults
    rmdir /s /q "TestResults" 2>nul
)

echo 🗑️ Удаление файлов coverage...
for /r . %%f in (coverage.*.xml,coverage.*.json,coverage.*.info) do @if exist "%%f" (
    echo Удаление: %%f
    del /q "%%f" 2>nul
)

echo 🗑️ Очистка кеша NuGet...
dotnet nuget locals all --clear 2>nul

echo 🗑️ Очистка кеша npm...
npm cache clean --force 2>nul

echo ✅ Очистка завершена!

pause