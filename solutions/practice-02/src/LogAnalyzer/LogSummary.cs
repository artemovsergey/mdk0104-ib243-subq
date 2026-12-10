namespace LogAnalyzer;

public sealed class LogSummary
{
    public int InfoCount { get; private set; }
    public int WarningCount { get; private set; }
    public int ErrorCount { get; private set; }
    public int TotalMs { get; private set; }

    public int Total => InfoCount + WarningCount + ErrorCount;

    public void Add(LogEntry entry)
    {
        switch (entry.Level)
        {
            case LogLevel.Info:
                InfoCount++;
                break;
            case LogLevel.Warning:
                WarningCount++;
                break;
            case LogLevel.Error:
                ErrorCount++;
                break;
        }

        TotalMs += entry.DurationMs;
    }

    public static LogSummary FromEntries(List<LogEntry> entries)
    {
        var summary = new LogSummary();
        foreach (LogEntry entry in entries)
        {
            summary.Add(entry);
        }
        return summary;
    }

    public static int MaxDuration(List<LogEntry> entries)
    {
        int max = 0;
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].DurationMs > max)
            {
                max = entries[i].DurationMs;
            }
        }
        return max;
    }

    public static string? FirstError(List<LogEntry> entries)
    {
        string? first = null;
        int i = 0;
        while (i < entries.Count)
        {
            if (entries[i].Level == LogLevel.Error)
            {
                first = entries[i].Message;
                break;
            }
            i++;
        }
        return first;
    }
}
