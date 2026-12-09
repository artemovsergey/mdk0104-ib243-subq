using System.Globalization;

// Фиксируем культуру, чтобы вывод примеров не зависел от машины.
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (args.Length == 0)
{
    string group = "ИБ-243";
    Console.WriteLine($"Привет, {group}!");
    return;
}

switch (args[0])
{
    case "ints":
        ShowIntegralTypes();
        break;
    case "floats":
        ShowFloatingPoint();
        break;
    case "conversions":
        ShowConversions();
        break;
    case "checked":
        ShowChecked();
        break;
    case "strings":
        ShowStrings();
        break;
    case "nullable":
        ShowNullable();
        break;
    default:
        Console.WriteLine($"Неизвестный раздел: {args[0]}");
        break;
}

static void ShowIntegralTypes()
{
    Console.WriteLine($"int:   {sizeof(int)} байта, " +
        $"{int.MinValue}..{int.MaxValue}");
    Console.WriteLine($"uint:  {sizeof(uint)} байт, " +
        $"{uint.MinValue}..{uint.MaxValue}");
    Console.WriteLine($"long:  {sizeof(long)} байт, " +
        $"{long.MinValue}..{long.MaxValue}");
    Console.WriteLine($"short: {sizeof(short)} байта, " +
        $"{short.MinValue}..{short.MaxValue}");
    Console.WriteLine($"byte:  {sizeof(byte)} байт, " +
        $"{byte.MinValue}..{byte.MaxValue}");

    int million = 1_000_000;
    int hex = 0x2A;
    int binary = 0b101010;
    Console.WriteLine($"литералы: {million}, {hex}, {binary}");
}

static void ShowFloatingPoint()
{
    double sum = 0.1 + 0.2;
    Console.WriteLine($"double: 0.1 + 0.2 = {sum}");
    Console.WriteLine($"double: sum == 0.3? {sum == 0.3}");

    decimal exact = 0.1m + 0.2m;
    Console.WriteLine($"decimal: 0.1 + 0.2 = {exact}");

    float third = 1f / 3f;
    double thirdDouble = 1.0 / 3.0;
    decimal thirdDecimal = 1m / 3m;
    Console.WriteLine($"1/3 float:   {third}");
    Console.WriteLine($"1/3 double:  {thirdDouble}");
    Console.WriteLine($"1/3 decimal: {thirdDecimal}");

    double zero = 0.0;
    double nan = zero / zero;
    double nan2 = zero / zero;
    Console.WriteLine($"0.0 / 0.0 = {nan}");
    Console.WriteLine($"NaN == NaN? {nan == nan2}");
    Console.WriteLine($"double.IsNaN: {double.IsNaN(nan)}");
}

static void ShowConversions()
{
    int apples = 7;
    long big = apples;
    Console.WriteLine($"неявно int -> long: {big}");

    long huge = 3_000_000_000;
    int cut = (int)huge;
    Console.WriteLine($"явно long -> int: {huge} стало {cut}");

    double price = 99.9;
    int truncated = (int)price;
    int rounded = Convert.ToInt32(price);
    Console.WriteLine($"приведение: {truncated}, Convert: {rounded}");
    Console.WriteLine($"2.5: (int) {(int)2.5}, Convert {Convert.ToInt32(2.5)}");
    Console.WriteLine($"3.5: (int) {(int)3.5}, Convert {Convert.ToInt32(3.5)}");

    string text = "123";
    int parsed = int.Parse(text);
    bool ok = int.TryParse("12a", out int failed);
    Console.WriteLine($"Parse: {parsed}, TryParse: {ok}, результат {failed}");
}

static void ShowChecked()
{
    int max = int.MaxValue;
    int wrapped = max + 1;
    Console.WriteLine($"unchecked: MaxValue + 1 = {wrapped}");

    try
    {
        int crash = checked(max + 1);
        Console.WriteLine(crash);
    }
    catch (OverflowException error)
    {
        Console.WriteLine($"checked бросил {error.GetType().Name}");
    }
}

static void ShowStrings()
{
    string name = "ИБ-243";
    string greeting = $"Группа {name}, длина {name.Length}";
    Console.WriteLine(greeting);

    string csv = "C#, .NET, SQLite";
    string replaced = csv.Replace("SQLite", "EF Core");
    Console.WriteLine($"исходная: {csv}");
    Console.WriteLine($"замена:   {replaced}");

    string[] parts = csv.Split(", ");
    Console.WriteLine($"частей {parts.Length}: {string.Join(" | ", parts)}");

    string a = "42";
    string b = string.Concat("4", "2");
    Console.WriteLine($"a == b: {a == b}");
    Console.WriteLine($"ReferenceEquals: {ReferenceEquals(a, b)}");
}

static void ShowNullable()
{
    int? missing = null;
    Console.WriteLine($"missing.HasValue: {missing.HasValue}");
    Console.WriteLine($"missing ?? 0: {missing ?? 0}");

    int? found = 42;
    Console.WriteLine($"found.Value: {found.Value}");

    try
    {
        Console.WriteLine(missing.Value);
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine($"missing.Value: {error.GetType().Name}");
    }

    string? maybeName = null;
    Console.WriteLine($"maybeName?.Length: {maybeName?.Length}");
    Console.WriteLine($"maybeName?.Length ?? -1: " +
        $"{maybeName?.Length ?? -1}");

    int total = 0;
    int? bonus = null;
    total += bonus ?? 0;
    Console.WriteLine($"total после ?? 0: {total}");
}
