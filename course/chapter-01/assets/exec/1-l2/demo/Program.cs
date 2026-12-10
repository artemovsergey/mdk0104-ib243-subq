using System.Globalization;

// Фиксируем культуру, чтобы вывод примеров не зависел от машины.
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (args.Length == 0)
{
    Console.WriteLine("Укажите раздел: logic, branches, patterns, "
        + "loops, foreach, arrays, collections");
    return;
}

switch (args[0])
{
    case "logic":
        ShowLogic();
        break;
    case "branches":
        ShowBranches();
        break;
    case "patterns":
        ShowPatterns();
        break;
    case "loops":
        ShowLoops();
        break;
    case "foreach":
        ShowForeach();
        break;
    case "arrays":
        ShowArrays();
        break;
    case "collections":
        ShowCollections();
        break;
    default:
        Console.WriteLine($"Неизвестный раздел: {args[0]}");
        break;
}

static void ShowLogic()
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

    int zero = 0;
    bool divided = zero != 0 && 10 / zero > 1;
    Console.WriteLine($"&& не вычислил деление: {divided}");

    bool either = true || 10 / zero > 1;
    Console.WriteLine($"|| не вычислил деление: {either}");

    int risky = 5;
    bool both = false & (++risky > 5);
    Console.WriteLine($"& вычислил справа: {both}, risky = {risky}");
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

    int code = 404;
    string message = code switch
    {
        200 => "OK",
        404 => "не найдено",
        >= 500 => "ошибка сервера",
        _ => $"код {code}",
    };
    Console.WriteLine($"HTTP {code}: {message}");

    string? empty = null;
    if (empty is null)
    {
        Console.WriteLine("строка отсутствует");
    }
    else if (empty.Length == 0)
    {
        Console.WriteLine("строка пустая");
    }
}

static void ShowPatterns()
{
    object?[] values = { 42, -7, "привет", "", null, 3.14 };
    foreach (object? value in values)
    {
        Console.WriteLine(Describe(value));
    }

    object boxed = 42;
    if (boxed is int number)
    {
        Console.WriteLine($"распаковали int: {number + 1}");
    }

    int[] pair = { 3, 8 };
    string shape = pair switch
    {
        [] => "пусто",
        [var only] => $"одно число {only}",
        [var first, var second] => $"пара {first} и {second}",
        _ => "много чисел",
    };
    Console.WriteLine($"шаблон списка: {shape}");
}

static string Describe(object? value) => value switch
{
    int n when n > 0 => $"положительное число {n}",
    int n => $"целое {n}",
    string { Length: 0 } => "пустая строка",
    string s => $"строка \"{s}\"",
    null => "нет значения",
    _ => $"другой тип: {value.GetType().Name}",
};

static void ShowLoops()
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

    int[] marks = { 5, 4, 3, 5, 2 };
    int sum = 0;
    for (int i = 0; i < marks.Length; i++)
    {
        sum += marks[i];
    }
    Console.WriteLine($"оценок {marks.Length}, сумма {sum}");
    Console.WriteLine($"средний балл {(double)sum / marks.Length}");

    for (int i = 0; i < marks.Length; i++)
    {
        if (marks[i] < 3)
        {
            Console.WriteLine($"первая двойка: индекс {i}");
            break;
        }
    }

    for (int row = 1; row <= 3; row++)
    {
        for (int col = 1; col <= 3; col++)
        {
            if (row * col == 6)
            {
                Console.WriteLine($"break при row={row}, col={col}");
                break;
            }
        }
    }

    bool found = false;
    for (int row = 1; row <= 3 && !found; row++)
    {
        for (int col = 1; col <= 3; col++)
        {
            if (row * col == 6)
            {
                Console.WriteLine($"нашли один раз: {row} x {col}");
                found = true;
                break;
            }
        }
    }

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

static void ShowForeach()
{
    int[] data = { 4, 8, 15, 16, 23, 42 };
    int sum = 0;
    foreach (int number in data)
    {
        sum += number;
    }
    Console.WriteLine($"сумма {sum}");

    foreach (int number in data)
    {
        if (number % 2 == 0)
        {
            continue;
        }
        Console.WriteLine($"нечётное: {number}");
    }

    IEnumerable<string> words = new List<string> { "if", "for", "if" };
    int ifs = 0;
    foreach (string word in words)
    {
        if (word == "if")
        {
            ifs++;
        }
    }
    Console.WriteLine($"слов if: {ifs}");

    foreach (int number in new Countdown(3))
    {
        Console.WriteLine($"отсчёт: {number}");
    }

    List<int> numbers = new() { 1, 2, 3 };
    try
    {
        foreach (int number in numbers)
        {
            numbers.Add(number * 10);
        }
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine($"изменение коллекции: {error.GetType().Name}");
    }
}

static void ShowArrays()
{
    int[] squares = new int[5];
    for (int i = 0; i < squares.Length; i++)
    {
        squares[i] = i * i;
    }
    Console.WriteLine($"массив: {string.Join(", ", squares)}");

    try
    {
        Console.WriteLine(squares[5]);
    }
    catch (IndexOutOfRangeException error)
    {
        Console.WriteLine($"squares[5]: {error.GetType().Name}");
    }

    byte[] buffer = { 10, 20, 30, 40, 50 };
    Span<byte> window = buffer.AsSpan(1, 3);
    window[0] = 99;
    Console.WriteLine($"buffer после правки: {string.Join(", ", buffer)}");
    Console.WriteLine($"window: {string.Join(", ", window.ToArray())}");

    ReadOnlySpan<byte> tail = buffer.AsSpan(buffer.Length - 2);
    int total = 0;
    foreach (byte value in tail)
    {
        total += value;
    }
    Console.WriteLine($"сумма хвоста: {total}");

    Span<int> local = stackalloc int[] { 7, 8, 9 };
    local[0] = 1;
    Console.WriteLine($"stackalloc: {local[0]}, длина {local.Length}");

    ReadOnlySpan<char> text = "МДК 01.04";
    int digits = 0;
    foreach (char symbol in text)
    {
        if (char.IsDigit(symbol))
        {
            digits++;
        }
    }
    Console.WriteLine($"цифр в строке: {digits}");
}

static void ShowCollections()
{
    List<string> queue = new() { "Отчёт", "Тест" };
    queue.Add("Демо");
    queue.Add("Сдача");
    Console.WriteLine($"в очереди: {queue.Count}, ёмкость: {queue.Capacity}");

    foreach (string task in queue)
    {
        Console.WriteLine($"- {task}");
    }

    queue.Remove("Тест");
    Console.WriteLine($"после удаления: {string.Join(", ", queue)}");
    Console.WriteLine($"есть «Демо»: {queue.Contains("Демо")}");
    Console.WriteLine($"queue[1]: {queue[1]}");

    List<int> grown = new();
    Console.Write("ёмкость по шагам:");
    foreach (int number in new[] { 1, 2, 3, 4, 5 })
    {
        grown.Add(number);
        Console.Write($" {grown.Capacity}");
    }
    Console.WriteLine();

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
    int missing = stock.GetValueOrDefault("принтер");
    Console.WriteLine($"GetValueOrDefault: {missing}");

    List<string> keys = new(stock.Keys);
    keys.Sort();
    foreach (string key in keys)
    {
        Console.WriteLine($"{key}: {stock[key]}");
    }

    string text = "кот пёс кот кот пёс сом";
    Dictionary<string, int> counts = new();
    foreach (string word in text.Split(' '))
    {
        counts[word] = counts.GetValueOrDefault(word) + 1;
    }
    Console.WriteLine($"слов 6, уникальных {counts.Count}");
    Console.WriteLine($"кот: {counts["кот"]}, сом: {counts["сом"]}");
}

// Класс, который перебирается в foreach без интерфейсов IEnumerable.
class Countdown
{
    private readonly int _start;

    public Countdown(int start) => _start = start;

    public IEnumerator<int> GetEnumerator()
    {
        for (int i = _start; i > 0; i--)
        {
            yield return i;
        }
    }
}
