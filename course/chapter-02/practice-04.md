---
id: 2-p4
kind: practice
number: 8
title: "Реализация наследования и виртуальных методов"
hours: 2
prerequisites: ["2-p3"]
outcomes: ["ПК 1.2", "ОК 1"]
sources: []
file: "course/chapter-02/practice-04.md"
planned: false
---

# Реализация наследования и виртуальных методов

**Курс:** МДК 01.04 «Системное программирование», 09.02.07, группа ИБ-243. **Время:** 2 часа.

**Цель:** построить иерархию классов, переопределить виртуальные методы и проверить полиморфизм тестами xUnit.

**Инструменты:** .NET SDK 10, C#, xUnit.

## Пошаговая реализация

### Шаг 1. Создать solution и проекты

Создайте solution, консольный проект `Shapes` и тестовый `Shapes.Tests`, свяжите их.

```shell
mkdir ShapesApp && cd ShapesApp
dotnet new sln -n ShapesApp
dotnet new console -n Shapes -o Shapes
dotnet new xunit -n Shapes.Tests -o Shapes.Tests
dotnet sln add Shapes/Shapes.csproj Shapes.Tests/Shapes.Tests.csproj
dotnet add Shapes.Tests/Shapes.Tests.csproj reference Shapes/Shapes.csproj
```

**Проверка:** выполните `dotnet build`.

**Ожидаемо:** `Build succeeded.` и `0 Error(s)`.

![Шаг 1](assets/screenshots/2-p4/step-1.svg)

### Шаг 2. Базовый класс `Shape` с виртуальными методами

В `Shapes/Shape.cs` объявите базовый класс: `virtual` разрешает наследнику переопределить метод. `Describe()` вызывает `Area()`, и вариант выбирается по фактическому типу объекта. В `Shapes/Rectangle.cs` добавьте первый наследник с `override` и вызовом `base.Describe()`.

```csharp
namespace Shapes;

public class Shape
{
    public string Name { get; }

    public Shape(string name) => Name = name;

    public virtual double Area() => 0;

    public virtual string Describe() =>
        $"{Name}: area = {Area():F2}";
}
```

```csharp
namespace Shapes;

public class Rectangle : Shape
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
        : this("Rectangle", width, height)
    {
    }

    protected Rectangle(string name,
        double width, double height)
        : base(name)
    {
        Width = width;
        Height = height;
    }

    public override double Area() => Width * Height;

    public override string Describe() =>
        base.Describe() + $" ({Width} x {Height})";
}
```

**Проверка:** `dotnet build`.

**Ожидаемо:** сборка без ошибок и предупреждений.

### Шаг 3. Класс `Circle` и полиморфный вызов

`Circle` переопределяет только `Area()`, а `Describe()` наследует от `Shape`. В `Program.cs` методы вызываются через базовую ссылку `Shape`.

```csharp
namespace Shapes;

public class Circle : Shape
{
    public double Radius { get; }

    public Circle(double radius) : base("Circle")
    {
        Radius = radius;
    }

    public override double Area() =>
        Math.PI * Radius * Radius;
}
```

```csharp
using Shapes;

var shapes = new List<Shape>
{
    new Rectangle(3, 4),
    new Circle(2)
};

foreach (Shape shape in shapes)
{
    Console.WriteLine(shape.Describe());
}
```

**Проверка:** `dotnet run --project Shapes`.

**Ожидаемо:**

```text
Rectangle: area = 12.00 (3 x 4)
Circle: area = 12.57
```

### Шаг 4. Тесты xUnit на `Area` и `Describe`

`Theory` проверяет несколько наборов данных, `Fact` — полиморфный вызов: переменная типа `Shape` ссылается на `Circle`.

```csharp
using Shapes;
using Xunit;

namespace Shapes.Tests;

public class ShapeTests
{
    [Theory]
    [InlineData(3, 4, 12)]
    [InlineData(2.5, 2, 5)]
    public void RectangleArea_ReturnsProduct(
        double width, double height, double expected)
    {
        var rectangle = new Rectangle(width, height);

        Assert.Equal(expected, rectangle.Area(),
            precision: 2);
    }

    [Fact]
    public void Describe_UsesOverriddenArea()
    {
        Shape shape = new Circle(2);

        string text = shape.Describe();

        Assert.Contains("12.57", text);
    }
}
```

**Проверка:** `dotnet test`.

**Ожидаемо:** `Passed! - Failed: 0, Passed: 3, Skipped: 0`.

![Шаг 4](assets/screenshots/2-p4/step-4.svg)

### Шаг 5. Цепочка наследования: `Square : Rectangle`

`Square` вызывает `protected`-конструктор `Rectangle` и передаёт своё имя. Метод `Describe()` переопределён снова, но `base.Describe()` сохраняет логику родителя.

```csharp
namespace Shapes;

public class Square : Rectangle
{
    public Square(double side) : base("Square", side, side)
    {
    }

    public override string Describe() =>
        base.Describe() + $" [side = {Width}]";
}
```

Добавьте в `Program.cs` строку `shapes.Add(new Square(5));`.

**Проверка:** `dotnet run --project Shapes`.

**Ожидаемо:** третья строка — `Square: area = 25.00 (5 x 5) [side = 5]`.

### Шаг 6. Тест полиморфизма и полный прогон

Убедитесь, что `Square` через ссылку `Shape` использует площадь `Rectangle`.

```csharp
[Fact]
public void Square_IsPolymorphicRectangle()
{
    Shape shape = new Square(5);

    Assert.Equal(25, shape.Area(), precision: 2);
    Assert.Contains("(5 x 5)", shape.Describe());
}
```

**Проверка:** `dotnet test --verbosity normal`.

**Ожидаемо:** `Passed! - Failed: 0, Passed: 4, Skipped: 0`.

![Шаг 6](assets/screenshots/2-p4/step-6.svg)

## Варианты заданий

| № | Вариант | Что сделать | Проверка |
|---|---------|-------------|----------|
| 1 | Triangle | `Triangle : Shape`, формула Герона | 3, 4, 5 → 6 |
| 2 | Ellipse | `Area() = Math.PI * a * b` | a=2, b=3 → 18.85 |
| 3 | Parallelogram | `Area() = base * height` | 4, 3 → 12 |
| 4 | Trapezoid | `Area() = (a + b) / 2 * h` | 2, 4, 3 → 9 |
| 5 | Rhombus | `Area() = d1 * d2 / 2` | 6, 8 → 24 |
| 6 | RegularHexagon | `Area() = 3 * Math.Sqrt(3) / 2 * a * a` | a=2 → 10.39 |
| 7 | Sector | `Area() = 0.5 * r * r * angle` | r=2, π → 6.28 |
| 8 | Ring | `Area() = Math.PI * (R * R - r * r)` | R=3, r=1 → 25.13 |
| 9 | RightTriangle | наследник `Triangle`, свой `Describe()` | строка с катетами |
| 10 | Cube | `Area() = 6 * a * a` | a=2 → 24 |
| 11 | Sphere | `Area() = 4 * Math.PI * r * r` | r=1 → 12.57 |
| 12 | Cone | `Area() = Math.PI * r * (r + l)` | r=3, l=5 → 75.40 |
| 13 | Perimeter | `virtual double Perimeter()` в `Shape` | тесты для 2 фигур |
| 14 | Sorting | сортировка `List<Shape>` по `Area()` | порядок возрастает |
| 15 | Sealed | `sealed override` в `Square` | наследник не компилируется |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|----------|-------|
| Шаги 1–2: solution, проекты, ссылка, базовый класс с `virtual` | 20 |
| Шаг 3: `Circle`, полиморфный вывод | 15 |
| Шаг 4: `Theory` и `Fact`, все тесты зелёные | 15 |
| Шаг 5: `Square : Rectangle`, `base.Describe()` | 15 |
| Шаг 6: тест полиморфизма, полный прогон | 10 |
| Вариант задания: класс, `override`, 2 теста | 15 |
| Качество: `override` вместо `new`, именование, без дублей | 10 |

## Источники

1. Microsoft Learn. Polymorphism (C#) — https://learn.microsoft.com/dotnet/csharp/fundamentals/object-oriented/polymorphism
2. Microsoft Learn. virtual (C# reference) — https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/virtual
3. Microsoft Learn. Unit testing C# with xUnit and dotnet test — https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit

Дата обращения: 10.12.2026.
