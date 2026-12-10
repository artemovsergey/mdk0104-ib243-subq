---
id: 4-p9
kind: practice
number: 15
title: "Подходы Code First и Database First"
hours: 2
prerequisites: ["4-l5"]
outcomes: ["ПК 1.2", "ОК 2"]
sources: []
file: "course/chapter-04/practice-09.md"
planned: false
---

# Подходы Code First и Database First

**МДК 01.04 «Системное программирование»** · 09.02.07 · ИБ-243 · 3 курс · 2 часа

**Цель:** собрать консольное приложение .NET 10, получить базу SQLite из C#-модели (Code First), затем получить C#-модель из готовой базы (Database First) и закрепить работу сервиса тестами xUnit.

**Стек:** .NET 10 SDK, C#, EF Core 10, SQLite, xUnit. Скриншоты: `assets/screenshots/4-p9/`.

## Пошаговая реализация

### Шаг 1. Создаём решение и проекты

Создаём solution, консольное приложение и тестовый проект, связываем их.

```bash
dotnet new sln -n NotesApp
dotnet new console -n NotesApp -o src/NotesApp
dotnet new xunit -n NotesApp.Tests -o tests/NotesApp.Tests
dotnet sln add src/NotesApp tests/NotesApp.Tests
dotnet add tests/NotesApp.Tests reference src/NotesApp
dotnet add src/NotesApp package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/NotesApp package Microsoft.EntityFrameworkCore.Design
```

**Проверка:** `dotnet build`.

![Шаг 1](assets/screenshots/4-p9/step-1.svg)

**Ожидаемо:** `Build succeeded`, `0 Error(s)`; тестовый проект видит типы из `NotesApp`.

### Шаг 2. Code First: описываем модель

Создаём сущность `Note` и контекст `NotesContext` — схему базы EF Core построит по этому коду.

```csharp
// src/NotesApp/Note.cs
public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

```csharp
// src/NotesApp/NotesContext.cs
using Microsoft.EntityFrameworkCore;

public class NotesContext : DbContext
{
    public NotesContext() { }

    public NotesContext(DbContextOptions<NotesContext> options)
        : base(options) { }

    public DbSet<Note> Notes => Set<Note>();

    protected override void OnConfiguring(
        DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            options.UseSqlite("Data Source=notes.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder builder) =>
        builder.Entity<Note>().Property(n => n.Title)
            .IsRequired().HasMaxLength(200);
}
```

**Проверка:** `dotnet build`.

**Ожидаемо:** сборка проходит, ошибок нет.

### Шаг 3. Code First: миграция и база

Фабрика нужна EF-инструментам, чтобы создать контекст без запуска приложения. Все EF-команды выполняются из `src/NotesApp`.

```csharp
// src/NotesApp/NotesContextFactory.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class NotesContextFactory
    : IDesignTimeDbContextFactory<NotesContext>
{
    public NotesContext CreateDbContext(string[] args)
    {
        var options =
            new DbContextOptionsBuilder<NotesContext>()
                .UseSqlite("Data Source=notes.db")
                .Options;
        return new NotesContext(options);
    }
}
```

```bash
cd src/NotesApp
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet ef migrations list
```

**Проверка:** последняя команда.

![Шаг 3](assets/screenshots/4-p9/step-3.svg)

**Ожидаемо:** `InitialCreate` без пометки `(Pending)`; появились каталог `Migrations/` и файл `notes.db`.

### Шаг 4. Database First: обратная инженерия

Создаём проект-приёмник и генерируем классы из уже существующей `notes.db`.

```bash
# из корня решения
dotnet new console -n NotesApp.Scaffold -o src/NotesApp.Scaffold
dotnet sln add src/NotesApp.Scaffold
dotnet add src/NotesApp.Scaffold package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/NotesApp.Scaffold package Microsoft.EntityFrameworkCore.Design
```

```bash
# из каталога src/NotesApp
dotnet ef dbcontext scaffold "Data Source=notes.db" \
  Microsoft.EntityFrameworkCore.Sqlite \
  --project ../NotesApp.Scaffold --startup-project . \
  --context LegacyNotesContext --output-dir Models
```

**Проверка:** `dotnet build`.

**Ожидаемо:** в `src/NotesApp.Scaffold` появились `Models/Note.cs` и `LegacyNotesContext.cs` с `DbSet<Note> Notes`; сборка проходит.

### Шаг 5. Сервис и консольное приложение

Переносим работу с базой в `NoteService` и вызываем его из `Program.cs`.

```csharp
// src/NotesApp/NoteService.cs
public class NoteService
{
    private readonly NotesContext _context;

    public NoteService(NotesContext context) =>
        _context = context;

    public Note Add(string title, string body)
    {
        var note = new Note { Title = title, Body = body };
        _context.Notes.Add(note);
        _context.SaveChanges();
        return note;
    }

    public IReadOnlyList<Note> GetAll() =>
        _context.Notes.ToList();

    public bool Delete(int id)
    {
        var note = _context.Notes.Find(id);
        if (note is null) return false;
        _context.Notes.Remove(note);
        _context.SaveChanges();
        return true;
    }
}
```

```csharp
// src/NotesApp/Program.cs
using Microsoft.EntityFrameworkCore;

using var context = new NotesContext();
context.Database.Migrate();
var service = new NoteService(context);

service.Add("Первая заметка", "Code First работает");
foreach (var note in service.GetAll())
    Console.WriteLine($"{note.Id}: {note.Title}");
```

**Проверка:** `dotnet run` из `src/NotesApp`.

**Ожидаемо:** в консоли `1: Первая заметка`; повторный запуск не падает — миграция уже применена.

### Шаг 6. Тесты xUnit

Проверяем сервис на in-memory SQLite: соединение остаётся открытым, иначе база исчезает между командами.

```csharp
// tests/NotesApp.Tests/NoteServiceTests.cs
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public class NoteServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly NotesContext _context;
    private readonly NoteService _service;

    public NoteServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<NotesContext>()
            .UseSqlite(_connection).Options;
        _context = new NotesContext(options);
        _context.Database.EnsureCreated();
        _service = new NoteService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public void Add_SavesNoteWithId()
    {
        var note = _service.Add("Тема", "Текст");
        Assert.True(note.Id > 0);
        Assert.Single(_service.GetAll());
    }

    [Fact]
    public void Delete_ExistingNote_ReturnsTrue()
    {
        var note = _service.Add("Тема", "Текст");
        Assert.True(_service.Delete(note.Id));
        Assert.Empty(_service.GetAll());
    }

    [Fact]
    public void Delete_UnknownId_ReturnsFalse()
    {
        Assert.False(_service.Delete(999));
    }
}
```

**Проверка:** `dotnet test`.

![Шаг 6](assets/screenshots/4-p9/step-6.svg)

**Ожидаемо:** `Passed! - Failed: 0, Passed: 3, Skipped: 0`.

## Варианты заданий

| № | Вариант | Code First | Database First |
|---|---|---|---|
| 1 | Заметки | Note, Tag | таблица Tags, many-to-many |
| 2 | Библиотека | Book, Author | таблица Authors, внешний ключ |
| 3 | Склад | Product, Category | таблица Categories, CategoryId |
| 4 | Расписание | Lesson, Group | таблица Groups, связь |
| 5 | Кино | Movie, Genre | таблица Genres, связь |
| 6 | Кулинария | Recipe, Ingredient | таблица Ingredients, связь |
| 7 | Фитнес | Workout, Exercise | таблица Exercises, связь |
| 8 | Клиника | Patient, Appointment | таблица Patients, внешний ключ |
| 9 | Музыка | Album, Track | таблица Albums, связь |
| 10 | Автосервис | Car, Repair | таблица Cars, внешний ключ |
| 11 | Туризм | Tour, Booking | таблица Tours, связь |
| 12 | Учёба | Student, Course | таблица Courses, many-to-many |
| 13 | Игры | Game, Studio | таблица Studios, внешний ключ |
| 14 | Финансы | Account, Transaction | таблица Accounts, связь |
| 15 | Доставка | Order, Courier | таблица Couriers, внешний ключ |

Номер варианта — номер в журнале по модулю 15. Каждый вариант сдаётся с тестами.

## Критерии оценивания (100 баллов)

| Критерий | Баллы |
|---|---|
| Решение собирается, все проекты в solution | 10 |
| Code First: модель, конфигурация, миграция, `notes.db` | 20 |
| Database First: scaffold и анализ сгенерированного кода | 20 |
| Сервис `NoteService` и запуск консольного приложения | 15 |
| Тесты xUnit: 3 теста, все проходят | 20 |
| Качество кода: имена, форматирование, отсутствие дублей | 10 |
| Защита: объяснить разницу подходов и когда какой выбрать | 5 |
| **Итого** | **100** |

## Источники

- Microsoft Learn. [Getting Started with EF Core](https://learn.microsoft.com/ef/core/get-started/overview/first-app)
- Microsoft Learn. [Reverse Engineering (Database First)](https://learn.microsoft.com/ef/core/managing-schemas/scaffolding)
- xUnit.net. [Getting Started](https://xunit.net/docs/getting-started/v3/getting-started)

Дата актуализации: 10.12.2026.
