# TimescaleData API

WebAPI-приложение (.NET 8) для работы с timescale-данными результатов обработки.

## Стек технологий

- **.NET 8** - рантайм
- **ASP.NET Core Minimal APIs** - легковесные эндпоинты повышенной производительности
- **Central Package Management (CPM)** - централизованное управление NuGet-пакетами
- **Entity Framework Core 8** - ORM
- **PostgreSQL** - база данных (Npgsql)
- **Scalar** - современный интерактивный интерфейс API документации
- **xUnit + FluentAssertions + Moq** - модульное тестирование

## Структура проекта

```
TimescaleData/
├── src/
│   ├── TimescaleData.Api/             # Хост API (настройка, эндпоинты Minimal API)
│   ├── TimescaleData.Application/     # Бизнес-логика (службы, DTO, валидация)
│   ├── TimescaleData.Domain/          # Доменные модели (сущности базы данных)
│   └── TimescaleData.Infrastructure/  # Доступ к данным (EF Core, контекст БД, репозитории)
├── tests/
│   └── TimescaleData.Application.Tests/  # Unit-тесты
├── Directory.Build.props              # Глобальные параметры сборки проектов
├── Directory.Packages.props           # Централизованное управление версиями пакетов
└── Directory.Build.targets            # Общие цели сборки
```

## Быстрый старт

### 1. Настройка PostgreSQL

Создайте базу данных и обновите строку подключения в `src/TimescaleData.Api/appsettings.json` под ключом `"PostgreSQL"`:

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=timescaledata;Username=postgres;Password=postgres"
  }
}
```

### 2. Запуск

```bash
dotnet run --project src/TimescaleData.Api
```

Миграции применяются автоматически при запуске приложения.

### 3. Интерактивная документация Scalar

После запуска перейдите в браузере по адресу:
`http://localhost:5000/docs`

---

## API Endpoints (RESTful)

### `POST /api/files`
Загрузка CSV-файла (тип содержимого `multipart/form-data`). Возвращает статус `201 Created` со ссылкой на результат в заголовке `Location`.

**Формат CSV:**
```csv
Date;ExecutionTime;Value
2024-01-15T10:30:00.0000Z;1.5;100.25
2024-01-15T11:00:00.0000Z;2.3;200.50
```

**Валидация:**
- Дата: `2000-01-01` ≤ Date ≤ текущее время
- ExecutionTime ≥ 0
- Value ≥ 0
- Количество строк: от 1 до 10 000
- Все поля обязательны для заполнения

### `GET /api/results`
Получение списка агрегированных результатов с фильтрацией:
- `fileName` - имя файла
- `minDate` / `maxDate` - диапазон даты первой операции
- `minAverageValue` / `maxAverageValue` - диапазон среднего значения
- `minAverageExecutionTime` / `maxAverageExecutionTime` - диапазон среднего времени выполнения

### `GET /api/results/{fileName}`
Получение агрегированного результата конкретного файла по его имени.

### `GET /api/files/{fileName}/values`
Получение последних 10 записей со значениями по имени файла, отсортированных по Date по убыванию.

### `DELETE /api/files/{fileName}`
Удаление агрегированного результата и всех детальных записей значений для указанного файла (возвращает `204 NoContent`).

---

## Тесты

Запуск модульных тестов:
```bash
dotnet test
```
