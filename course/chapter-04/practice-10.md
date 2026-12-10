---
id: 4-p10
kind: practice
number: 16
title: "Конфигурирование базы данных"
hours: 2
prerequisites: ["4-p9"]
outcomes: ["ПК 1.2", "ОК 2"]
sources: []
file: "course/chapter-04/practice-10.md"
planned: false
---

# Конфигурирование базы данных

**МДК 01.04 «Системное программирование»** · 09.02.07 · ИБ-243 · 3 курс · 2 часа

**Цель.** Подключить консольное приложение .NET 10 к базе SQLite через конфигурацию, вынести строку подключения из кода и покрыть работу с базой тестами xUnit.

**Что понадобится:** SDK .NET 10, редактор кода, терминал.

## Пошаговая реализация

### Шаг 1. Создаём решение и проекты

Создаём консольный проект, тестовый проект и связываем их.

```bash
dotnet new sln -n EventLog
dotnet new console -n EventLog -o src/EventLog
dotnet new xunit -n EventLog.Tests -o tests/EventLog.Tests
dotnet sln add src/EventLog/EventLog.csproj \
  tests/EventLog.Tests/EventLog.Tests.csproj
dotnet add tests/EventLog.Tests/EventLog.Tests.csproj \
  reference src/EventLog/EventLog.csproj
```

**Проверка:** `dotnet test`.

**Ожидаемо:** решение собирается, шаблонный тест `UnitTest1` пройден (`Failed: 0, Passed: 1`).

### Шаг 2. Выносим строку подключения в конфигурацию

Подключаем пакеты конфигурации и читаем настройки из JSON и переменных окружения.

```bash
dotnet add src/EventLog package Microsoft.Extensions.Configuration.Json
dotnet add src/EventLog package \
  Microsoft.Extensions.Configuration.EnvironmentVariables
dotnet add src/EventLog package Microsoft.Extensions.Configuration.Binder
```

`src/EventLog/appsettings.json`:

```json
{
  "Database": {
    "ConnectionString": "Data Source=eventlog.db"
  }
}
```

В `EventLog.csproj` копируем настройки в каталог сборки:

```xml
<ItemGroup>
  <None Update="appsettings*.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

`src/EventLog/Settings.cs`:

```csharp
using Microsoft.Extensions.Configuration;

public sealed record DatabaseOptions(string ConnectionString);

public static class Settings
{
    public static DatabaseOptions Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

        return config.GetSection("Database").Get<DatabaseOptions>()
            ?? throw new InvalidOperationException(
                "Секция Database не настроена");
    }
}
```

`Program.cs` пока выводит строку подключения:

```csharp
var options = Settings.Load();
Console.WriteLine(options.ConnectionString);
```

**Проверка:**

```bash
dotnet run --project src/EventLog
Database__ConnectionString="Data Source=override.db" \
  dotnet run --project src/EventLog
```

В PowerShell: `$env:Database__ConnectionString="Data Source=override.db"; dotnet run --project src/EventLog`.

**Ожидаемо:** первый запуск печатает `Data Source=eventlog.db`, второй — `Data Source=override.db`: переменная окружения перекрывает JSON.

![Шаг 2](assets/screenshots/4-p10/step-2.svg)

### Шаг 3. Подключаем SQLite и создаём схему

```bash
dotnet add src/EventLog package Microsoft.Data.Sqlite
```

`src/EventLog/EventStore.cs`:

```csharp
using Microsoft.Data.Sqlite;

public sealed class EventStore(string connectionString)
{
    public void Initialize()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS event_log (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                message TEXT NOT NULL,
                created_at TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }
}
```

`Program.cs`:

```csharp
var options = Settings.Load();
var store = new EventStore(options.ConnectionString);
store.Initialize();
Console.WriteLine($"База готова: {options.ConnectionString}");
```

**Проверка:** `dotnet run --project src/EventLog`.

**Ожидаемо:** сообщение «База готова», в корне репозитория появился файл `eventlog.db`.

### Шаг 4. Пишем и читаем записи параметризованно

Добавляем в `EventStore` два метода.

```csharp
public long Add(string message)
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();
    using var command = connection.CreateCommand();
    command.CommandText = """
        INSERT INTO event_log (message, created_at)
        VALUES ($message, $createdAt);
        SELECT last_insert_rowid();
        """;
    command.Parameters.AddWithValue("$message", message);
    command.Parameters.AddWithValue(
        "$createdAt", DateTime.UtcNow.ToString("O"));
    return (long)command.ExecuteScalar()!;
}

public IReadOnlyList<string> GetAll()
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();
    using var command = connection.CreateCommand();
    command.CommandText = "SELECT message FROM event_log ORDER BY id;";
    using var reader = command.ExecuteReader();
    var result = new List<string>();
    while (reader.Read())
        result.Add(reader.GetString(0));
    return result;
}
```

В `Program.cs` добавляем:

```csharp
store.Add("первая запись");
store.Add("вторая запись");
Console.WriteLine(string.Join(", ", store.GetAll()));
```

**Проверка:** `dotnet run --project src/EventLog`.

**Ожидаемо:** выводится `первая запись, вторая запись`; повторный запуск печатает уже четыре записи, потому что база сохраняется между запусками.

![Шаг 4](assets/screenshots/4-p10/step-4.svg)

### Шаг 5. Покрываем хранилище тестами xUnit

Каждый тест получает свою временную базу, поэтому тесты не зависят друг от друга.

`tests/EventLog.Tests/EventStoreTests.cs`:

```csharp
using Microsoft.Data.Sqlite;

public sealed class EventStoreTests : IDisposable
{
    private readonly string _path =
        Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
    private readonly EventStore _store;

    public EventStoreTests() => _store = new EventStore($"Data Source={_path}");

    [Fact]
    public void Initialize_CreatesEmptyTable()
    {
        _store.Initialize();
        Assert.Empty(_store.GetAll());
    }

    [Fact]
    public void Add_ReturnsGrowingIds()
    {
        _store.Initialize();
        Assert.Equal(1L, _store.Add("первая"));
        Assert.Equal(2L, _store.Add("вторая"));
        Assert.Equal(new[] { "первая", "вторая" }, _store.GetAll());
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_path);
    }
}
```

**Проверка:** `dotnet test`.

**Ожидаемо:** `Failed: 0, Passed: 3` — шаблонный тест и два новых.

### Шаг 6. Добавляем профиль окружения и секреты

Строка подключения к рабочей базе не должна лежать в репозитории. Инициализируем user secrets и профиль Development.

```bash
dotnet add src/EventLog package Microsoft.Extensions.Configuration.UserSecrets
dotnet user-secrets init --project src/EventLog
dotnet user-secrets set "Database:ConnectionString" \
  "Data Source=dev.db" --project src/EventLog
```

`src/EventLog/appsettings.Development.json`:

```json
{
  "Database": {
    "ConnectionString": "Data Source=profile.db"
  }
}
```

Меняем начало `Settings.Load()`:

```csharp
var environment =
    Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .AddJsonFile($"appsettings.{environment}.json", optional: true)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();
```

**Проверка:**

```bash
dotnet test
DOTNET_ENVIRONMENT=Development dotnet run --project src/EventLog
Database__ConnectionString="Data Source=final.db" \
  dotnet run --project src/EventLog
```

**Ожидаемо:** тесты зелёные; второй запуск печатает `Data Source=dev.db` (секреты перекрыли профиль Development), третий — `Data Source=final.db` (переменная окружения главнее всех).

![Шаг 6](assets/screenshots/4-p10/step-6.svg)

## Варианты заданий

| № | Предметная область | Таблица | Обязательная операция |
|---|---|---|---|
| 1 | Библиотека | `books(id, title, author, year)` | поиск книг автора |
| 2 | Расписание | `lessons(id, subject, room, starts_at)` | занятия на неделю |
| 3 | Склад | `items(id, name, quantity, price)` | изменение остатка |
| 4 | Аптека | `medicines(id, name, expiry_date, stock)` | просроченные упаковки |
| 5 | Погода | `observations(id, city, temperature, observed_at)` | средняя температура города |
| 6 | Кинотека | `films(id, title, genre, rating)` | топ-5 по рейтингу |
| 7 | Журнал группы | `students(id, full_name, grade)` | средний балл |
| 8 | Мониторинг | `servers(id, host, cpu_percent, checked_at)` | последний замер сервера |
| 9 | Финансы | `expenses(id, category, amount, paid_at)` | сумма по категории |
| 10 | Спортзал | `visits(id, client, visited_at, duration_min)` | суммарные минуты |
| 11 | Кафе | `orders(id, dish, price, created_at)` | выручка за день |
| 12 | Автопарк | `cars(id, plate, mileage)` | автомобиль с наибольшим пробегом |
| 13 | Логи приложения | `events(id, level, message, created_at)` | фильтр по уровню |
| 14 | Заметки | `notes(id, title, tag, created_at)` | поиск по тегу |
| 15 | Курсы валют | `rates(id, currency, rate, fetched_at)` | последний курс валюты |

В каждом варианте: своя таблица вместо `event_log`, параметризованные `Add` и `GetAll`, минимум два теста xUnit с изолированной базой, строка подключения из конфигурации.

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Шаги 1–6 выполнены, приложение запускается | 25 |
| Строка подключения в конфигурации, приоритет источников показан | 15 |
| Схема создаётся автоматически, SQL параметризован | 15 |
| Тесты xUnit изолированы и покрывают запись и чтение | 20 |
| Вариант задания реализован (таблица + 2 теста) | 15 |
| Отчёт: 3 скриншота и вывод команд | 10 |
| **Итого** | **100** |

## Источники

1. Configuration in .NET. — URL: https://learn.microsoft.com/en-us/dotnet/core/extensions/configuration
2. Microsoft.Data.Sqlite. — URL: https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/
3. Unit testing C# with xUnit. — URL: https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit

Дата обращения: 10.12.2026.
