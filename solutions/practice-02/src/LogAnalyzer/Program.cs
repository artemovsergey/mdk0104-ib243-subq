using LogAnalyzer;

if (args.Length == 0)
{
    Console.Error.WriteLine("Укажите путь к файлу журнала.");
    return 1;
}

string path = args[0];
if (!File.Exists(path))
{
    Console.Error.WriteLine($"Файл не найден: {path}");
    return 1;
}

var entries = new List<LogEntry>();
int skipped = 0;
int lines = 0;

foreach (string line in File.ReadLines(path))
{
    lines++;
    if (!LogEntry.TryParse(line, out LogEntry entry))
    {
        skipped++;
        continue;
    }
    entries.Add(entry);
}

LogSummary summary = LogSummary.FromEntries(entries);
int maxMs = LogSummary.MaxDuration(entries);
string? firstError = LogSummary.FirstError(entries);

Console.WriteLine(
    $"Строк: {lines}, разобрано: {entries.Count}, пропущено: {skipped}");
Console.WriteLine(
    $"INFO: {summary.InfoCount}  WARN: {summary.WarningCount}  " +
    $"ERROR: {summary.ErrorCount}");
Console.WriteLine($"Суммарное время: {summary.TotalMs} мс, максимум: {maxMs} мс");
Console.WriteLine(firstError is null ? "Ошибок нет" : $"Первая ошибка: {firstError}");
return 0;
