---
id: 3-p8
kind: practice
number: 13
title: "Использование Task и async/await"
hours: 2
prerequisites: ["3-p7"]
outcomes: ["ПК 1.2", "ПК 1.3", "ОК 2"]
sources: []
file: "course/chapter-03/practice-08.md"
planned: false
---

# Использование Task и async/await

**Цель.** Освоить асинхронную модель TAP: `Task`, `Task<T>`, `async`/`await`, параллельный запуск, обработку исключений, отмену и тесты.

**Оборудование.** .NET 10 SDK, C# 14, xUnit, терминал. **Время.** 2 часа.

## Пошаговая реализация

### Шаг 1. Создание решения и проектов

Создаём консольный проект, тестовый проект xUnit и связываем их в решение.

```bash
dotnet new console -n AsyncDemo -f net10.0
dotnet new xunit -n AsyncDemo.Tests -f net10.0
dotnet new sln -n AsyncDemo
dotnet sln add AsyncDemo AsyncDemo.Tests
dotnet add AsyncDemo.Tests reference AsyncDemo
```

**Проверка:** `dotnet build`
**Ожидаемо:** `Build succeeded`, 0 ошибок.

![Шаг 1](assets/screenshots/3-p8/step-1.svg)

### Шаг 2. Первый асинхронный метод

`Task.Delay` имитирует ввод-вывод: поток не блокируется, `await` возвращает управление вызывающему.

```csharp
// AsyncDemo/DataService.cs
namespace AsyncDemo;

public sealed class DataService
{
    public async Task<string> FetchAsync(int id, CancellationToken ct)
    {
        await Task.Delay(300, ct); // имитация ввода-вывода
        return $"data-{id}";
    }
}
```

```csharp
// AsyncDemo/Program.cs
using AsyncDemo;

var service = new DataService();
string result = await service.FetchAsync(1, CancellationToken.None);
Console.WriteLine(result);
```

**Проверка:** `dotnet run --project AsyncDemo`
**Ожидаемо:** через ~0,3 с строка `data-1`.

### Шаг 3. Последовательно и параллельно

Задачи стартуют до первого `await`, поэтому их можно запустить вместе.

```csharp
using System.Diagnostics;

var sw = Stopwatch.StartNew();
await service.FetchAsync(1, CancellationToken.None);
await service.FetchAsync(2, CancellationToken.None);
Console.WriteLine($"sequential: {sw.ElapsedMilliseconds} ms");

sw.Restart();
Task<string> first = service.FetchAsync(1, CancellationToken.None);
Task<string> second = service.FetchAsync(2, CancellationToken.None);
await Task.WhenAll(first, second);
Console.WriteLine($"parallel: {sw.ElapsedMilliseconds} ms");
```

**Проверка:** `dotnet run --project AsyncDemo`
**Ожидаемо:** `sequential` ≈ 600 мс, `parallel` ≈ 300 мс.

![Шаг 3](assets/screenshots/3-p8/step-3.svg)

### Шаг 4. Исключения в async-методах

Добавим проверку входа в `FetchAsync`:

```csharp
public async Task<string> FetchAsync(int id, CancellationToken ct)
{
    await Task.Delay(300, ct);
    if (id < 0)
        throw new ArgumentOutOfRangeException(nameof(id));
    return $"data-{id}";
}
```

```csharp
try
{
    await service.FetchAsync(-1, CancellationToken.None);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"caught: {ex.GetType().Name}");
}

Task<string> bad = service.FetchAsync(-2, CancellationToken.None);
try
{
    await Task.WhenAll(bad);
}
catch
{
    foreach (Exception ex in bad.Exception!.InnerExceptions)
        Console.WriteLine($"observed: {ex.GetType().Name}");
}
```

**Проверка:** `dotnet run --project AsyncDemo`
**Ожидаемо:** `caught: ArgumentOutOfRangeException` и `observed: ArgumentOutOfRangeException`. `await` пробрасывает первое исключение, а `Task.Exception` хранит `AggregateException` со всеми.

### Шаг 5. Отмена через CancellationToken

`CancellationTokenSource` отменяет операцию по таймеру или вручную.

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
try
{
    await service.FetchAsync(5, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("operation cancelled");
}
Console.WriteLine($"cancelled: {cts.IsCancellationRequested}");
```

**Проверка:** `dotnet run --project AsyncDemo`
**Ожидаемо:** через ~100 мс `operation cancelled` и `cancelled: True`.

### Шаг 6. Тесты xUnit

Асинхронный тест возвращает `Task`, а фреймворк сам ждёт его завершения.

```csharp
// AsyncDemo.Tests/DataServiceTests.cs
using AsyncDemo;

namespace AsyncDemo.Tests;

public sealed class DataServiceTests
{
    private readonly DataService _service = new();

    [Fact]
    public async Task FetchAsync_ReturnsData()
    {
        string result = await _service.FetchAsync(7, CancellationToken.None);
        Assert.Equal("data-7", result);
    }

    [Fact]
    public async Task FetchAsync_Throws_OnNegativeId()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _service.FetchAsync(-1, CancellationToken.None));
    }

    [Fact]
    public async Task FetchAsync_IsCancelled()
    {
        using var cts = new CancellationTokenSource(50);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.FetchAsync(1, cts.Token));
    }
}
```

**Проверка:** `dotnet test`
**Ожидаемо:** `Passed! - Failed: 0, Passed: 3`.

![Шаг 6](assets/screenshots/3-p8/step-6.svg)

## Варианты заданий

| № | Тема | Задание | Асинхронный акцент |
|---|------|---------|--------------------|
| 1 | Загрузчик файлов | Читать 5 файлов через `File.ReadAllTextAsync` | `Task.WhenAll` |
| 2 | HTTP-проверка | `HttpClient.GetStringAsync` для 3 URL | `Task<T>` |
| 3 | Сканер каталога | Асинхронно прочитать файлы каталога | `SemaphoreSlim(4)` |
| 4 | Конвейер данных | Стадии: загрузка → разбор → вывод | цепочка `await` |
| 5 | Таймаут запроса | Отменить операцию через 2 с | `CancellationToken` |
| 6 | Повтор с backoff | Retry 3 раза с паузой | цикл + `try/catch` |
| 7 | Кэш результатов | `ConcurrentDictionary` + `Lazy<Task<T>>` | дедупликация |
| 8 | Первый ответ | Гонка двух источников данных | `Task.WhenAny` |
| 9 | Лимит параллелизма | 10 задач, не более 3 одновременно | `SemaphoreSlim` |
| 10 | Отчёт о прогрессе | Передавать процент выполнения | `IProgress<T>` |
| 11 | Асинхронная очередь | Производитель и потребитель | `Channel<string>` |
| 12 | Агрегатор ошибок | Собрать все сбои из группы задач | `AggregateException` |
| 13 | Таймер-монитор | Периодический опрос состояния | `PeriodicTimer` |
| 14 | Async-стрим | Генерировать данные потоком | `IAsyncEnumerable<string>` |
| 15 | Свой сервис | Метод на `TaskCompletionSource<T>` | `TaskCompletionSource<T>` |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|----------|-------|
| Проекты созданы, решение собирается (шаги 1–2) | 15 |
| Последовательный и параллельный запуск с замерами (шаг 3) | 15 |
| Обработка исключений и `WhenAll` (шаг 4) | 15 |
| Отмена через `CancellationToken` (шаг 5) | 15 |
| Три теста xUnit проходят (шаг 6) | 20 |
| Вариант задания реализован и защищён | 10 |
| Качество кода: без `.Result`/`.Wait()`, без `async void`, имена по стилю C# | 10 |
| **Итого** | **100** |

## Источники

1. Asynchronous programming with async and await. — URL: https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/
2. Task-based asynchronous pattern (TAP). — URL: https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap
3. Getting started with xUnit.net. — URL: https://xunit.net/docs/getting-started/

Дата обращения: 10.12.2026.
