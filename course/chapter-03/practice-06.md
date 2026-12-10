---
id: 3-p6
kind: practice
number: 11
title: "Создание и управление потоками"
hours: 2
prerequisites: ["3-l4"]
outcomes: ["ПК 1.2", "ПК 1.3", "ОК 2"]
sources: []
file: "course/chapter-03/practice-06.md"
planned: false
---

# Создание и управление потоками

МДК 01.04 «Системное программирование», 09.02.07, группа ИБ-243, 3 курс, 2 часа.
**Стек:** .NET 10, C#, xUnit.
**Цель:** запускать потоки, защищать общие данные, ограничивать параллелизм и проверять код тестами.

## Пошаговая реализация

### Шаг 1. Создаём решение и проекты

Создаём solution, консольное приложение и тестовый проект xUnit; тесты ссылаются на приложение.

```bash
dotnet new sln -n ThreadsDemo
dotnet new console -n ThreadsDemo -o src/ThreadsDemo
dotnet new xunit -n ThreadsDemo.Tests -o tests/ThreadsDemo.Tests
dotnet sln add src/ThreadsDemo/ThreadsDemo.csproj \
  tests/ThreadsDemo.Tests/ThreadsDemo.Tests.csproj
dotnet add tests/ThreadsDemo.Tests/ThreadsDemo.Tests.csproj \
  reference src/ThreadsDemo/ThreadsDemo.csproj
```

**Проверка:** `dotnet test`
**Ожидаемо:** `Passed! - Failed: 0, Passed: 1` — шаблонный тест `UnitTest1` проходит.

![Шаг 1](assets/screenshots/3-p6/step-1.svg)

### Шаг 2. Запускаем поток через Thread

Поток выполняет цикл, `main` ждёт его через `Join`, поэтому строки не перемешиваются.

```csharp
var worker = new Thread(() =>
{
    for (var i = 1; i <= 3; i++)
    {
        Console.WriteLine($"worker: {i}");
        Thread.Sleep(200);
    }
});
worker.Start();
worker.Join();
```

**Проверка:** `dotnet run --project src/ThreadsDemo`
**Ожидаемо:** `worker: 1`, `worker: 2`, `worker: 3` строго по порядку.

### Шаг 3. Защищаем общий счётчик

Четыре потока меняют одно поле; `Interlocked.Increment` делает операцию атомарной.

```csharp
namespace ThreadsDemo;

public sealed class Counter
{
    private int _value;
    public int Value => Volatile.Read(ref _value);
    public void Increment() => Interlocked.Increment(ref _value);
}
```

```csharp
using ThreadsDemo;

var counter = new Counter();
var threads = Enumerable.Range(0, 4).Select(_ => new Thread(() =>
{
    for (var i = 0; i < 100_000; i++) counter.Increment();
})).ToList();

threads.ForEach(t => t.Start());
threads.ForEach(t => t.Join());
Console.WriteLine($"counter: {counter.Value}");
```

**Проверка:** запустите три раза; затем замените `Interlocked.Increment` на `_value++`.
**Ожидаемо:** с `Interlocked` всегда `counter: 400000`; с `_value++` результат меньше и каждый раз разный — гонка данных.

![Шаг 3](assets/screenshots/3-p6/step-3.svg)

### Шаг 4. Переходим на Task

`Task.Run` отдаёт работу пулу потоков, `Task.WhenAll` ждёт все задачи; задержки идут параллельно.

```csharp
using System.Diagnostics;

var sw = Stopwatch.StartNew();
var tasks = Enumerable.Range(1, 4).Select(id => Task.Run(async () =>
{
    await Task.Delay(500 * id);
    Console.WriteLine($"task {id}: {sw.ElapsedMilliseconds} ms");
}));
await Task.WhenAll(tasks);
```

**Проверка:** `dotnet run --project src/ThreadsDemo`
**Ожидаемо:** около 2000 ms вместо 5000; задачи завершаются примерно на 500, 1000, 1500 и 2000 ms.

### Шаг 5. Ограничиваем параллелизм и отменяем работу

`SemaphoreSlim(2)` пропускает не больше двух задач, `CancellationTokenSource` останавливает цикл.

```csharp
using var gate = new SemaphoreSlim(2);
using var cts = new CancellationTokenSource(700);

try
{
    await Parallel.ForEachAsync(Enumerable.Range(1, 6),
        new ParallelOptions { CancellationToken = cts.Token },
        async (id, token) =>
        {
            await gate.WaitAsync(token);
            try
            {
                Console.WriteLine($"start {id}");
                await Task.Delay(300, token);
                Console.WriteLine($"end {id}");
            }
            finally { gate.Release(); }
        });
}
catch (OperationCanceledException) { Console.WriteLine("cancelled"); }
```

**Проверка:** `dotnet run --project src/ThreadsDemo`
**Ожидаемо:** между `start 1` и `start 2` нет третьего `start`; через ~700 ms печатается `cancelled`, у последних задач нет `end`.

### Шаг 6. Закрепляем тестами xUnit

Удалите `UnitTest1.cs` и добавьте `CounterTests.cs`: один тест ловит гонку, второй проверяет отмену.

```csharp
using ThreadsDemo;
using Xunit;

public class CounterTests
{
    [Fact]
    public void Increment_IsThreadSafe()
    {
        var counter = new Counter();
        Parallel.For(0, 8, _ =>
        {
            for (var i = 0; i < 50_000; i++) counter.Increment();
        });
        Assert.Equal(400_000, counter.Value);
    }

    [Fact]
    public async Task Delay_IsCancelled()
    {
        using var cts = new CancellationTokenSource(50);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => Task.Delay(1_000, cts.Token));
    }
}
```

**Проверка:** `dotnet test`
**Ожидаемо:** `Passed! - Failed: 0, Passed: 2, Skipped: 0`.

![Шаг 6](assets/screenshots/3-p6/step-6.svg)

## Варианты заданий

| № | Задание | Проверка |
|---|---------|----------|
| 1 | 10 потоков `Thread`, сумма после `Join` | сумма верна |
| 2 | Время 4 потоков против цикла (`Stopwatch`) | замер выведен |
| 3 | Гонка на `_value++`, затем `lock` | нет потерь |
| 4 | Замена `lock` на `Interlocked` | итог совпал |
| 5 | 5 задач через `SemaphoreSlim(2)` | не более 2 параллельно |
| 6 | Отмена задачи через `CancellationTokenSource` | есть исключение отмены |
| 7 | Producer/consumer на `BlockingCollection<int>` | все элементы обработаны |
| 8 | То же на `Channel<int>` | порядок и полнота |
| 9 | Сравнить `Task.Run` и `new Thread` | вывод `CurrentManagedThreadId` |
| 10 | Обработка массива через `Parallel.For` | результат без гонок |
| 11 | `Parallel.ForEachAsync` с `MaxDegreeOfParallelism = 4` | лимит соблюдён |
| 12 | Deadlock на двух `lock` и исправление порядком | приложение не висит |
| 13 | Запись в `ConcurrentBag<int>` из потоков | число элементов верное |
| 14 | Фоновый цикл на `PeriodicTimer` с отменой | чистый выход |
| 15 | Тест отмены `Task.Delay` через `Assert.ThrowsAnyAsync` | тест зелёный |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Шаги 1–6 выполнены, решение собирается | 30 |
| Потоки и синхронизация корректны, гонок нет | 20 |
| Ограничение параллелизма и отмена работают | 15 |
| Тесты xUnit проходят и ловят гонку | 20 |
| Один вариант задания выполнен и защищён | 10 |
| Код читаем: имена, форматирование, нет `async void` | 5 |

## Источники

1. Microsoft Learn. System.Threading.Thread. https://learn.microsoft.com/dotnet/api/system.threading.thread
2. Microsoft Learn. Task-based asynchronous pattern (TAP). https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap
3. xUnit.net. Getting started with xUnit.net. https://xunit.net/docs/getting-started/netcore/cmdline

Дата сверки источников: 10.12.2026.
