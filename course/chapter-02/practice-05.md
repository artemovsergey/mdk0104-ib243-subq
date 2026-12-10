---
id: 2-p5
kind: practice
number: 9
title: "Создание интерфейсов и абстрактных классов"
hours: 2
prerequisites: ["2-p3"]
outcomes: ["ПК 1.2", "ОК 1"]
sources: []
file: "course/chapter-02/practice-05.md"
planned: false
---

# Создание интерфейсов и абстрактных классов

**Тема:** интерфейсы и абстрактные классы в C#. **Аудитория:** ИБ-243, 3 курс. **Время:** 2 часа. **Пререквизиты:** лекция 2-p5, .NET SDK 10, базовый синтаксис C#.

## Цель работы

Спроектировать банковские счета через интерфейс `IAccount` и абстрактный класс `AccountBase`, реализовать двух наследников с разной комиссией и покрыть поведение тестами xUnit.

## Что должно получиться

Solution из консольного приложения и тестового проекта: `dotnet run` показывает полиморфный вывод, `dotnet test` проходит без ошибок.

## Пошаговая реализация

### Шаг 1. Создайте solution и два проекта

Что делаем: создаём приложение, тестовый проект и связываем их ссылкой.

```bash
dotnet new sln -n Accounts
dotnet new console -n Accounts.App -o src/Accounts.App
dotnet new xunit -n Accounts.Tests -o tests/Accounts.Tests
dotnet sln add src/Accounts.App tests/Accounts.Tests
dotnet add tests/Accounts.Tests reference src/Accounts.App
dotnet build
```

**Проверка:** `dotnet build` завершился без ошибок; в дереве есть `src/Accounts.App` и `tests/Accounts.Tests`.

**Ожидаемо:** `Build succeeded.`

![Шаг 1](assets/screenshots/2-p5/step-1.svg)

### Шаг 2. Объявите интерфейс IAccount

Что делаем: фиксируем контракт, который обязан выполнять любой счёт.

```csharp
namespace Accounts.App;

public interface IAccount
{
    string Owner { get; }
    decimal Balance { get; }
    void Deposit(decimal amount);
    bool Withdraw(decimal amount);
    decimal CalculateFee(decimal amount);
}
```

**Проверка:** `dotnet build`; класс, реализующий `IAccount` не полностью, не компилируется.

**Ожидаемо:** `Build succeeded.`

### Шаг 3. Реализуйте общую логику в AccountBase

Что делаем: выносим хранение баланса и проверки в абстрактный класс; комиссию оставляем наследникам.

```csharp
namespace Accounts.App;

public abstract class AccountBase : IAccount
{
    private decimal _balance;

    protected AccountBase(string owner, decimal initial)
    {
        Owner = owner;
        _balance = initial;
    }

    public string Owner { get; }
    public decimal Balance => _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        _balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        var fee = CalculateFee(amount);
        if (amount <= 0 || _balance < amount + fee)
            return false;
        _balance -= amount + fee;
        return true;
    }

    public abstract decimal CalculateFee(decimal amount);
}
```

**Проверка:** класс помечен `abstract`, у `CalculateFee` нет тела.

**Ожидаемо:** `Build succeeded.`; выражение `new AccountBase(...)` не компилируется.

### Шаг 4. Добавьте двух наследников

Что делаем: реализуем разные правила комиссии.

```csharp
namespace Accounts.App;

public sealed class CheckingAccount(string owner, decimal initial)
    : AccountBase(owner, initial)
{
    public override decimal CalculateFee(decimal amount) => 0m;
}

public sealed class SavingsAccount(string owner, decimal initial)
    : AccountBase(owner, initial)
{
    public override decimal CalculateFee(decimal amount)
        => Math.Round(amount * 0.01m, 2);
}
```

**Проверка:** у обоих классов есть `override CalculateFee`; `dotnet build`.

**Ожидаемо:** `Build succeeded.`

### Шаг 5. Продемонстрируйте полиморфизм в Program.cs

Что делаем: работаем с обоими счетами через переменную типа `IAccount`.

```csharp
using System.Globalization;
using Accounts.App;

var accounts = new List<IAccount>
{
    new CheckingAccount("Иванов", 1000m),
    new SavingsAccount("Петрова", 1000m),
};

foreach (var account in accounts)
{
    var ok = account.Withdraw(100m);
    var balance = account.Balance.ToString(
        "F2", CultureInfo.InvariantCulture);
    Console.WriteLine($"{account.Owner}: {ok}, {balance}");
}
```

**Проверка:** `dotnet run --project src/Accounts.App`.

**Ожидаемо:**

```text
Иванов: True, 900.00
Петрова: True, 899.00
```

![Шаг 5](assets/screenshots/2-p5/step-5.svg)

### Шаг 6. Напишите тесты и прогоните их

Что делаем: удаляем заготовку и проверяем обычные и граничные случаи.

```csharp
using Accounts.App;

namespace Accounts.Tests;

public class AccountTests
{
    [Fact]
    public void Deposit_IncreasesBalance()
    {
        IAccount account = new CheckingAccount("Тест", 100m);
        account.Deposit(50m);
        Assert.Equal(150m, account.Balance);
    }

    [Fact]
    public void Withdraw_NotEnoughMoney_ReturnsFalse()
    {
        IAccount account = new SavingsAccount("Тест", 100m);
        Assert.False(account.Withdraw(100m));
        Assert.Equal(100m, account.Balance);
    }

    [Fact]
    public void Savings_ChargesOnePercentFee()
    {
        IAccount account = new SavingsAccount("Тест", 1000m);
        account.Withdraw(200m);
        Assert.Equal(798m, account.Balance);
    }
}
```

```bash
rm tests/Accounts.Tests/UnitTest1.cs
dotnet test
```

**Проверка:** все тесты прошли; среди них есть отказ при нехватке денег.

**Ожидаемо:** `Passed! - Failed: 0, Passed: 3, Skipped: 0, Total: 3`

![Шаг 6](assets/screenshots/2-p5/step-6.svg)

## Варианты заданий

| № | Счёт и правило | Приёмочный критерий |
|---|---|---|
| 1 | `CheckingAccount`, комиссия 0 | после снятия 100 с 1000 баланс 900 |
| 2 | `SavingsAccount`, 1 % | после снятия 200 с 1000 баланс 798 |
| 3 | `PremiumAccount`, 0,5 %, минимум 5 | комиссия за 200 равна 5 |
| 4 | `CreditAccount`, овердрафт 10 000 | снятие 1500 с 1000 разрешено |
| 5 | `DepositAccount`, снятие раз в месяц | второе снятие возвращает `false` |
| 6 | `CorporateAccount`, фикс 50 | после снятия 100 с 1000 баланс 850 |
| 7 | `StudentAccount`, 0 %, лимит 5000 | снятие 6000 возвращает `false` |
| 8 | `InvestmentAccount`, 0,3 %, вниз | комиссия за 333 равна 0,99 |
| 9 | `CurrencyAccount`, 2 % для не-RUB | для USD комиссия 2 % от суммы |
| 10 | `SalaryAccount`, 0 %, три снятия в день | четвёртое возвращает `false` |
| 11 | `CharityAccount`, 0 %, перевод фонду | получатель получает всю сумму |
| 12 | `EscrowAccount`, снятие при закрытии | до закрытия возвращает `false` |
| 13 | `JointAccount`, два владельца | оба видят общий баланс |
| 14 | `VirtualCard`, 1,5 %, лимит 50 000 | снятие 60 000 возвращает `false` |
| 15 | `BusinessAccount`, 0,2 %, журнал | после двух операций две записи |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Solution собирается без ошибок | 10 |
| Интерфейс `IAccount` описывает полный контракт | 10 |
| `AccountBase` хранит состояние и общую логику | 15 |
| Два наследника по-разному вычисляют комиссию | 15 |
| `Program.cs` работает через `IAccount` | 10 |
| Тесты покрывают обычные и граничные случаи | 25 |
| `dotnet test` зелёный | 10 |
| Имена, форматирование, нет магических чисел | 5 |

## Источники

1. Microsoft Learn. interface (C# Reference). https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/interface
2. Microsoft Learn. abstract (C# Reference). https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/abstract
3. Microsoft Learn. Unit testing C# with xUnit. https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit

Дата обращения: 10.12.2026.
