---
id: 3-p7
kind: practice
number: 12
title: "Синхронизация потоков (lock, Monitor, Mutex)"
hours: 2
prerequisites: ["3-p6"]
outcomes: ["ПК 1.2", "ПК 1.3", "ОК 2"]
sources: []
file: "course/chapter-03/practice-07.md"
planned: false
---

# Синхронизация потоков (lock, Monitor, Mutex)

**Цель:** защитить общие данные от гонок (race condition) в C# и проверить синхронизацию тестами xUnit.
**Стек:** .NET 10 SDK, C#, xUnit. **Время:** 2 часа.

## Пошаговая реализация

### Шаг 1. Создание проектов

Создаём решение, консольное приложение и тестовый проект xUnit, затем связываем их.

```bash
dotnet new sln -n ThreadSync
dotnet new console -n ThreadSync
dotnet new xunit -n ThreadSync.Tests
dotnet sln add ThreadSync ThreadSync.Tests
dotnet add ThreadSync.Tests reference ThreadSync
```

**Проверка:** `dotnet build`

**Ожидаемо:** `Build succeeded.` с нулём ошибок.

### Шаг 2. Гонка данных (race condition)

В `ThreadSync/Program.cs` запускаем миллион инкрементов в параллель без защиты.

```csharp
int counter = 0;
Parallel.For(0, 1_000_000, _ => counter++);
Console.WriteLine($"counter = {counter}");
```

**Проверка:** `dotnet run --project ThreadSync` (несколько раз).

**Ожидаемо:** `counter` меньше `1000000`, и результат меняется от запуска к запуску.

![Шаг 2](assets/screenshots/3-p7/step-2.svg)

### Шаг 3. Защита через lock

Оборачиваем критическую секцию в `lock`.

```csharp
object gate = new();
int counter = 0;

Parallel.For(0, 1_000_000, _ =>
{
    lock (gate)
    {
        counter++;
    }
});
Console.WriteLine($"counter = {counter}");
```

**Проверка:** `dotnet run --project ThreadSync`.

**Ожидаемо:** всегда `counter = 1000000`.

### Шаг 4. Monitor: TryEnter с таймаутом

`lock` разворачивается в `Monitor.Enter/Exit`. Проверяем неблокирующий захват, пока другой поток держит монитор.

```csharp
object gate = new();

var worker = new Thread(() =>
{
    Monitor.Enter(gate);
    try { Thread.Sleep(200); }
    finally { Monitor.Exit(gate); }
});
worker.Start();
Thread.Sleep(50);

bool free = Monitor.TryEnter(gate, 100);
Console.WriteLine(free ? "lock свободен" : "lock занят");
if (free) Monitor.Exit(gate);
worker.Join();
```

**Проверка:** `dotnet run --project ThreadSync`.

**Ожидаемо:** `lock занят` — рабочий поток держит монитор 200 мс.

![Шаг 4](assets/screenshots/3-p7/step-4.svg)

### Шаг 5. Mutex между процессами

Named `Mutex` работает не только между потоками, но и между процессами.

```csharp
using var mutex = new Mutex(false, "Global\\ThreadSyncDemo");
for (int i = 0; i < 5; i++)
{
    mutex.WaitOne();
    try
    {
        Console.WriteLine($"[{Environment.ProcessId}] entered");
        Thread.Sleep(300);
    }
    finally
    {
        mutex.ReleaseMutex();
    }
}
```

**Проверка:** запустите `dotnet run --project ThreadSync` в двух терминалах одновременно.

**Ожидаемо:** строки `entered` появляются по одной с интервалом около 300 мс, без наложений.

### Шаг 6. Тесты xUnit

Выносим счётчик в класс и проверяем защиту тестом.

```csharp
namespace ThreadSync;

public sealed class LockedCounter
{
    private readonly object _gate = new();
    private int _value;

    public int Value => _value;
    public void Increment()
    {
        lock (_gate) { _value++; }
    }
}
```

```csharp
using ThreadSync;

public class CounterTests
{
    [Fact]
    public void Lock_ProtectsCounter()
    {
        var counter = new LockedCounter();
        Parallel.For(0, 100_000, _ => counter.Increment());
        Assert.Equal(100_000, counter.Value);
    }
}
```

**Проверка:** `dotnet test`

**Ожидаемо:** `Passed! - Failed: 0, Passed: 1`.

![Шаг 6](assets/screenshots/3-p7/step-6.svg)

## Варианты заданий

| № | Вариант | Что реализовать | Примитив |
|---|---|---|---|
| 1 | Банковский счёт | списания без отрицательного баланса | lock |
| 2 | Кэш настроек | много читателей, редкая запись | ReaderWriterLockSlim |
| 3 | Очередь задач | producer-consumer с ожиданием | Monitor.Wait/Pulse |
| 4 | Пул соединений | не больше 3 соединений сразу | SemaphoreSlim |
| 5 | Файл журнала | запись из двух процессов | Mutex |
| 6 | Чат-очередь | несколько писателей и читателей | BlockingCollection |
| 7 | Старт забега | потоки ждут общего сигнала | ManualResetEventSlim |
| 8 | Этапы обработки | синхронные фазы N потоков | Barrier |
| 9 | Сумма массива | параллельное суммирование | Interlocked |
| 10 | Касса | 2 кассы, 10 покупателей | SemaphoreSlim |
| 11 | Deadlock | два lock в разном порядке и исправление | lock |
| 12 | Счётчик без lock | compare-and-swap | Interlocked.CompareExchange |
| 13 | Асинхронный кэш | один загрузчик на ключ | SemaphoreSlim(1,1) |
| 14 | Тикер | запуск и остановка фонового цикла | CancellationTokenSource |
| 15 | Общий ресурс | ограничение доступа между процессами | Mutex |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Проект собирается (`dotnet build`) | 10 |
| Воспроизведена гонка данных | 10 |
| Корректная защита `lock` | 15 |
| `Monitor.TryEnter` с таймаутом | 10 |
| Named `Mutex` проверен двумя процессами | 15 |
| Тесты xUnit проходят | 20 |
| Выполнен вариант задания | 10 |
| Отчёт с тремя скриншотами | 10 |
| **Итого** | **100** |

## Источники

- [lock statement](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/lock) — синтаксис и гарантии `lock`.
- [Monitor](https://learn.microsoft.com/dotnet/api/system.threading.monitor) — `Enter`, `TryEnter`, `Wait`/`Pulse`.
- [Mutex](https://learn.microsoft.com/dotnet/api/system.threading.mutex) — named mutex и межпроцессная синхронизация.

Дата обращения: 10.12.2026.
