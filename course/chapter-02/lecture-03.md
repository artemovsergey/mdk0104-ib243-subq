---
id: 2-l3
kind: lecture
number: 6
title: "Объектно-ориентированное программирование"
hours: 2
prerequisites: ["1-p2"]
outcomes: ["ПК 1.2", "ОК 1"]
sources: []
file: "course/chapter-02/lecture-03.md"
planned: false
---

# Объектно-ориентированное программирование

Объектно-ориентированное программирование (ООП) в C# — это не набор ключевых слов, а способ удерживать инварианты: данные и правила их изменения живут в одном месте, а код обращается к объекту через его контракт, а не через внутреннее устройство. Ниже шесть механизмов, на которых держится код .NET 10.

## План лекции

1. Классы и объекты: состояние и поведение.
2. Инкапсуляция: свойства и модификаторы доступа.
3. Наследование и полиморфизм: `virtual`, `override`, `abstract`.
4. Интерфейсы и композиция.
5. Записи, структуры и равенство значений.
6. Жизненный цикл объектов: сборка мусора и `IDisposable`.

## 1. Классы и объекты

**Зачем.** Пока данные и операции над ними разбросаны по коду, любое изменение правила требует правки в десятке мест.

**Идея.** Класс описывает тип: поля хранят состояние, методы — поведение. Объект (экземпляр) — конкретное состояние этого типа.

**Как это работает.** Экземпляр класса живёт в управляемой куче, переменная хранит ссылку на него. Конструктор задаёт начальное состояние, методы меняют его только через проверки.

```csharp
public sealed class Account
{
    private decimal _balance;

    public Account(string owner, decimal balance)
    {
        Owner = owner;
        _balance = balance;
    }

    public string Owner { get; }
    public decimal Balance => _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        _balance += amount;
    }
}

var account = new Account("Иванов", 1000m);
account.Deposit(500m);
Console.WriteLine(account.Balance); // 1500
```

**Разбор.** Проверка суммы живёт в одном методе, и обойти её снаружи нельзя: поле `_balance` закрыто. `sealed` запрещает дальнейшее наследование, пока оно не нужно.

## 2. Инкапсуляция

**Зачем.** Пользователь класса не должен знать, как хранятся данные, и не должен иметь возможности нарушить их согласованность.

**Идея.** Наружу выставляется минимальная поверхность, а доступ к состоянию идёт через свойства с проверками.

**Как это работает.** Свойство компилируется в пару методов `get`/`set`. Модификаторы `private`, `public`, `internal` ограничивают видимость на уровне сборки.

```csharp
public class Temperature
{
    private double _celsius;

    public double Celsius
    {
        get => _celsius;
        set => _celsius = value >= -273.15
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    public double Fahrenheit
    {
        get => _celsius * 9 / 5 + 32;
        set => Celsius = (value - 32) * 5 / 9;
    }
}

var t = new Temperature { Celsius = 100 };
Console.WriteLine(t.Fahrenheit); // 212
```

**Разбор.** Одно поле `_celsius` — единственное хранилище, а `Fahrenheit` лишь пересчитывает его. Инвариант «не ниже абсолютного нуля» проверяется в сеттере и действует для обоих свойств.

## 3. Наследование и полиморфизм

**Зачем.** Нужно обрабатывать разные объекты единообразно, не проверяя каждый раз тип через `if`.

**Идея.** Базовый тип объявляет общий контракт, наследники уточняют поведение. Вызов метода выбирается по фактическому типу объекта.

**Как это работает.** `virtual` разрешает переопределение, `override` его выполняет, `abstract` требует переопределения. Диспетчеризация идёт через таблицу виртуальных методов.

```csharp
public abstract class Shape
{
    public abstract double Area();
    public virtual string Describe() => $"Площадь: {Area():F2}";
}

public sealed class Circle(double radius) : Shape
{
    public override double Area() => Math.PI * radius * radius;
    public override string Describe() => $"Круг, {base.Describe()}";
}

public sealed class Rect(double a, double b) : Shape
{
    public override double Area() => a * b;
}

Shape[] shapes = [new Circle(1), new Rect(2, 3)];
foreach (var shape in shapes)
    Console.WriteLine(shape.Describe());
```

**Разбор.** Цикл не знает конкретных типов: он работает с `Shape`. Добавление новой фигуры не требует правки цикла — это принцип открытости/закрытости.

## 4. Интерфейсы и композиция

**Зачем.** Наследование применимо только при отношении «является». Сервису часто нужно лишь поведение, без общей реализации.

**Идея.** Интерфейс описывает контракт без состояния; класс реализует столько интерфейсов, сколько нужно. Композиция собирает объект из частей.

**Как это работает.** Интерфейс — это набор сигнатур. Реализация может быть явной или неявной, а обобщённый параметр ограничивается через `where`.

```csharp
public interface INotifier
{
    void Send(string message);
}

public sealed class ConsoleNotifier : INotifier
{
    public void Send(string message) => Console.WriteLine(message);
}

public sealed class CompositeNotifier(params INotifier[] items) : INotifier
{
    public void Send(string message)
    {
        foreach (var item in items)
            item.Send(message);
    }
}

INotifier notifier = new CompositeNotifier(
    new ConsoleNotifier());
notifier.Send("Готово");
```

**Разбор.** `CompositeNotifier` не наследует `ConsoleNotifier`, а содержит набор `INotifier` и вызывает каждый. Это позволяет добавить файл или журнал без изменения кода отправки.

## 5. Записи и структуры

**Зачем.** Для значений вроде денег или координат нужны равенство по содержимому и краткость описания, а не идентичность объекта.

**Идея.** `record` генерирует `Equals`, `GetHashCode`, `ToString` и `Deconstruct` из перечисленных свойств; `record struct` делает то же для значимого типа.

**Как это работает.** `with` создаёт копию с изменённым полем, а сравнение идёт по всем позиционным свойствам. `readonly` запрещает изменение после создания.

```csharp
public readonly record struct Money(decimal Amount, string Currency)
{
    public Money Add(Money other) =>
        Currency == other.Currency
            ? this with { Amount = Amount + other.Amount }
            : throw new InvalidOperationException("Разные валюты");
}

var price = new Money(100m, "RUB");
var total = price.Add(new Money(50m, "RUB"));
Console.WriteLine(total); // Money { Amount = 150, Currency = RUB }
```

**Разбор.** Два `Money` с одинаковыми значениями равны, хотя это разные переменные. `with` не меняет исходный объект, а возвращает новый — это важно для безопасного обмена данными между потоками.

## 6. Жизненный цикл объектов

**Зачем.** Сборщик мусора освобождает управляемую память, но не знает о файлах, сокетах и дескрипторах.

**Идея.** Класс, владеющий внешним ресурсом, реализует `IDisposable`, а потребитель гарантирует вызов `Dispose` через `using`.

**Как это работает.** `using` разворачивается в `try/finally`: `Dispose` вызывается даже при исключении. Финализатор нужен только как страховка для неуправляемых ресурсов.

```csharp
public sealed class CsvWriter : IDisposable
{
    private readonly StreamWriter _writer;

    public CsvWriter(Stream stream) => _writer = new StreamWriter(stream);

    public void Row(params string[] cells) =>
        _writer.WriteLine(string.Join(';', cells));

    public void Dispose() => _writer.Dispose();
}

using var buffer = new MemoryStream();
using (var csv = new CsvWriter(buffer))
{
    csv.Row("id", "name");
    csv.Row("1", "Насос");
}
Console.WriteLine(System.Text.Encoding.UTF8.GetString(buffer.ToArray()));
```

**Разбор.** `CsvWriter` владеет `StreamWriter`, но не потоком: поток освобождает тот, кто его создал. Такое разделение владения предотвращает преждевременное закрытие чужих ресурсов.

## Контрольные вопросы

1. **Чем класс отличается от структуры?** Класс — ссылочный тип в управляемой куче, структура — значимый тип, копируемый по значению; структуры не поддерживают наследование от классов.
2. **Зачем нужна инкапсуляция?** Она скрывает представление данных и не даёт нарушить инварианты класса извне, оставляя единственную точку изменения состояния.
3. **Что делает `virtual` и `override`?** `virtual` разрешает переопределение метода в наследниках, `override` заменяет его реализацию, сохраняя сигнатуру базового метода.
4. **Чем интерфейс отличается от абстрактного класса?** Интерфейс не задаёт состояние и реализуется множественно; абстрактный класс может хранить поля и общую реализацию, но наследуется только одним путём.
5. **Что генерирует `record`?** Равенство по содержимому, хеш-код, читаемый `ToString`, деконструкцию и копирование через `with`.
6. **Что такое полиморфизм подтипов?** Возможность работать с наследниками через базовый тип, когда поведение выбирается по фактическому типу объекта во время выполнения.
7. **Зачем `using` и `IDisposable`?** Чтобы детерминированно освобождать внешние ресурсы, а не ждать неопределённого момента сборки мусора.
8. **Когда композиция лучше наследования?** Когда отношение не «является», а «содержит»: она слабее связывает классы и позволяет менять поведение без правки иерархии.

## Источники

- C# language reference: <https://learn.microsoft.com/dotnet/csharp/>
- Classes and objects: <https://learn.microsoft.com/dotnet/csharp/fundamentals/types/classes>
- Interfaces: <https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces>
- Records: <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record>
- Implementing `Dispose`: <https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-dispose>

Дата сверки источников: 10.12.2026.
