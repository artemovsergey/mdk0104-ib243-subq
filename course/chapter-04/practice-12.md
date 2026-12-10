---
id: 4-p12
kind: practice
number: 18
title: "Сортировка, фильтрация, поиск, пагинация"
hours: 2
prerequisites: ["4-p11"]
outcomes: ["ПК 1.2", "ПК 1.5", "ОК 2"]
sources: []
file: "course/chapter-04/practice-12.md"
planned: false
---

# Сортировка, фильтрация, поиск, пагинация

Цель: реализовать консольное приложение на .NET 10/C#, которое фильтрует, ищет, сортирует и постранично выводит журнал событий безопасности, и покрыть запросы тестами xUnit.
Требуется: .NET 10 SDK и шаблоны `console` и `xunit`.

## Пошаговая реализация

### Шаг 1. Создать решение и проекты

Создаём решение, консольное приложение и тестовый проект, связываем их ссылкой.

```bash
mkdir SecurityQuery && cd SecurityQuery
dotnet new sln -n SecurityQuery
dotnet new console -n SecurityQuery.App -o src/SecurityQuery.App
dotnet new xunit -n SecurityQuery.Tests -o tests/SecurityQuery.Tests
dotnet sln add src/SecurityQuery.App
dotnet sln add tests/SecurityQuery.Tests
dotnet add tests/SecurityQuery.Tests reference src/SecurityQuery.App
```

**Проверка:** `dotnet build`
**Ожидаемо:** `Build succeeded.` и `0 Error(s)`.

![Шаг 1](assets/screenshots/4-p12/step-1.svg)

### Шаг 2. Модель данных и детерминированный набор

Описываем запись журнала как `record` и генерируем ровно 20 событий — так тесты не зависят от случайности.

```csharp
namespace SecurityQuery.App.Domain;

public enum Severity { Low, Medium, High, Critical }

public sealed record SecurityEvent(
    int Id,
    DateTime Timestamp,
    Severity Severity,
    string Source,
    string Message);
```

```csharp
// src/SecurityQuery.App/Domain/Seed.cs
public static IReadOnlyList<SecurityEvent> Seed()
{
    var sources = new[] { "ssh", "http", "dns", "kernel" };
    var levels = Enum.GetValues<Severity>();
    return Enumerable.Range(1, 20).Select(i => new SecurityEvent(
        i,
        new DateTime(2026, 11, 3, 9, 0, 0).AddMinutes(i * 7),
        levels[i % levels.Length],
        sources[i % sources.Length],
        i % 3 == 0 ? "Failed password for root" : "Accepted"))
        .ToList();
}
```

**Проверка:** `dotnet run --project src/SecurityQuery.App` с одной строкой `Console.WriteLine($"Events: {Seed().Count()}");`
**Ожидаемо:** `Events: 20`.

### Шаг 3. Фильтрация и поиск

Собираем запрос из необязательных условий. Поиск по подстроке и сравнение источника выполняем без учёта регистра через `StringComparison.OrdinalIgnoreCase`.

```csharp
// src/SecurityQuery.App/Querying/EventQuery.cs
public static IEnumerable<SecurityEvent> Filter(
    IEnumerable<SecurityEvent> events,
    Severity? severity = null,
    string? source = null,
    string? search = null)
{
    var query = events;
    if (severity is not null)
        query = query.Where(e => e.Severity == severity);
    if (!string.IsNullOrWhiteSpace(source))
        query = query.Where(e => string.Equals(
            e.Source, source, StringComparison.OrdinalIgnoreCase));
    if (!string.IsNullOrWhiteSpace(search))
        query = query.Where(e => e.Message.Contains(
            search, StringComparison.OrdinalIgnoreCase));
    return query;
}
```

**Проверка:** вывести `EventQuery.Filter(Seed(), Severity.High, search: "failed").Count()`.
**Ожидаемо:** `Matched: 2` — условия накладываются друг на друга.

### Шаг 4. Сортировка по ключу и направлению

Ключ выбирается строкой, направление — флагом. Тай-брейк по `Id` через `ThenBy` делает порядок устойчивым.

```csharp
public static IEnumerable<SecurityEvent> Sort(
    IEnumerable<SecurityEvent> events, string key, bool desc = false)
{
    Func<SecurityEvent, object> by = key switch
    {
        "severity" => e => e.Severity,
        "source" => e => e.Source,
        "time" => e => e.Timestamp,
        _ => e => e.Id
    };
    return desc
        ? events.OrderByDescending(by).ThenBy(e => e.Id)
        : events.OrderBy(by).ThenBy(e => e.Id);
}
```

**Проверка:** вывести первую запись `EventQuery.Sort(Seed(), "severity", desc: true).First()`.
**Ожидаемо:** `First: Critical (Id=3)`.

### Шаг 5. Пагинация с метаданными

Возвращаем не просто список, а страницу с номером, размером, общим числом записей и числом страниц. Некорректные аргументы отсекаем исключением.

```csharp
public sealed record Page<T>(IReadOnlyList<T> Items, int Number, int Size)
{
    public required int Total { get; init; }
    public int Pages => (int)Math.Ceiling(Total / (double)Size);
}
```

```csharp
public static Page<SecurityEvent> Paginate(
    IEnumerable<SecurityEvent> events, int page, int size)
{
    ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
    ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
    var all = events.ToList();
    var items = all.Skip((page - 1) * size).Take(size).ToList();
    return new Page<SecurityEvent>(items, page, size)
    {
        Total = all.Count
    };
}
```

**Проверка:** `dotnet run --project src/SecurityQuery.App` для `Paginate(Seed(), 2, 5)` с выводом `page.Number`, `page.Pages`, `page.Items.First().Id`, `page.Items.Last().Id`, `page.Total`.
**Ожидаемо:** `Page 2 of 4, items 6..10 of 20`.

![Шаг 5](assets/screenshots/4-p12/step-5.svg)

### Шаг 6. Тесты xUnit

Проверяем не только успешные сценарии, но и границы: регистр поиска, пустую страницу, остаток на последней странице.

```csharp
public class EventQueryTests
{
    private static readonly IReadOnlyList<SecurityEvent> Data = Seed();

    [Fact]
    public void Filter_BySeverity_ReturnsOnlyMatching()
    {
        var result = EventQuery.Filter(Data, Severity.High);
        Assert.All(result, e => Assert.Equal(Severity.High, e.Severity));
    }

    [Fact]
    public void Search_IsCaseInsensitive()
    {
        var lower = EventQuery.Filter(Data, search: "failed");
        var upper = EventQuery.Filter(Data, search: "FAILED");
        Assert.Equal(lower.Select(e => e.Id), upper.Select(e => e.Id));
    }

    [Fact]
    public void Sort_BySeverityDesc_StartsWithCritical()
    {
        var first = EventQuery.Sort(Data, "severity", desc: true).First();
        Assert.Equal(Severity.Critical, first.Severity);
    }

    [Fact]
    public void Paginate_OutOfRange_ReturnsEmpty()
    {
        var page = EventQuery.Paginate(Data, 99, 5);
        Assert.Empty(page.Items);
        Assert.Equal(20, page.Total);
    }

    [Fact]
    public void Paginate_LastPage_HasRemainder()
    {
        var page = EventQuery.Paginate(Data, 4, 6);
        Assert.Equal(2, page.Items.Count);
        Assert.Equal(4, page.Pages);
    }
}
```

**Проверка:** `dotnet test`
**Ожидаемо:** `Passed! - Failed: 0, Passed: 5, Skipped: 0, Total: 5`.

![Шаг 6](assets/screenshots/4-p12/step-6.svg)

## Варианты заданий

| № | Набор данных | Что изменить |
|---|---|---|
| 1 | Журнал SSH-входов | фильтр по диапазону дат |
| 2 | HTTP-логи сервера | поиск по коду ответа |
| 3 | Заявки helpdesk | поиск по теме и тексту |
| 4 | Каталог товаров | сортировка по цене и названию |
| 5 | Список студентов | пагинация по 10 записей |
| 6 | Журнал аудита ФС | фильтр по типу операции |
| 7 | Реестр процессов | сортировка по памяти |
| 8 | Список CVE | фильтр по CVSS и поиск по CVE-ID |
| 9 | Каталог библиотеки | сортировка по автору и году |
| 10 | Расписание занятий | фильтр по группе и дню |
| 11 | Складские остатки | поиск по артикулу |
| 12 | Заказы магазина | фильтр по статусу и сумме |
| 13 | Контакты CRM | поиск по имени и городу |
| 14 | Почтовые сообщения | сортировка по дате и пагинация |
| 15 | Сетевые пакеты | фильтр по протоколу и порту |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Сборка решения, структура проектов и ссылки между ними | 10 |
| Модель данных и детерминированная генерация набора | 10 |
| Фильтрация и поиск без учёта регистра | 15 |
| Сортировка по ключу, направлению и устойчивый порядок | 15 |
| Пагинация: метаданные, границы, пустая страница | 15 |
| Тесты xUnit: успешные и граничные сценарии | 25 |
| Стиль: именование, форматирование, отсутствие дублирования | 10 |
| **Итого** | **100** |

## Источники

- [LINQ в C#](https://learn.microsoft.com/dotnet/csharp/linq/)
- [Unit testing C# with xUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test)
- [xUnit.net: Getting Started](https://xunit.net/docs/getting-started)

Дата сверки источников: 10.12.2026.
