---
id: 1-s1
kind: selfstudy
number: 5
title: "Консольный калькулятор"
hours: 2
prerequisites: ["1-p1", "1-p2"]
outcomes: ["ПК 1.2", "ПК 1.3", "ОК 1"]
sources: []
file: "course/chapter-01/selfwork-01.md"
planned: false
---

# Консольный калькулятор

# Практическая работа 1-s1. Консольный калькулятор

МДК 01.04 «Системное программирование» · 09.02.07 · ИБ-243 · 2 часа

Цель: собрать консольное приложение на .NET 10 / C# и покрыть его тестами xUnit.

Нужны: .NET SDK 10, терминал, редактор (VS Code или Visual Studio).

## Пошаговая реализация

### Шаг 1. Создание решения и проектов

Делим код на приложение `src/Calc` и тесты `tests/Calc.Tests`, связываем их.

```bash
mkdir calc-console && cd calc-console
dotnet new sln -n CalcConsole
dotnet new console -n Calc -o src/Calc
dotnet new xunit -n Calc.Tests -o tests/Calc.Tests
dotnet sln add src/Calc tests/Calc.Tests
dotnet add tests/Calc.Tests reference src/Calc
```

**Проверка:** `dotnet sln list`

**Ожидаемо:** в списке два проекта — `src/Calc/Calc.csproj` и `tests/Calc.Tests/Calc.Tests.csproj`.

### Шаг 2. Ядро калькулятора

Отделяем логику от консоли. Создайте `src/Calc/Calculator.cs`.

```csharp
namespace Calc;

public static class Calculator
{
    public static double Apply(string op, double a, double b) => op switch
    {
        "+" => a + b,
        "-" => a - b,
        "*" => a * b,
        "/" when b != 0 => a / b,
        "/" => throw new DivideByZeroException("Деление на ноль"),
        _ => throw new ArgumentException($"Неизвестная операция: {op}")
    };
}
```

**Проверка:** `dotnet build`

**Ожидаемо:** `Build succeeded` и `0 Error(s)`.

![Шаг 2](assets/screenshots/1-s1/step-2.svg)

### Шаг 3. Консольный цикл

Замените `src/Calc/Program.cs`.

```csharp
using System.Globalization;
using Calc;

while (true)
{
    Console.Write("Введите a op b (или q): ");
    string? line = Console.ReadLine();
    if (line is null || line.Trim() == "q")
    {
        break;
    }

    string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 3)
    {
        Console.WriteLine("Ошибка: нужно три части");
        continue;
    }

    try
    {
        double a = double.Parse(parts[0], CultureInfo.InvariantCulture);
        double b = double.Parse(parts[2], CultureInfo.InvariantCulture);
        Console.WriteLine($"= {Calculator.Apply(parts[1], a, b)}");
    }
    catch (Exception ex) when (ex is FormatException
        or DivideByZeroException or ArgumentException)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}
```

Дробные числа вводите через точку (`2.5`): `InvariantCulture` разбирает их одинаково на любой машине.

**Проверка:** `dotnet run --project src/Calc`, затем ввод `2 + 3`, `7 / 2`, `q`.

**Ожидаемо:** строки `= 5` и `= 3.5`, затем выход из программы.

### Шаг 4. Тесты xUnit

В проекте тестов переименуйте `UnitTest1.cs` в `CalculatorTests.cs` и замените содержимое.

```csharp
using Calc;
using Xunit;

public class CalculatorTests
{
    [Theory]
    [InlineData("+", 2, 3, 5)]
    [InlineData("-", 2, 3, -1)]
    [InlineData("*", 2, 3, 6)]
    [InlineData("/", 6, 4, 1.5)]
    public void Apply_ValidOperation_ReturnsResult(
        string op, double a, double b, double expected)
    {
        Assert.Equal(expected, Calculator.Apply(op, a, b), 10);
    }

    [Fact]
    public void Apply_DivisionByZero_Throws()
        => Assert.Throws<DivideByZeroException>(
            () => Calculator.Apply("/", 1, 0));

    [Fact]
    public void Apply_UnknownOperation_Throws()
        => Assert.Throws<ArgumentException>(
            () => Calculator.Apply("%", 1, 2));
}
```

`[Theory]` запускает один метод с разными данными: 4 случая плюс 2 факта — 6 тестов.

**Проверка:** `dotnet test`

**Ожидаемо:** `failed: 0`, `passed: 6`.

![Шаг 4](assets/screenshots/1-s1/step-4.svg)

### Шаг 5. Обработка ошибок

Замените разбор операндов на `TryParse`, чтобы сообщение было понятным.

```csharp
if (!double.TryParse(parts[0], CultureInfo.InvariantCulture, out double a)
    || !double.TryParse(parts[2], CultureInfo.InvariantCulture, out double b))
{
    Console.WriteLine("Ошибка: операнды должны быть числами");
    continue;
}
```

Добавьте в тесты случай с дробным результатом.

```csharp
[Fact]
public void Apply_MultiplicationWithFraction_ReturnsProduct()
    => Assert.Equal(10, Calculator.Apply("*", 2.5, 4), 10);
```

**Проверка:** `dotnet run --project src/Calc` с вводом `10 / 0` и `abc + 1`, затем `dotnet test`.

**Ожидаемо:** `Ошибка: Деление на ноль`, `Ошибка: операнды должны быть числами`, все 7 тестов зелёные.

### Шаг 6. Финальная сборка

```bash
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/Calc -c Release
```

Проверьте вручную: `1 + 2`, `0.1 + 0.2`, `9 / 0`, пустую строку.

**Проверка:** `dotnet test -c Release`

**Ожидаемо:** сборка без ошибок, все тесты проходят, калькулятор отвечает на каждое выражение, на `9 / 0` и пустую строку не падает.

![Шаг 6](assets/screenshots/1-s1/step-6.svg)

`0.1 + 0.2` даёт `0.30000000000000004` — это особенность двоичного представления `double`, а не ошибка вашего кода. Объясните её в отчёте.

## Варианты заданий

| № | Задание |
|---|---|
| 1 | Возведение в степень `^`. |
| 2 | Квадратный корень `sqrt`. |
| 3 | Остаток от деления `%` с проверкой нуля. |
| 4 | Проценты: `200 * 15%` → `30`. |
| 5 | История операций и команда `hist`. |
| 6 | Факториал с проверкой целого неотрицательного числа. |
| 7 | НОД и НОК двух целых чисел. |
| 8 | Перевод целого числа в двоичную запись. |
| 9 | Модуль числа и унарный минус. |
| 10 | Среднее значение списка чисел. |
| 11 | Тригонометрия: `sin`, `cos` в градусах. |
| 12 | Логарифм натуральный и по основанию 10. |
| 13 | Выражение `a op b op c` слева направо. |
| 14 | Режим `--expr "2+3*4"` с приоритетом операций. |
| 15 | История в файле `history.txt` с загрузкой при старте. |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Структура решения: два проекта, ссылка между ними | 10 |
| Ядро: все операции и исключения | 20 |
| Консольный интерфейс: цикл, ввод, выход | 15 |
| Тесты xUnit: `Theory`, `Fact`, покрытие ошибок | 25 |
| Обработка ошибок: неверный ввод, деление на ноль | 15 |
| Стиль: имена, форматирование, `README.md` | 10 |
| Защита: объяснение кода и тестов | 5 |
| **Итого** | **100** |

## Источники

1. .NET documentation — https://learn.microsoft.com/dotnet/
2. C# language reference — https://learn.microsoft.com/dotnet/csharp/
3. xUnit.net documentation — https://xunit.net/

Дата обращения: 10.12.2026.
