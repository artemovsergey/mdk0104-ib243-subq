namespace LogAnalyzer;

public enum LogLevel
{
    Info,
    Warning,
    Error
}

public sealed class LogEntry
{
    public LogLevel Level { get; init; }
    public int DurationMs { get; init; }
    public string Message { get; init; } = "";

    public static bool TryParse(string line, out LogEntry entry)
    {
        entry = null!;
        if (string.IsNullOrWhiteSpace(line))
        {
            return false;
        }

        string[] parts = line.Split(' ', 3);
        if (parts.Length < 3)
        {
            return false;
        }

        if (!int.TryParse(parts[1], out int duration) || duration < 0)
        {
            return false;
        }

        LogLevel level;
        switch (parts[0])
        {
            case "INFO":
                level = LogLevel.Info;
                break;
            case "WARN":
                level = LogLevel.Warning;
                break;
            case "ERROR":
                level = LogLevel.Error;
                break;
            default:
                return false;
        }

        entry = new LogEntry
        {
            Level = level,
            DurationMs = duration,
            Message = parts[2]
        };
        return true;
    }
}
