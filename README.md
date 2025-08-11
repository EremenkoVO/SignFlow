# SignatureFlow

**SignatureFlow** — современная система для работы с электронными подписями, построенная на базе ASP.NET Core 9 и Vue 3 с TypeScript. Система поддерживает создание, подписание и валидацию электронных документов с использованием различных типов электронных подписей.

## 🚀 Особенности

- **Электронные подписи**: Поддержка SES (Simple Electronic Signature), UES (Unqualified Electronic Signature) и QES (Qualified Electronic Signature)
- **Документооборот**: Создание, управление и архивирование документов
- **Рабочие процессы**: Настраиваемые процессы подписания с несколькими участниками
- **Внешние подписи**: Возможность отправки ссылок для подписания неаутентифицированным пользователям
- **Администрирование**: Управление пользователями, ролями и API ключами
- **Аутентификация**: ASP.NET Identity с поддержкой 2FA и внешних провайдеров (Google, Yandex, VK)
- **API**: RESTful API с документацией OpenAPI и Scalar UI
- **Контейнеризация**: Полная поддержка Docker и Docker Compose

## 🏗️ Архитектура

Проект следует принципам Clean Architecture и Domain-Driven Design (DDD):

```
├── src/
│   ├── SignatureFlow.Domain/          # Доменные модели и бизнес-логика
│   ├── SignatureFlow.Application/     # Сервисы приложения и команды
│   ├── SignatureFlow.Infrastructure/  # Реализация репозиториев и внешних сервисов
│   └── SignatureFlow.API/            # Web API и контроллеры
├── frontend/                         # Vue 3 SPA приложение
├── tests/                           # Модульные тесты
└── docker/                         # Конфигурация Docker
```

## 🛠️ Технологии

### Backend
- **ASP.NET Core 9**: Web API
- **Entity Framework Core**: ORM для работы с PostgreSQL
- **ASP.NET Identity**: Аутентификация и авторизация
- **AutoMapper**: Маппинг между моделями
- **MediatR**: Паттерн CQRS
- **Serilog**: Структурированное логирование
- **FluentValidation**: Валидация данных

### Frontend
- **Vue 3**: Прогрессивный JavaScript фреймворк
- **TypeScript**: Типизированный JavaScript
- **Tailwind CSS**: Utility-first CSS фреймворк
- **Pinia**: Управление состоянием
- **Vue Router**: Клиентская маршрутизация
- **Axios**: HTTP клиент
- **Headless UI**: Доступные UI компоненты

### База данных
- **PostgreSQL**: Основная база данных
- **Redis**: Кеширование (опционально)

### Развертывание
- **Docker**: Контейнеризация
- **Nginx**: Reverse proxy и статика
- **Docker Compose**: Оркестрация контейнеров

## 🚦 Быстрый старт

### Предварительные требования

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/)
- [Docker](https://www.docker.com/get-started)
- [Docker Compose](https://docs.docker.com/compose/install/)

### Запуск в режиме разработки

1. **Клонировать репозиторий**:
   ```bash
   git clone https://github.com/your-org/signatureflow.git
   cd signatureflow
   ```

#### Для пользователей Windows:

2. **Первоначальная настройка** (выполнить один раз):
   ```batch
   start.bat
   # Выберите пункт "1. Первоначальная настройка среды"
   ```
   
   Или запустите напрямую:
   ```batch
   scripts\setup-dev.bat
   ```

3. **Запуск через главное меню**:
   ```batch
   start.bat
   ```
   
   В меню выберите:
   - "3. Запустить среду разработки" (PostgreSQL, Redis, etc.)
   - "5. Запустить API сервер" (в отдельном окне)  
   - "6. Запустить Frontend" (в отдельном окне)

#### Для пользователей Linux/macOS:

2. **Запустить зависимости** (PostgreSQL, Redis, Adminer):
   ```bash
   chmod +x scripts/dev-up.sh
   ./scripts/dev-up.sh
   ```

3. **Запустить API**:
   ```bash
   cd src/SignatureFlow.API
   dotnet restore
   dotnet ef database update
   dotnet run
   ```

4. **Запустить Frontend**:
   ```bash
   cd frontend
   npm install
   npm run dev
   ```

#### Доступные адреса:
   - Приложение: http://localhost:5173
   - API документация: http://localhost:5000/swagger
   - Scalar API UI: http://localhost:5000/scalar
   - Adminer (управление БД): http://localhost:8080

### Запуск в продакшене

#### Для пользователей Windows:
1. **Развернуть с помощью главного меню**:
   ```batch
   start.bat
   # Выберите пункт "10. Развернуть в продакшене"
   ```
   
   Или запустите напрямую:
   ```batch
   scripts\prod-deploy.bat
   ```

#### Для пользователей Linux/macOS:
1. **Развернуть с помощью Docker Compose**:
   ```bash
   chmod +x scripts/prod-deploy.sh
   ./scripts/prod-deploy.sh
   ```

2. **Приложение будет доступно по адресу**: http://localhost

## 📚 API Документация

API документация доступна через:
- **Swagger UI**: `/swagger`
- **Scalar UI**: `/scalar`
- **OpenAPI Specification**: `/swagger/v1/swagger.json`

### Основные эндпоинты

- `POST /api/auth/login` - Вход в систему
- `POST /api/auth/register` - Регистрация
- `GET /api/documents` - Получить документы пользователя
- `POST /api/documents` - Создать документ
- `POST /api/documents/{id}/send-for-signing` - Отправить на подписание
- `POST /api/signatures/{id}/sign` - Подписать документ

## 🔧 Конфигурация

### Переменные окружения

Основные настройки в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=signatureflow;Username=user;Password=password"
  },
  "Jwt": {
    "Key": "your-secret-key",
    "Issuer": "SignatureFlow",
    "Audience": "SignatureFlow.Client"
  },
  "Authentication": {
    "Google": {
      "ClientId": "your-google-client-id",
      "ClientSecret": "your-google-client-secret"
    }
  }
}
```

### Docker переменные

```yaml
environment:
  - ConnectionStrings__DefaultConnection=Host=postgres;Database=signatureflow;Username=user;Password=password
  - Jwt__Key=your-secret-key
  - FileStorage__RootPath=/app/uploads
```

## 🧪 Тестирование

#### Для пользователей Windows:
```batch
# Обычные тесты
scripts\run-tests.bat

# Тесты с покрытием кода
scripts\run-tests-coverage.bat
```

#### Для пользователей Linux/macOS:
```bash
# Обычные тесты  
dotnet test

# Тесты с покрытием кода
dotnet test --collect:"XPlat Code Coverage"
```

## 🛠️ Доступные Windows скрипты

- `start.bat` - Главное интерактивное меню
- `scripts\setup-dev.bat` - Первоначальная настройка среды разработки
- `scripts\dev-up.bat` / `dev-down.bat` - Запуск/остановка среды разработки
- `scripts\run-api.bat` - Запуск API сервера  
- `scripts\run-frontend.bat` - Запуск frontend сервера
- `scripts\build-frontend.bat` - Сборка frontend для продакшена
- `scripts\run-tests.bat` - Запуск unit тестов
- `scripts\run-tests-coverage.bat` - Тесты с покрытием кода
- `scripts\prod-deploy.bat` - Развертывание в продакшене
- `scripts\clean.bat` - Очистка проекта от временных файлов
- `scripts\docker-logs.bat` - Просмотр логов Docker контейнеров

## 📂 Структура проекта

```
SignatureFlow/
├── src/
│   ├── SignatureFlow.Domain/
│   │   ├── Entities/           # Доменные сущности
│   │   ├── ValueObjects/       # Объекты-значения
│   │   ├── Enums/             # Перечисления
│   │   ├── Events/            # Доменные события
│   │   ├── Exceptions/        # Доменные исключения
│   │   └── Repositories/      # Интерфейсы репозиториев
│   ├── SignatureFlow.Application/
│   │   ├── Commands/          # Команды CQRS
│   │   ├── Queries/           # Запросы CQRS
│   │   ├── DTOs/              # Объекты передачи данных
│   │   ├── Services/          # Интерфейсы сервисов
│   │   ├── Mappings/          # Профили AutoMapper
│   │   └── Validators/        # Валидаторы FluentValidation
│   ├── SignatureFlow.Infrastructure/
│   │   ├── Data/              # EF DbContext и конфигурации
│   │   ├── Repositories/      # Реализации репозиториев
│   │   ├── Services/          # Реализации сервисов
│   │   └── Identity/          # ASP.NET Identity конфигурация
│   └── SignatureFlow.API/
│       ├── Controllers/       # Web API контроллеры
│       ├── Middleware/        # Middleware компоненты
│       └── Configuration/     # Конфигурация приложения
├── frontend/
│   ├── src/
│   │   ├── components/        # Vue компоненты
│   │   ├── views/            # Страницы приложения
│   │   ├── stores/           # Pinia хранилища
│   │   ├── services/         # API сервисы
│   │   ├── types/            # TypeScript типы
│   │   └── router/           # Vue Router конфигурация
│   └── public/               # Статические файлы
├── tests/
│   └── SignatureFlow.Tests/  # Модульные тесты
├── scripts/                  # Скрипты развертывания
├── nginx/                    # Конфигурация Nginx
└── docker-compose.yml        # Docker Compose конфигурация
```

## 👥 Участие в разработке

1. Форк репозитория
2. Создание feature ветки (`git checkout -b feature/AmazingFeature`)
3. Коммит изменений (`git commit -m 'Add some AmazingFeature'`)
4. Push в ветку (`git push origin feature/AmazingFeature`)
5. Создание Pull Request

## 📝 Лицензия

Этот проект лицензирован под MIT License - см. файл [LICENSE](LICENSE) для деталей.

## 📞 Поддержка

Если у вас есть вопросы или проблемы:

- Создайте [Issue](https://github.com/your-org/signatureflow/issues)
- Напишите нам: support@signatureflow.com
- Документация: [docs.signatureflow.com](https://docs.signatureflow.com)

## 🙏 Благодарности

- [ASP.NET Core](https://docs.microsoft.com/aspnet/core/) - Web framework
- [Vue.js](https://vuejs.org/) - Progressive JavaScript framework
- [Tailwind CSS](https://tailwindcss.com/) - Utility-first CSS framework
- [PostgreSQL](https://www.postgresql.org/) - Advanced open source database