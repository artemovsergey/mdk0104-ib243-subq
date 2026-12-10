---
id: 4-p11
kind: practice
number: 17
title: "Разработка REST API"
hours: 2
prerequisites: ["4-p10"]
outcomes: ["ПК 1.2", "ПК 1.3", "ОК 2"]
sources: []
file: "course/chapter-04/practice-11.md"
planned: false
---

# Разработка REST API

**Цель:** написать консольное приложение на .NET 10 с REST API и покрыть логику тестами xUnit.
**Время:** 2 часа. **Стек:** .NET 10, C#, ASP.NET Core Minimal API, xUnit.

## Пошаговая реализация

### Шаг 1. Создание решения и проектов

```bash
dotnet new sln -n TaskApi
dotnet new web -n TaskApi
dotnet new xunit -n TaskApi.Tests
dotnet sln add TaskApi TaskApi.Tests
dotnet add TaskApi.Tests reference TaskApi
dotnet build
```

**Проверка:** команда `dotnet build` в корне решения.
**Ожидаемо:** `Build succeeded`, ошибок нет.

![Шаг 1](assets/screenshots/4-p11/step-1.svg)

### Шаг 2. Модель и сервис

Создайте `TaskApi/TaskItem.cs`:

```csharp
public record TaskItem(int Id, string Title, bool IsDone);

public class TaskService
{
    private readonly List<TaskItem> _items = [];
    private int _nextId = 1;

    public IReadOnlyList<TaskItem> GetAll() => _items;

    public TaskItem? Get(int id) =>
        _items.FirstOrDefault(t => t.Id == id);

    public TaskItem Create(string title)
    {
        var task = new TaskItem(_nextId++, title, false);
        _items.Add(task);
        return task;
    }

    public bool Update(int id, string title, bool isDone)
    {
        var index = _items.FindIndex(t => t.Id == id);
        if (index < 0) return false;
        _items[index] = _items[index] with { Title = title, IsDone = isDone };
        return true;
    }

    public bool Delete(int id) => _items.RemoveAll(t => t.Id == id) > 0;
}
```

**Проверка:** `dotnet build`.
**Ожидаемо:** проект компилируется.

### Шаг 3. Эндпоинты Minimal API

Замените содержимое `TaskApi/Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskService>();
var app = builder.Build();

app.MapGet("/api/tasks", (TaskService s) => Results.Ok(s.GetAll()));

app.MapGet("/api/tasks/{id:int}", (int id, TaskService s) =>
    s.Get(id) is { } task ? Results.Ok(task) : Results.NotFound());

app.MapPost("/api/tasks", (TaskRequest r, TaskService s) =>
{
    var task = s.Create(r.Title);
    return Results.Created($"/api/tasks/{task.Id}", task);
});

app.MapPut("/api/tasks/{id:int}", (int id, TaskRequest r, TaskService s) =>
    s.Update(id, r.Title, r.IsDone) ? Results.NoContent() : Results.NotFound());

app.MapDelete("/api/tasks/{id:int}", (int id, TaskService s) =>
    s.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();

public record TaskRequest(string Title, bool IsDone);
```

**Проверка:** `dotnet build`.
**Ожидаемо:** сборка без ошибок.

### Шаг 4. Запуск и проверка через curl

```bash
dotnet run --project TaskApi -- --urls http://localhost:5080
```

Во втором терминале:

```bash
curl http://localhost:5080/api/tasks
curl -i -X POST http://localhost:5080/api/tasks \
  -H "Content-Type: application/json" -d '{"title":"Первая задача"}'
curl http://localhost:5080/api/tasks/1
```

**Проверка:** три запроса к запущенному серверу.
**Ожидаемо:** `[]`; затем `HTTP/1.1 201 Created` и `{"id":1,"title":"Первая задача","isDone":false}`; затем та же задача. В Windows вызывайте `curl.exe`.

![Шаг 4](assets/screenshots/4-p11/step-4.svg)

### Шаг 5. Тесты xUnit

Создайте `TaskApi.Tests/TaskServiceTests.cs`:

```csharp
using Xunit;

public class TaskServiceTests
{
    [Fact]
    public void Create_AssignsIncrementingIds()
    {
        var s = new TaskService();
        Assert.Equal(1, s.Create("A").Id);
        Assert.Equal(2, s.Create("B").Id);
    }

    [Fact]
    public void Update_ChangesFields()
    {
        var s = new TaskService();
        var t = s.Create("A");
        Assert.True(s.Update(t.Id, "B", true));
        Assert.Equal(new TaskItem(1, "B", true), s.Get(t.Id));
    }

    [Fact]
    public void Delete_ReturnsFalseForUnknownId()
    {
        var s = new TaskService();
        Assert.False(s.Delete(42));
    }
}
```

**Проверка:** `dotnet test`.
**Ожидаемо:** `Passed: 3`, `Failed: 0`.

![Шаг 5](assets/screenshots/4-p11/step-5.svg)

### Шаг 6. Валидация и финальная проверка

Замените обработчик `POST`:

```csharp
app.MapPost("/api/tasks", (TaskRequest r, TaskService s) =>
{
    if (string.IsNullOrWhiteSpace(r.Title))
        return Results.BadRequest(new { error = "title is required" });
    var task = s.Create(r.Title);
    return Results.Created($"/api/tasks/{task.Id}", task);
});
```

```bash
curl -i -X POST http://localhost:5080/api/tasks \
  -H "Content-Type: application/json" -d '{"title":"  "}'
curl -i http://localhost:5080/api/tasks/999
curl -i -X DELETE http://localhost:5080/api/tasks/1
dotnet test
```

**Проверка:** коды ответов и повторный прогон тестов.
**Ожидаемо:** `400 Bad Request`, `404 Not Found`, `204 No Content`, тесты зелёные.

## Варианты заданий

| № | Ресурс | Поля | Дополнительно |
|---|---|---|---|
| 1 | books | title, author, year | фильтр `?author=` |
| 2 | students | name, group, gpa | топ-5 по gpa |
| 3 | movies | title, genre, rating | фильтр по жанру |
| 4 | orders | customer, total, status | `PATCH` статуса |
| 5 | notes | text, createdAt | поиск по подстроке |
| 6 | products | name, price, stock | товары с низким остатком |
| 7 | employees | name, position, salary | средняя зарплата |
| 8 | recipes | name, cookTime, servings | фильтр по времени |
| 9 | patients | name, policy, age | проверка номера полиса |
| 10 | flights | number, from, to, departure | фильтр по дате |
| 11 | tickets | event, price, seat | покупка меняет статус |
| 12 | courses | title, teacher, hours | группировка по преподавателю |
| 13 | cars | brand, year, plate | уникальный номер |
| 14 | rooms | name, capacity, floor | только свободные |
| 15 | tasks | title, priority, dueDate | сортировка по приоритету |

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Решение собирается и запускается | 10 |
| CRUD-эндпоинты работают | 25 |
| Логика сервиса корректна (id, update, delete) | 15 |
| Тесты xUnit покрывают основные сценарии | 20 |
| Валидация и правильные HTTP-коды | 10 |
| Структура и читаемость кода | 10 |
| Скриншоты и отчёт | 10 |

## Источники

1. Microsoft Learn. Minimal APIs overview. https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis
2. Microsoft Learn. Unit testing C# with xUnit and dotnet test. https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test
3. Microsoft Learn. .NET CLI overview. https://learn.microsoft.com/dotnet/core/tools/

Дата сверки: 10.12.2026.
