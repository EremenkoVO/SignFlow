#!/bin/bash

# Скрипт для запуска среды разработки
echo "🚀 Запуск среды разработки SignatureFlow..."

# Проверяем наличие Docker
if ! command -v docker &> /dev/null; then
    echo "❌ Docker не установлен. Установите Docker и попробуйте снова."
    exit 1
fi

# Проверяем наличие Docker Compose
if ! command -v docker-compose &> /dev/null; then
    echo "❌ Docker Compose не установлен. Установите Docker Compose и попробуйте снова."
    exit 1
fi

# Запускаем услуги разработки (PostgreSQL, Redis, Adminer, MailHog)
echo "📦 Запуск услуг разработки..."
docker-compose -f docker-compose.dev.yml up -d

# Ждем готовности PostgreSQL
echo "⏳ Ожидание готовности PostgreSQL..."
sleep 10

# Показываем статус
docker-compose -f docker-compose.dev.yml ps

echo ""
echo "✅ Среда разработки запущена!"
echo ""
echo "🔗 Доступные сервисы:"
echo "   📊 Adminer (управление БД): http://localhost:8080"
echo "   📧 MailHog (тестирование email): http://localhost:8025"
echo "   🗄️  PostgreSQL: localhost:5433 (postgres/postgres)"
echo "   🔄 Redis: localhost:6380"
echo ""
echo "Для запуска API выполните:"
echo "   cd src/SignatureFlow.API"
echo "   dotnet run"
echo ""
echo "Для запуска frontend выполните:"
echo "   cd frontend"
echo "   npm install && npm run dev"
echo ""
echo "Для остановки выполните: ./scripts/dev-down.sh"