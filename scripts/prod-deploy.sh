#!/bin/bash

# Скрипт для развертывания в продакшене
echo "🚀 Развертывание SignatureFlow в продакшене..."

# Проверяем наличие необходимых файлов
if [ ! -f "docker-compose.yml" ]; then
    echo "❌ docker-compose.yml не найден"
    exit 1
fi

# Создаем директории для логов и загрузок
mkdir -p logs ssl

# Собираем frontend
echo "🔨 Сборка frontend..."
cd frontend
npm install
npm run build
cd ..

# Копируем собранный frontend в API проект
echo "📦 Копирование frontend в API..."
rm -rf src/SignatureFlow.API/wwwroot/*
cp -r frontend/dist/* src/SignatureFlow.API/wwwroot/

# Останавливаем старые контейнеры
echo "🛑 Остановка старых контейнеров..."
docker-compose down

# Собираем и запускаем новые контейнеры
echo "🔨 Сборка и запуск контейнеров..."
docker-compose up --build -d

# Ждем готовности сервисов
echo "⏳ Ожидание готовности сервисов..."
sleep 30

# Применяем миграции базы данных
echo "🗄️  Применение миграций базы данных..."
docker-compose exec api dotnet ef database update

# Показываем статус
docker-compose ps

echo ""
echo "✅ Развертывание завершено!"
echo ""
echo "🔗 Доступные URL:"
echo "   🌐 Приложение: http://localhost"
echo "   📚 API документация: http://localhost/swagger"
echo "   📊 Scalar API UI: http://localhost/scalar"
echo ""
echo "📋 Логи можно посмотреть командой:"
echo "   docker-compose logs -f"