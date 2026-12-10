---
id: 2-p3
kind: practice
number: 7
title: "Создание классов и объектов"
hours: 2
prerequisites: ["2-l3"]
outcomes: ["ПК 1.2", "ОК 1"]
sources: []
file: "course/chapter-02/practice-03.md"
planned: false
---

# Создание классов и объектов

Цель: реализовать иерархию классов на C# и покрыть её тестами xUnit.

## Пошаговая реализация

### Шаг 1. Создаём solution и проекты

Что делаем: создаём solution `BankApp`, консольный проект и проект тестов xUnit, связываем их.

```bash
dotnet new sln -n BankApp
dotnet new console -n BankApp -o src/BankApp
dotnet new xunit -n BankApp.Tests -o tests/BankApp.Tests
dotnet sln add src/BankApp tests/BankApp.Tests
dotnet add tests/BankApp.Tests reference src/BankApp
```

**Проверка:** `dotnet build`

**Ожидаемо:** `Build succeeded.` и `0 Warning(s)` для обоих проектов.

![Шаг 1](assets/screenshots/2-p3/step-1.svg)

### Шаг 2. Базовый класс BankAccount

Что делаем: создаём класс с инкапсуляцией: состояние доступно только через свойства, а конструктор проверяет аргументы.

```csharp
// src/BankApp/Domain/BankAccount.cs
namespace BankApp.Domain;

public class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; protected set; }

    public BankAccount(string owner, decimal initialBalance = 0m)
    {
        if (string.IsNullOrWhiteSpace(owner))
        {
            throw new ArgumentException(
                "Owner is required.", nameof(owner));
        }

        if (initialBalance < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(initialBalance));
        }

        Owner = owner;
        Balance = initialBalance;
    }
}
```

**Проверка:** `dotnet build src/BankApp`

**Ожидаемо:** сборка успешна; `Owner` доступен только для чтения, `Balance` нельзя изменить снаружи класса.

### Шаг 3. Операции Deposit и Withdraw

Что делаем: добавляем пополнение и снятие денег с проверкой аргументов; методы помечаем `virtual`, чтобы наследники могли их переопределить.

```csharp
public virtual void Deposit(decimal amount)
{
    if (amount <= 0)
    {
        throw new ArgumentOutOfRangeException(nameof(amount));
    }

    Balance += amount;
}

public virtual void Withdraw(decimal amount)
{
    if (amount <= 0)
    {
        throw new ArgumentOutOfRangeException(nameof(amount));
    }

    if (amount > Balance)
    {
        throw new InvalidOperationException("Insufficient funds.");
    }

    Balance -= amount;
}
```

**Проверка:** `dotnet build src/BankApp`

**Ожидаемо:** `Build succeeded.` Методы доступны у объекта `BankAccount`.

### Шаг 4. Наследник SavingsAccount

Что делаем: создаём сберегательный счёт: он наследует `BankAccount`, хранит ставку и берёт комиссию 1 % при снятии через `override`.

```csharp
// src/BankApp/Domain/SavingsAccount.cs
namespace BankApp.Domain;

public sealed class SavingsAccount : BankAccount
{
    public decimal InterestRate { get; }

    public SavingsAccount(string owner, decimal initialBalance,
        decimal interestRate)
        : base(owner, initialBalance)
    {
        if (interestRate is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(interestRate));
        }

        InterestRate = interestRate;
    }

    public override void Withdraw(decimal amount)
    {
        const decimal feeRate = 0.01m;
        base.Withdraw(amount + amount * feeRate);
    }

    public decimal CalculateInterest()
        => Balance * InterestRate;
}
```

**Проверка:** `dotnet build src/BankApp`

**Ожидаемо:** `Build succeeded.` `SavingsAccount` компилируется как наследник `BankAccount`.

![Шаг 4](assets/screenshots/2-p3/step-4.svg)

### Шаг 5. Тесты xUnit

Что делаем: проверяем успешный сценарий, границу баланса и исключения; повторяющиеся данные выносим в `[Theory]`.

```csharp
// tests/BankApp.Tests/BankAccountTests.cs
using BankApp.Domain;
using Xunit;

namespace BankApp.Tests;

public class BankAccountTests
{
    [Fact]
    public void Deposit_IncreasesBalance()
    {
        var account = new BankAccount("Ivanov", 100m);

        account.Deposit(50m);

        Assert.Equal(150m, account.Balance);
    }

    [Fact]
    public void Withdraw_AboveBalance_Throws()
    {
        var account = new BankAccount("Ivanov", 100m);

        Assert.Throws<InvalidOperationException>(
            () => account.Withdraw(150m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Deposit_NonPositive_Throws(int amount)
    {
        var account = new BankAccount("Ivanov");

        Assert.Throws<ArgumentOutOfRangeException>(
            () => account.Deposit(amount));
    }

    [Fact]
    public void SavingsWithdraw_ChargesFee()
    {
        var account = new SavingsAccount("Petrov", 1000m, 0.05m);

        account.Withdraw(100m);

        Assert.Equal(899m, account.Balance);
    }
}
```

**Проверка:** `dotnet test`

**Ожидаемо:** все кейсы пройдены, `Failed: 0`.

### Шаг 6. Финальный прогон и чистота кода

Что делаем: форматируем решение и запускаем весь набор тестов ещё раз.

```bash
dotnet format
dotnet test
```

**Проверка:** `dotnet test --no-build`

**Ожидаемо:**

```text
Passed!  - Failed:     0, Passed:     5, Skipped:     0,
Total:     5, Duration: 52 ms - BankApp.Tests.dll (net10.0)
```

После `dotnet format` файлы не меняются, все 5 кейсов зелёные.

![Шаг 6](assets/screenshots/2-p3/step-6.svg)

## Варианты заданий

| № | Домен | Базовый класс | Наследник | Ключевые методы | Тестов |
|---|---|---|---|---|---|
| 1 | Банк | BankAccount | SavingsAccount | Deposit, Withdraw | 5 |
| 2 | Библиотека | LibraryItem | Book | Borrow, Return | 5 |
| 3 | Автосалон | Vehicle | Car | Start, Refuel | 5 |
| 4 | Аптека | Medicine | PrescriptionDrug | Sell, Restock | 5 |
| 5 | Колледж | Student | GraduateStudent | Enroll, PassExam | 5 |
| 6 | Магазин | Order | DiscountedOrder | AddItem, Checkout | 5 |
| 7 | Гостиница | Room | Suite | Book, CheckOut | 5 |
| 8 | Авиакомпания | Flight | CharterFlight | Board, Delay | 5 |
| 9 | Фитнес-клуб | Membership | VipMembership | Freeze, Renew | 5 |
| 10 | Зоопарк | Animal | Mammal | Feed, Move | 5 |
| 11 | Склад | StockItem | PerishableItem | Add, Remove | 5 |
| 12 | Телеком | Subscriber | CorporateSubscriber | TopUp, Charge | 5 |
| 13 | Больница | Patient | Inpatient | Admit, Discharge | 5 |
| 14 | Автосервис | RepairOrder | WarrantyRepair | AddWork, Close | 5 |
| 15 | Игра | Player | Mage | Move, CastSpell | 5 |

Номер варианта студент согласует с преподавателем.

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Решение собирается: `dotnet build` без ошибок | 10 |
| Инкапсуляция: состояние закрыто, доступ через свойства | 15 |
| Конструктор проверяет аргументы и бросает исключения | 15 |
| Наследование и `override` для двух классов и более | 15 |
| Тесты xUnit: минимум 5 кейсов, `[Fact]`, `[Theory]`, `Assert.Throws` | 20 |
| Все тесты зелёные: `dotnet test` | 10 |
| Читаемость: имена, структура каталогов, нет мёртвого кода | 5 |
| Защита: объяснение кода и ответы на вопросы | 10 |

## Источники

1. [C# documentation](https://learn.microsoft.com/dotnet/csharp/)
2. [Unit testing C# with xUnit and dotnet test](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit)
3. [xUnit.net documentation](https://xunit.net/docs/getting-started)

Дата сверки источников: 10.12.2026.
