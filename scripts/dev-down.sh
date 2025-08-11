#!/bin/bash

# Скрипт для остановки среды разработки
echo "🛑 Остановка среды разработки SignatureFlow..."

# Останавливаем услуги разработки
docker-compose -f docker-compose.dev.yml down

echo "✅ Среда разработки остановлена!"