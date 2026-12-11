---
id: 1-p1
kind: practice
number: 2
title: Работа с типами данных и преобразованиями
hours: 2
prerequisites:
- 1-l1
outcomes:
- ПК 1.2
- ОК 2
sources:
- csharp-numeric-conversions
- csharp-checked
- csharp-floating-point-types
- csharp-string-to-number
- dotnet-math-round
file: course/chapter-01/practice-01.md
planned: false
---

# Работа с типами данных и преобразованиями

**Тема:** типы данных C# и преобразования между ними.
**Аудитория:** группа ИБ-243, специальность 09.02.07.
**Время:** 2 часа.
**Пререквизиты:** лекция «Основы C# и .NET, типы данных».
**Окружение:** .NET SDK 10.0 — он создаёт `Checkout.slnx`; на .NET 8
получится `Checkout.sln`, и проверка шага 1 не сойдётся.

## Цель работы

Собрать консольное приложение «Касса»: оно читает файл заказов, разбирает
каждую строку, считает сумму в `decimal`, учитывает скидку, которая может
отсутствовать, и печатает итог. К концу занятия `dotnet test` проходит.

## Что должно получиться

```text
.
├─ Checkout.slnx
├─ data/orders.txt
├─ src/Checkout/
│  ├─ Checkout.csproj
│  ├─ OrderLine.cs
│  └─ Program.cs
└─ tests/Checkout.Tests/
   ├─ Checkout.Tests.csproj
   └─ OrderLineTests.cs
```

## Теоретическая часть

В лекции «Основы C# и .NET, типы данных» разобраны диапазоны целых типов,
разница между `double` и `decimal`, правила явных преобразований, оператор
`checked` и работа с `nullable`. Для этой работы достаточно четырёх правил.

1. Деньги считают в `decimal`: `double` хранит двоичную дробь и не
   представляет 0.1 точно.
2. Явное преобразование `(int)` отбрасывает дробную часть, а
   `Convert.ToInt32` округляет к ближайшему чётному.
3. Арифметика в `checked` бросает `OverflowException` вместо тихого
   заворачивания результата.
4. Если строка пришла извне, её разбирают через `TryParse`: метод возвращает
   признак успеха, а результат отдаёт через `out`.

Сводка преобразований есть в [документации Microsoft](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/numeric-conversions),
подробные примеры и схемы — в `lecture-01.md`.

## Пошаговая реализация

### Шаг 1. Создайте решение и проекты

**Зачем:** отдельные проекты для приложения и тестов позволяют запускать их
независимо.

**Выполните:**

```bash
dotnet new sln -n Checkout
dotnet new console -o src/Checkout --no-restore
dotnet new xunit -o tests/Checkout.Tests --no-restore
dotnet sln add src/Checkout/Checkout.csproj
dotnet sln add tests/Checkout.Tests/Checkout.Tests.csproj
dotnet add tests/Checkout.Tests reference src/Checkout/Checkout.csproj
```

**Ожидаемый вывод:**

```text
The template "Solution File" was created successfully.

The template "Console App" was created successfully.

The template "xUnit Test Project" was created successfully.

Project `src/Checkout/Checkout.csproj` added to the solution.
Project `tests/Checkout.Tests/Checkout.Tests.csproj` added to the solution.
Reference `..\..\src\Checkout\Checkout.csproj` added to the project.
```

**Проверка:** в корне лежит `Checkout.slnx`, а команда
`dotnet build --nologo` завершается без ошибок.

**Скриншот:** фактический прогон команд шага.

![Создание решения и проектов](assets/screenshots/1-p1/step01-create-projects.png)

**Если пошло не так:** `dotnet new sln` не принимает `--no-restore` и
завершается ошибкой `Invalid option(s): --no-restore`. Уберите этот параметр
для команды создания решения.

### Шаг 2. Опишите модель строки заказа и разберите её через TryParse

**Зачем:** модель отделяет разбор строки от вывода, а `TryParse` не бросает
исключение на некорректном вводе.

Создайте `src/Checkout/OrderLine.cs`:

```csharp
using System.Globalization;

namespace Checkout;

public sealed record OrderLine(
    string Name, decimal Price, int Quantity, int? Discount)
{
    public static OrderLine? TryParse(string raw)
    {
        string[] parts = raw.Split(';');
        if (parts.Length != 4)
        {
            return null;
        }
        if (!decimal.TryParse(parts[1], NumberStyles.Number,
                CultureInfo.InvariantCulture, out decimal price))
        {
            return null;
        }
        if (!int.TryParse(parts[2], out int quantity))
        {
            return null;
        }
        int? discount = null;
        if (parts[3] != "-")
        {
            if (!int.TryParse(parts[3], out int value))
            {
                return null;
            }
            discount = value;
        }
        return new OrderLine(parts[0], price, quantity, discount);
    }

    public decimal Total()
    {
        decimal sum = Price * Quantity;
        decimal payable = sum * (100 - (Discount ?? 0)) / 100;
        return Math.Round(payable, 2, MidpointRounding.ToEven);
    }
}
```

Замените `src/Checkout/Program.cs` на короткий опыт:

```csharp
using System.Globalization;
using Checkout;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

OrderLine? line = OrderLine.TryParse("Клавиатура;2499.90;2;5");
Console.WriteLine($"цена: {line?.Price}, количество: {line?.Quantity}");

OrderLine? comma = OrderLine.TryParse("Клавиатура;2499,90;2;5");
Console.WriteLine($"строка с запятой: {comma?.Price}");
```

**Выполните:**

```bash
dotnet run --project src/Checkout
```

**Ожидаемый вывод:**

```text
цена: 2499.90, количество: 2
строка с запятой: 249990
```

**Проверка:** обе строки разобрались, значение null не напечаталось. Вторая
цена равна 249990, а не 2499.90: в `InvariantCulture` запятая означает
разделитель тысяч.

**Скриншот:** вывод опыта с ценой и количеством.

![Разбор строки заказа через TryParse](assets/screenshots/1-p1/step02-tryparse.png)

**Если пошло не так:** если вместо чисел напечаталось пустое место,
`TryParse` вернул null. Проверьте, что в строке четыре поля через `;` и что в
`decimal.TryParse` переданы `NumberStyles.Number` и
`CultureInfo.InvariantCulture`.

### Шаг 3. Сравните decimal и double

**Зачем:** увидеть, почему денежные суммы не считают в `double`.

Замените `Program.cs` на опыт:

```csharp
using System.Globalization;
using Checkout;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

decimal decimalSum = 0.1m + 0.2m;
double doubleSum = 0.1 + 0.2;
Console.WriteLine($"decimal: {decimalSum}");
Console.WriteLine($"double:  {doubleSum}");
Console.WriteLine($"double == 0.3: {doubleSum == 0.3}");

var line = new OrderLine("Клавиатура", 2499.90m, 2, null);
Console.WriteLine($"итого строки: {line.Total()}");
```

**Выполните:**

```bash
dotnet run --project src/Checkout
```

**Ожидаемый вывод:**

```text
decimal: 0.3
double:  0.30000000000000004
double == 0.3: False
итого строки: 4999.80
```

**Проверка:** `decimal` печатает ровно 0.3, `double` — 0.30000000000000004,
а сравнение с 0.3 даёт `False`. Поэтому деньги считают в `decimal`.

**Скриншот:** разница между `decimal` и `double`.

![Сравнение decimal и double](assets/screenshots/1-p1/step03-decimal-double.png)

**Если пошло не так:** если `double == 0.3` напечатало `True`, вы сравниваете
не те значения или используете `decimal` в обеих строках. Проверьте, что
`doubleSum` объявлен как `double`.

### Шаг 4. Поймайте переполнение через checked

**Зачем:** переполнение `int` в обычной арифметике незаметно, а `checked`
превращает его в исключение.

Откройте `src/Checkout/Program.cs` и добавьте код в конец файла, после
кода шага 3. В шаблоне `dotnet new console` используются top-level
statements, поэтому метода `Main` в файле нет.

```csharp
int priceKopecks = 249_990;
int quantity = 2_000_000;
Console.WriteLine($"unchecked: {priceKopecks * quantity}");
try
{
    Console.WriteLine($"checked: {checked(priceKopecks * quantity)}");
}
catch (OverflowException)
{
    Console.WriteLine("checked: OverflowException");
}
long longTotal = (long)priceKopecks * quantity;
Console.WriteLine($"long: {longTotal}");
```

**Выполните:**

```bash
dotnet run --project src/Checkout
```

**Ожидаемый вывод:** первые четыре строки — из шага 3, ниже — новые.

```text
decimal: 0.3
double:  0.30000000000000004
double == 0.3: False
итого строки: 4999.80
unchecked: 1763793664
checked: OverflowException
long: 499980000000
```

**Проверка:** произведение 249 990 на 2 000 000 равно 499 980 000 000 и не
помещается в `int` (максимум 2 147 483 647). В `unchecked` результат
завернулся, в `checked` появилось исключение, а `long` хранит точное значение.

**Скриншот:** три строки вывода с разными результатами.

![Переполнение int в unchecked и checked](assets/screenshots/1-p1/step04-checked.png)

**Если пошло не так:** если вторая строка напечатала число, а не
`OverflowException`, выражение не попало в `checked(...)`. Если `long` дал
отрицательное число, умножение выполнилось в `int` до приведения к `long`:
приводите первый множитель, как в примере.

### Шаг 5. Разберитесь с округлением при преобразованиях

**Зачем:** `(int)`, `Convert.ToInt32` и `Math.Round` по-разному обходятся с
дробной частью, и для денег важно выбрать способ осознанно.

В том же `src/Checkout/Program.cs` замените только код шага 4 на код
шага 5. Код шага 3 останется, поэтому вывод начнётся с его четырёх строк.

```csharp
double[] values = { 2.5, 99.9 };
foreach (double value in values)
{
    Console.WriteLine($"(int) {value}: {(int)value}");
    Console.WriteLine($"Convert {value}: {Convert.ToInt32(value)}");
}
Console.WriteLine($"Math.Round 2.5: {Math.Round(2.5)}");
Console.WriteLine(
    $"Math.Round away: {Math.Round(2.5, MidpointRounding.AwayFromZero)}");
```

**Выполните:**

```bash
dotnet run --project src/Checkout
```

**Ожидаемый вывод:** первые четыре строки — из шага 3, ниже — новые.

```text
decimal: 0.3
double:  0.30000000000000004
double == 0.3: False
итого строки: 4999.80
(int) 2.5: 2
Convert 2.5: 2
(int) 99.9: 99
Convert 99.9: 100
Math.Round 2.5: 2
Math.Round away: 3
```

**Проверка:** для 2.5 приведение и `Convert` совпали, для 99.9 разошлись:
приведение отбросило дробь, `Convert` округлил. `Math.Round` без параметров
округлил 2.5 к чётному, а `AwayFromZero` — к 3.

**Скриншот:** все способы округления рядом.

![Округление при преобразованиях](assets/screenshots/1-p1/step05-conversions.png)

**Если пошло не так:** если `Convert 99.9` напечатал 99, вы вызвали приведение
`(int)` вместо `Convert.ToInt32`. Если `Math.Round away` дал 2, параметр
`MidpointRounding` потерялся.

### Шаг 6. Обработайте nullable-скидку

**Зачем:** скидка может отсутствовать, и обращение к `Value` без проверки
падает.

Замените `src/Checkout/Program.cs` целиком на код ниже.

```csharp
using System.Globalization;
using Checkout;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

decimal? discount = null;
Console.WriteLine($"HasValue: {discount.HasValue}");
Console.WriteLine($"discount ?? 0: {discount ?? 0}");
discount = 5m;
Console.WriteLine($"Value: {discount.Value}");
try
{
    discount = null;
    Console.WriteLine(discount.Value);
}
catch (InvalidOperationException error)
{
    Console.WriteLine($"Value без проверки: {error.GetType().Name}");
}

var noDiscount = new OrderLine("Кабель", 149.50m, 4, null);
var withDiscount = new OrderLine("Кабель", 149.50m, 4, 10);
Console.WriteLine($"без скидки: {noDiscount.Total()}");
Console.WriteLine($"со скидкой: {withDiscount.Total()}");
```

**Выполните:**

```bash
dotnet run --project src/Checkout
```

Перед выводом компилятор напечатает предупреждение `CS8629: Nullable value
type may be null` — это ожидаемо и не мешает работе.

**Ожидаемый вывод:**

```text
HasValue: False
discount ?? 0: 0
Value: 5
Value без проверки: InvalidOperationException
без скидки: 598.00
со скидкой: 538.20
```

**Проверка:** `HasValue` для null равно `False`, оператор объединения с null
подставил 0, а обращение к `Value` без проверки поймано как
`InvalidOperationException`. Итоги различаются на 10 процентов: 598.00 и
538.20.

**Скриншот:** вывод nullable-опыта.

![Работа с nullable-скидкой](assets/screenshots/1-p1/step06-nullable.png)

**Если пошло не так:** компилятор может предупредить
`CS8629: Nullable value type may be null` на строке с `discount.Value`.
Это ожидаемый сигнал: перед
`Value` нужна проверка `HasValue` или замена на `discount ?? 0`.

### Шаг 7. Прочитайте файл заказов

**Зачем:** собрать модель и программу вместе: строки приходят из файла, а не
из литералов.

Создайте `data/orders.txt`:

```text
Клавиатура;2499.90;2;5
Мышь;899.00;3;0
Кабель USB;149.50;4;10
```

Замените `src/Checkout/Program.cs` на итоговую программу:

```csharp
using System.Globalization;
using Checkout;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (args.Length == 0)
{
    Console.WriteLine("Укажите путь к файлу заказов");
    return;
}

decimal total = 0m;
foreach (string raw in File.ReadLines(args[0]))
{
    if (string.IsNullOrWhiteSpace(raw))
    {
        continue;
    }
    OrderLine? line = OrderLine.TryParse(raw);
    if (line is null)
    {
        Console.WriteLine($"пропущена строка: {raw}");
        continue;
    }
    decimal sum = line.Total();
    total += sum;
    Console.WriteLine($"{line.Name} x{line.Quantity} = {sum:F2}");
}
Console.WriteLine($"Итого: {total:F2}");
```

**Выполните:**

```bash
dotnet run --project src/Checkout -- data/orders.txt
```

**Ожидаемый вывод:**

```text
Клавиатура x2 = 4749.81
Мышь x3 = 2697.00
Кабель USB x4 = 538.20
Итого: 7985.01
```

**Проверка:** сумма трёх строк 4749.81 + 2697.00 + 538.20 равна 7985.01.
Допишите в файл строку `Брак;abc;1;0`: программа не должна упасть, она
напечатает `пропущена строка: Брак;abc;1;0` и продолжит работу. После
проверки удалите добавленную строку, иначе итог не совпадёт с таблицей.

**Скриншот:** обработка файла заказов.

![Чтение файла заказов](assets/screenshots/1-p1/step07-orders-file.png)

**Если пошло не так:** если `Итого` отличается на копейки, проверьте
`Math.Round` в `Total`. Если программа не нашла файл, запускайте команду из
корня решения: путь `data/orders.txt` относительный.

### Шаг 8. Закрепите поведение тестами

**Зачем:** тесты фиксируют разбор, скидку и округление, чтобы будущая правка
не сломала кассу.

Удалите заготовку `tests/Checkout.Tests/UnitTest1.cs` и создайте
`tests/Checkout.Tests/OrderLineTests.cs`:

```csharp
using Checkout;
using Xunit;

namespace Checkout.Tests;

public class OrderLineTests
{
    [Fact]
    public void TryParse_ReadsDotDecimal()
    {
        OrderLine? line = OrderLine.TryParse("Клавиатура;2499.90;2;5");

        Assert.NotNull(line);
        Assert.Equal(2499.90m, line.Price);
        Assert.Equal(2, line.Quantity);
        Assert.Equal(5, line.Discount);
    }

    [Fact]
    public void TryParse_TreatsCommaAsThousandsSeparator()
    {
        OrderLine? line = OrderLine.TryParse("Клавиатура;2499,90;2;5");

        Assert.NotNull(line);
        Assert.Equal(249990m, line.Price);
    }

    [Fact]
    public void TryParse_ReturnsNullForBadQuantity()
    {
        Assert.Null(OrderLine.TryParse("Мышь;899.00;две;0"));
    }

    [Fact]
    public void Total_AppliesDiscount()
    {
        var line = new OrderLine("Мышь", 1000m, 2, 10);

        Assert.Equal(1800.00m, line.Total());
    }

    [Fact]
    public void Total_WithoutDiscountUsesFullPrice()
    {
        var line = new OrderLine("Кабель", 149.50m, 4, null);

        Assert.Equal(598.00m, line.Total());
    }

    [Fact]
    public void Total_RoundsHalfToEven()
    {
        var line = new OrderLine("Булка", 10.045m, 1, null);

        Assert.Equal(10.04m, line.Total());
    }

    [Fact]
    public void Total_IsExactForMoney()
    {
        var line = new OrderLine("Булка", 0.10m, 3, null);

        Assert.Equal(0.30m, line.Total());
    }
}
```

**Отрицательный контроль.** Прежде чем радоваться зелёному прогону,
убедитесь, что тесты умеют падать: сохраните копию `OrderLine.cs`,
временно замените тело `Total()` на `return 0m;`, запустите `dotnet test --nologo` и посмотрите на красные тесты.
Верните реализацию обратно — только после этого переходите к финальному
прогону.

**Выполните:**

```bash
dotnet test --nologo
```

**Ожидаемый вывод:** фрагмент фактического прогона. Строки restore зависят
от кэша NuGet и не сверяются; критерий шага — последняя строка `Passed!`
с `Failed: 0`, `Passed: 7`, `Total: 7`.

```text
  Determining projects to restore...
  All projects are up-to-date for restore.
A total of 1 test files matched the specified pattern.
```

Последняя строка отчёта начинается с `Passed!` и содержит `Failed: 0`,
`Passed: 7`, `Total: 7`. Она длиннее 80 символов, поэтому целиком видна
только на скриншоте.

**Проверка:** команда завершилась кодом 0, в отчёте нет `Failed` с ненулевым
счётчиком, а число пройденных тестов равно 7.

**Скриншот:** зелёный прогон семи тестов.

![Прогон тестов](assets/screenshots/1-p1/step08-tests.png)

**Если пошло не так:** красный тест `TryParse_TreatsCommaAsThousandsSeparator`
означает, что цена разбирается в текущей культуре, а не в
`InvariantCulture`. Красный `Total_RoundsHalfToEven` — что вы округляете
`AwayFromZero` вместо режима по умолчанию.

### Шаг 9. Оформите репозиторий

**Зачем:** преподаватель и проверяющий должны видеть, что проект можно
собрать, не закоммитив `bin` и `obj`, и понять вариант задания без чтения кода.

Создайте `.gitignore` и `README.md` в корне решения:

```bash
dotnet new gitignore
```

В `README.md` укажите номер варианта, формат строки заказа и ожидаемый итог
для своего набора данных.

**Проверка:** если каталог ещё не git-репозиторий, выполните `git init`,
затем `git status --short`: он не должен показывать `bin/` и `obj/`.
В `README.md` есть вариант, формат и итог.

> **Скриншот отсутствует:** шаг проверяется командой `git status --short`;
> отдельный кадр не нужен, потому что вывод зависит от локального состояния.

## Варианты заданий

Каждая бригада берёт свой номер варианта и заполняет `data/orders.txt`
строками из таблицы. Формат строки: `Название;Цена;Количество;Скидка`.
Скидка указана в процентах, дефис означает, что скидки нет. Приёмка: строка
`Итого:` в выводе программы совпадает с последним столбцом до копейки.

| № | Данные (строки файла) | Ожидаемое «Итого» |
|---|----------------------|-------------------|
| 1 | Клавиатура;2499.90;2;5<br>Мышь;899.00;3;0<br>Кабель USB;149.50;4;10 | 7985.01 |
| 2 | Аспирин;59.90;10;-<br>Витамин C;129.00;5;7<br>Пластырь;25.50;20;0 | 1708.85 |
| 3 | Учебник C#;1890.00;1;10<br>Тетрадь;85.50;10;0<br>Ручка;45.00;15;5 | 3197.25 |
| 4 | Фильтр масляный;450.00;4;0<br>Свеча зажигания;320.50;8;5<br>Масло 5W-40;2899.00;2;12 | 9338.04 |
| 5 | Хлеб;45.90;3;-<br>Молоко;89.50;2;5<br>Сыр;650.00;1;0 | 957.75 |
| 6 | Гантель;1290.00;2;10<br>Коврик;790.00;5;0<br>Скакалка;350.00;3;15 | 7164.50 |
| 7 | Бумага А4;389.00;5;0<br>Папка;120.00;10;5<br>Степлер;560.00;2;- | 4205.00 |
| 8 | Цемент;480.00;20;8<br>Песок;150.00;50;0<br>Гвозди;95.50;100;10 | 24927.00 |
| 9 | Час игры;250.00;6;0<br>Напиток;120.00;4;15<br>Снеки;89.90;3;- | 2177.70 |
| 10 | Роза;180.00;11;5<br>Упаковка;250.00;1;0<br>Открытка;75.00;1;- | 2206.00 |
| 11 | Стул;3490.00;4;12<br>Стол;8990.00;1;0<br>Лампа;1290.00;2;7 | 23674.20 |
| 12 | Корм;1290.50;3;10<br>Игрушка;450.00;2;0<br>Наполнитель;320.00;5;5 | 5904.35 |
| 13 | Багет;89.00;4;-<br>Круассан;65.50;6;0<br>Торт;1250.00;1;10 | 1874.00 |
| 14 | Средство для посуды;189.90;3;5<br>Салфетки;59.00;10;0<br>Ведро;540.00;2;- | 2211.22 |
| 15 | Чехол;590.00;3;0<br>Стекло защитное;390.00;5;10<br>Кабель Type-C;690.00;2;5 | 4836.00 |

## Критерии оценки

| Критерий | Баллы |
|----------|-------|
| Решение собирается без ошибок | 10 |
| `TryParse` разбирает корректную строку: цена, количество, скидка | 15 |
| `TryParse` возвращает null на плохом вводе и понимает дефис | 10 |
| `Total` учитывает скидку и округляет денежную сумму | 15 |
| Программа читает файл и печатает сумму по каждой строке | 15 |
| Ошибочная строка пропускается с сообщением, без падения | 10 |
| Все семь тестов проходят | 15 |
| Вариант прошёл приёмку: итог совпал с таблицей | 10 |

Итого: 100 баллов.

## Контрольные вопросы

1. Почему для денег выбирают `decimal`, а не `double`?
2. Чем `(int)2.5` отличается от `Convert.ToInt32(2.5)` и
   `Math.Round(2.5, MidpointRounding.AwayFromZero)`?
3. Что произойдёт при переполнении `int` в обычной арифметике и в `checked`?
4. Зачем `TryParse` возвращает `bool` и параметр `out`, если есть `Parse`?
5. Почему обращение к `discount.Value` без проверки опасно и чем его заменить?
6. Почему строка `2499,90` в `InvariantCulture` разбирается как 249990?

## Требования к репозиторию

- В корне лежит `Checkout.slnx` с проектами `src/Checkout` и
  `tests/Checkout.Tests`.
- Каталоги `bin` и `obj` не коммитятся: добавьте их в `.gitignore`.
- `data/orders.txt` содержит строки вашего варианта.
- `README.md` коротко описывает вариант, формат строки и ожидаемый итог.
- Секретов, токенов и чужих персональных данных в репозитории нет.

## Материалы

- Лекция «Основы C# и .NET, типы данных»: `lecture-01.md`.
- [Встроенные числовые преобразования C#](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/numeric-conversions).
- [Операторы checked и unchecked](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/checked-and-unchecked).
- [Типы с плавающей точкой (float, double, decimal)](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types).
- [Преобразование строки в число](https://learn.microsoft.com/dotnet/csharp/programming-guide/types/how-to-convert-a-string-to-a-number).
- [Math.Round](https://learn.microsoft.com/dotnet/api/system.math.round).
