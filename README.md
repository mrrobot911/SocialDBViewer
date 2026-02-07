# SocialDB Viewer

Консольное приложение для просмотра данных социальной сети с использованием чистой архитектуры и DDD.

## 🚀 Быстрый запуск

### Через Docker (всё включено)

```bash
# 1. Запустите приложение с базой данных PostgreSQL
docker-compose up --build

# 2. В новой консоли выполните:
docker exec -it socialdb-viewer dotnet SocialDBViewer.Presentation.dll "John Smith"
```

### Без Docker (локально)

```bash
# 1. Установите PostgreSQL и создайте базу:
createdb SocialDB -U postgres

# 2. Настройте пароль в секретах (обязательно!):
cd SocialDBViewer.Presentation
dotnet user-secrets init
dotnet user-secrets set "Postgres:Password" "Aa1234!"

# 3. Примените миграции:
dotnet ef database update --project ../SocialDBViewer.Infrastructure

# 4. Запустите приложение:
dotnet run -- "Jane Doe"
# или
dotnet run Jhon Dou
```

## ⚙️ Конфигурация проекта

### Пароль базы данных по умолчанию: `Aa1234!`

Для упрощения в проекте пароль на данный момент хранится не безопасно.
В следующей версии он будет вынесен в User Secrets.

## 🏗️ Архитектура проекта

### Слои приложения:
```
SocialDBViewer.Domain/           # Сущности (User, Friend, Message)
  ├── Entities/                  # Доменные модели
  ├── ValueObjects/              # FullName
  ├── Enums/                    # Gender, FriendshipStatus
  └── Common/                   # Result, Error

SocialDBViewer.Application/      # Бизнес-логика
  ├── Features/UserContext/     # Use Case: получение контекста пользователя
  ├── Common/Abstractions/      # Mediator, Request/Response
  └── Interfaces/               # Repository contracts

SocialDBViewer.Infrastructure/   # Внешние зависимости
  ├── Data/                     # DbContext, миграции
  ├── Repositories/             # EF Core реализации
  └── Services/                 # DataSeeder, DatabaseInitializer

SocialDBViewer.Presentation/     # Точка входа
  ├── Views/                    # UserView (вывод в консоль)
  ├── Program.cs                # Основная логика
  └── Конфигурация
```

## 🔧 Работа с миграциями

```bash
# Создать новую миграцию
dotnet ef migrations add InitialCreate --project SocialDBViewer.Infrastructure --startup-project SocialDBViewer.Presentation

# Применить миграции
dotnet ef database update --project SocialDBViewer.Infrastructure --startup-project SocialDBViewer.Presentation

# В Docker окружении:
docker exec -it socialdb-viewer dotnet ef database update
```

## 📊 Тестовые данные

При первом запуске с пустой базой автоматически создаются:
- 20 случайных пользователей
- 80 связей дружбы
- 120 сообщений

Для принудительной генерации удалите все записи из таблиц Users, Friends, Messages.

## 🧪 Запуск тестов

```bash
# Все тесты
dotnet test

## 📁 Послесловие

Если кодеру нечем заняться, то он начинает раскладывать файлики по папочкам и гордо называет это архитектурой.

