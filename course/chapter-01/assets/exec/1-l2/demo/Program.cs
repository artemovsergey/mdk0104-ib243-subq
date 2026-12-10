using System.Globalization;

// Фиксируем культуру, чтобы вывод примеров не зависел от машины.
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (args.Length == 0)
{
    Console.WriteLine("Укажите раздел: conditions, branches, while, "
        + "for, list, dictionary, choose");
    return;
}

switch (args[0])
{
    case "conditions":
        ShowConditions();
        break;
    case "branches":
        ShowBranches();
        break;
    case "while":
        ShowWhile();
        break;
    case "for":
        ShowFor();
        break;
    case "list":
        ShowList();
        break;
    case "dictionary":
        ShowDictionary();
        break;
    case "choose":
        ShowChoose();
        break;
    default:
        Console.WriteLine($"Неизвестный раздел: {args[0]}");
        break;
}

static void ShowConditions()
{
    int age = 20;
    bool adult = age >= 18;
    bool student = age < 25;
    Console.WriteLine($"взрослый: {adult}, студент: {student}");
    Console.WriteLine($"оба условия: {adult && student}");
    Console.WriteLine($"хотя бы одно: {adult || student}");
    Console.WriteLine($"отрицание: {!adult}");

    string? name = null;
    bool safe = name != null && name.Length > 3;
    Console.WriteLine($"безопасная проверка: {safe}");

    int score = 78;
    bool good = score >= 60 && score < 90;
    Console.WriteLine($"78 в диапазоне [60; 90): {good}");
}

static void ShowBranches()
{
    int score = 78;
    if (score >= 90)
    {
        Console.WriteLine("оценка: отлично");
    }
    else if (score >= 75)
    {
        Console.WriteLine("оценка: хорошо");
    }
    else if (score >= 60)
    {
        Console.WriteLine("оценка: удовлетворительно");
    }
    else
    {
        Console.WriteLine("оценка: неудовлетворительно");
    }

    string level = score switch
    {
        >= 90 => "высокий",
        >= 75 => "средний",
        >= 60 => "базовый",
        _ => "низкий",
    };
    Console.WriteLine($"switch-выражение: {level}");
}

static void ShowWhile()
{
    int power = 1;
    int steps = 0;
    while (power < 100)
    {
        power *= 2;
        steps++;
    }
    Console.WriteLine($"2 в степени {steps} = {power}");

    int countdown = 3;
    do
    {
        Console.WriteLine($"осталось: {countdown}");
        countdown--;
    }
    while (countdown > 0);

    int n = 27;
    int divisor = 2;
    while (divisor <= n)
    {
        if (n % divisor == 0)
        {
            Console.WriteLine($"наименьший делитель 27: {divisor}");
            break;
        }
        divisor++;
    }
}

static void ShowFor()
{
    int[] marks = { 5, 4, 3, 5, 2 };
    int sum = 0;
    for (int i = 0; i < marks.Length; i++)
    {
        sum += marks[i];
    }
    Console.WriteLine($"оценок {marks.Length}, сумма {sum}");
    Console.WriteLine($"средний балл {(double)sum / marks.Length}");

    for (int i = marks.Length - 1; i >= 0; i--)
    {
        Console.Write($"{marks[i]} ");
    }
    Console.WriteLine();
}

static void ShowList()
{
    List<string> queue = new() { "Отчёт", "Тест" };
    queue.Add("Демо");
    queue.Add("Сдача");
    Console.WriteLine($"в очереди: {queue.Count}");

    foreach (string task in queue)
    {
        Console.WriteLine($"- {task}");
    }

    queue.Remove("Тест");
    Console.WriteLine($"после удаления: {string.Join(", ", queue)}");
    Console.WriteLine($"есть «Демо»: {queue.Contains("Демо")}");
}

static void ShowDictionary()
{
    Dictionary<string, int> stock = new()
    {
        ["клавиатура"] = 12,
        ["мышь"] = 7,
        ["монитор"] = 3,
    };
    stock["мышь"] += 5;
    stock.Add("кабель", 20);
    Console.WriteLine($"мышей: {stock["мышь"]}");

    if (stock.TryGetValue("монитор", out int monitors))
    {
        Console.WriteLine($"мониторов: {monitors}");
    }

    if (!stock.TryGetValue("принтер", out int printers))
    {
        Console.WriteLine($"принтеров нет, получено {printers}");
    }
    Console.WriteLine(
        $"GetValueOrDefault: {stock.GetValueOrDefault("принтер")}");

    List<string> keys = new(stock.Keys);
    keys.Sort();
    foreach (string key in keys)
    {
        Console.WriteLine($"{key}: {stock[key]}");
    }
}

static void ShowChoose()
{
    string text = "кот пёс кот кот пёс сом";
    string[] words = text.Split(' ');
    Dictionary<string, int> counts = new();
    foreach (string word in words)
    {
        counts[word] = counts.GetValueOrDefault(word) + 1;
    }
    Console.WriteLine($"слов {words.Length}, уникальных {counts.Count}");
    Console.WriteLine($"кот: {counts["кот"]}, сом: {counts["сом"]}");

    int[] data = { 4, 8, 15, 16, 23, 42 };
    bool has23 = Array.IndexOf(data, 23) >= 0;
    Console.WriteLine($"23 в массиве: {has23}");
}
