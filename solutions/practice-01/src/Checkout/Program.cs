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
