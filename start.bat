@echo off
setlocal enabledelayedexpansion

title SignatureFlow - Главное меню

:menu
cls
echo ===============================================
echo       🚀 SignatureFlow - Главное меню
echo ===============================================
echo.
echo 🔧 Настройка и управление:
echo   1. Первоначальная настройка среды
echo   2. Очистка проекта
echo.
echo 🚀 Разработка:
echo   3. Запустить среду разработки (БД + сервисы)
echo   4. Остановить среду разработки
echo   5. Запустить API сервер
echo   6. Запустить Frontend
echo.
echo 🔨 Сборка и тестирование:
echo   7. Собрать Frontend
echo   8. Запустить тесты
echo   9. Тесты с покрытием кода
echo.
echo 🐳 Docker и продакшен:
echo   10. Развернуть в продакшене
echo   11. Просмотреть логи Docker
echo.
echo   0. Выход
echo.
echo ===============================================

set /p choice="Выберите действие (0-11): "

if "%choice%"=="1" (
    call scripts\setup-dev.bat
    goto menu
) else if "%choice%"=="2" (
    call scripts\clean.bat
    goto menu
) else if "%choice%"=="3" (
    call scripts\dev-up.bat
    goto menu
) else if "%choice%"=="4" (
    call scripts\dev-down.bat
    goto menu
) else if "%choice%"=="5" (
    start "SignatureFlow API" cmd /c "scripts\run-api.bat"
    echo API сервер запускается в отдельном окне...
    timeout /t 2 /nobreak >nul
    goto menu
) else if "%choice%"=="6" (
    start "SignatureFlow Frontend" cmd /c "scripts\run-frontend.bat"
    echo Frontend запускается в отдельном окне...
    timeout /t 2 /nobreak >nul
    goto menu
) else if "%choice%"=="7" (
    call scripts\build-frontend.bat
    goto menu
) else if "%choice%"=="8" (
    call scripts\run-tests.bat
    goto menu
) else if "%choice%"=="9" (
    call scripts\run-tests-coverage.bat
    goto menu
) else if "%choice%"=="10" (
    call scripts\prod-deploy.bat
    goto menu
) else if "%choice%"=="11" (
    call scripts\docker-logs.bat
    goto menu
) else if "%choice%"=="0" (
    echo До свидания!
    exit /b 0
) else (
    echo.
    echo ❌ Неверный выбор. Попробуйте еще раз.
    timeout /t 2 /nobreak >nul
    goto menu
)

pause
goto menu