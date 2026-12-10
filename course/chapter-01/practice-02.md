---
id: 1-p2
kind: practice
number: 4
title: "Управление потоком выполнения"
hours: 2
prerequisites: ["1-l2"]
outcomes: ["ПК 1.2", "ОК 1"]
sources: []
file: "course/chapter-01/practice-02.md"
planned: false
---

# Управление потоком выполнения

## Пошаговая реализация

Практика 1-p2 «Управление потоком выполнения». Собираем консольный калькулятор оценок: ввод оценок, среднее, ветвление `if/else`, цикл `while`, `switch` по категории и защита от неверного ввода через `TryParse`. Стек: .NET 10, C#, консольное приложение, xUnit.

### Шаг 1. Каркас проекта

Создаём консольное приложение и тестовый проект, чтобы расчёты можно было проверить автоматически.

```bash
dotnet new console -n GradeCalculator
dotnet new xunit -n GradeCalculator.Tests
cd GradeCalculator.Tests
dotnet add reference ../GradeCalculator/GradeCalculator.csproj
cd ..
dotnet build GradeCalculator
```

В `GradeCalculator/Program.cs` пока только чтение одной оценки:

```csharp
Console.Write("Оценка: ");
int grade = int.Parse(Console.ReadLine()!);
Console.WriteLine($"Вы ввели: {grade}");
```

**Проверка:** `dotnet run --project GradeCalculator` и ввести `5`.

**Ожидаемо:**

```text
Оценка: 5
Вы ввели: 5
```

![Шаг 1](assets/screenshots/1-p2/step-1.png)

### Шаг 2. Цикл while: копим оценки

Заменяем одиночный ввод на цикл: читаем оценки, пока не введено `-1`.

```csharp
int sum = 0;
int count = 0;
Console.Write("Оценка (-1 для выхода): ");
int grade = int.Parse(Console.ReadLine()!);
while (grade != -1)
{
    sum += grade;
    count++;
    Console.Write("Оценка (-1 для выхода): ");
    grade = int.Parse(Console.ReadLine()!);
}
Console.WriteLine($"Оценок: {count}, сумма: {sum}");
```

**Проверка:** запустить и ввести по одной: `5`, `4`, `3`, `-1`.

**Ожидаемо:**

```text
Оценок: 3, сумма: 12
```

### Шаг 3. Средний балл

Делим сумму на количество. Делим как `double`, иначе `13 / 3` потеряет дробную часть. Расчёт выносим в `GradeCalculator/Stats.cs`, чтобы его можно было протестировать.

```csharp
namespace GradeCalculator;

public static class Stats
{
    public static double Average(int sum, int count)
        => count == 0 ? 0 : (double)sum / count;
}
```

В `Program.cs`:

```csharp
double average = Stats.Average(sum, count);
Console.WriteLine($"Средний балл: {average:F2}");
```

**Проверка:** ввести `5`, `4`, `3`, `-1`.

**Ожидаемо:**

```text
Средний балл: 4.00
```

При русской локали разделитель будет запятой: `4,00`.

![Шаг 3](assets/screenshots/1-p2/step-3.png)

### Шаг 4. Ветвление if/else

Превращаем число в словесный вердикт.

```csharp
if (average >= 4.5)
{
    Console.WriteLine("Отлично");
}
else if (average >= 3.5)
{
    Console.WriteLine("Хорошо");
}
else if (average >= 2.5)
{
    Console.WriteLine("Удовлетворительно");
}
else
{
    Console.WriteLine("Нужно подтянуть");
}
```

**Проверка:** ввести `5`, `4`, `3`, `-1`, затем повторить с `5`, `5`, `5`, `-1`.

**Ожидаемо:** для среднего `4.00` — `Хорошо`; для `5.00` — `Отлично`.

### Шаг 5. switch по категории

Сначала получаем уровень 2–5, затем разбираем его через `switch`.

```csharp
int level = average >= 4.5 ? 5
    : average >= 3.5 ? 4
    : average >= 2.5 ? 3
    : 2;

switch (level)
{
    case 5:
        Console.WriteLine("Категория A: отлично");
        break;
    case 4:
        Console.WriteLine("Категория B: хорошо");
        break;
    case 3:
        Console.WriteLine("Категория C: удовлетворительно");
        break;
    default:
        Console.WriteLine("Категория D: пересдача");
        break;
}
```

**Проверка:** ввести `5`, `4`, `3`, `-1`.

**Ожидаемо:**

```text
Категория B: хорошо
```

### Шаг 6. TryParse и защита от неверного ввода

`int.Parse` падает с исключением на строке `abc`. Заменяем ввод на цикл с `TryParse`: неверное значение пропускаем, диапазон проверяем отдельно, `-1` завершает ввод.

```csharp
while (true)
{
    Console.Write("Оценка (1-5, -1 для выхода): ");
    if (!int.TryParse(Console.ReadLine(), out int grade))
    {
        Console.WriteLine("Ошибка: введите число");
        continue;
    }
    if (grade == -1)
    {
        break;
    }
    if (grade < 1 || grade > 5)
    {
        Console.WriteLine("Ошибка: оценка от 1 до 5");
        continue;
    }
    sum += grade;
    count++;
}
```

Добавляем тест в `GradeCalculator.Tests/StatsTests.cs`:

```csharp
using GradeCalculator;

public class StatsTests
{
    [Theory]
    [InlineData(12, 3, 4.0)]
    [InlineData(9, 2, 4.5)]
    [InlineData(0, 0, 0.0)]
    public void Average_Is_Correct(int sum, int count, double expected)
    {
        Assert.Equal(expected, Stats.Average(sum, count), 2);
    }
}
```

**Проверка:** `dotnet test GradeCalculator.Tests`, затем `dotnet run --project GradeCalculator` и ввести `abc`, `7`, `5`, `4`, `-1`.

**Ожидаемо:** тесты зелёные (`Passed! - Failed: 0, Passed: 3, Total: 3`), в консоли:

```text
Оценка (1-5, -1 для выхода): abc
Ошибка: введите число
Оценка (1-5, -1 для выхода): 7
Ошибка: оценка от 1 до 5
Оценка (1-5, -1 для выхода): 5
Оценка (1-5, -1 для выхода): 4
Оценка (1-5, -1 для выхода): -1
Оценок: 2, сумма: 9
Средний балл: 4.50
Отлично
Категория A: отлично
```

![Шаг 6](assets/screenshots/1-p2/step-6.png)

## Варианты заданий

| № | Вариант | Что изменить |
|---|---------|--------------|
| 1 | Шкала 0–100 | заменить диапазон на `0..100`, пороги умножить на 20 |
| 2 | Команда выхода | вместо `-1` распознавать строку `exit` до `TryParse` |
| 3 | Максимум и минимум | хранить `max` и `min`, вывести в итоге |
| 4 | Медиана | складывать оценки в `List<int>`, сортировать и брать середину |
| 5 | Взвешенное среднее | принимать пару «оценка вес», считать `double`-сумму |
| 6 | Счётчик двоек | отдельно считать оценки ниже 3 и выводить предупреждение |
| 7 | Меню действий | `while` + `switch`: 1 — добавить, 2 — итог, 0 — выход |
| 8 | Гистограмма | печатать звёздочки по числу каждой оценки |
| 9 | Округление | вывести `Math.Round(average)` рядом со средним |
| 10 | Процент успешных | доля оценок 4–5 в процентах с `F1` |
| 11 | Отклонение | для каждой оценки печатать `grade - average` |
| 12 | Ввод количества | спросить `n`, затем читать ровно `n` оценок в `for` |
| 13 | Шаблон диапазона | проверять `grade is >= 1 and <= 5` |
| 14 | Сохранение в файл | дописывать оценки в `grades.txt`, читать при старте |
| 15 | Больше категорий | расширить `switch` до пяти уровней с отдельными текстами |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|----------|-------|
| Проект собирается: `dotnet build` без ошибок | 15 |
| Цикл `while` читает оценки до `-1`, сумма и количество верны | 15 |
| Среднее считается в `double` и выводится с `F2` | 15 |
| Ветвление `if/else` покрывает все четыре вердикта | 10 |
| `switch` по категории без проваливания между `case` | 10 |
| `TryParse` не даёт упасть на `abc`, диапазон 1–5 проверен | 15 |
| Граничные случаи: сразу `-1`, все пятёрки, все двойки | 10 |
| xUnit-тест проходит через `dotnet test` | 5 |
| Читаемость: имена, отступы, русский текст сообщений | 5 |
| **Итого** | **100** |
