using LogAnalyzer;

namespace LogAnalyzer.Tests;

public class LogSummaryTests
{
    private static LogEntry Entry(LogLevel level, int ms, string message) =>
        new() { Level = level, DurationMs = ms, Message = message };

    [Fact]
    public void Add_CountsEntriesByLevel()
    {
        var summary = new LogSummary();
        summary.Add(Entry(LogLevel.Info, 10, "a"));
        summary.Add(Entry(LogLevel.Info, 20, "b"));
        summary.Add(Entry(LogLevel.Warning, 30, "c"));
        summary.Add(Entry(LogLevel.Error, 40, "d"));

        Assert.Equal(2, summary.InfoCount);
        Assert.Equal(1, summary.WarningCount);
        Assert.Equal(1, summary.ErrorCount);
        Assert.Equal(4, summary.Total);
    }

    [Fact]
    public void Add_SumsDurations()
    {
        var summary = new LogSummary();
        summary.Add(Entry(LogLevel.Info, 10, "a"));
        summary.Add(Entry(LogLevel.Error, 90, "b"));

        Assert.Equal(100, summary.TotalMs);
    }

    [Fact]
    public void FromEntries_Empty_ReturnsZeroSummary()
    {
        LogSummary summary = LogSummary.FromEntries(new List<LogEntry>());

        Assert.Equal(0, summary.Total);
        Assert.Equal(0, summary.TotalMs);
    }

    [Fact]
    public void MaxDuration_ReturnsLargestDuration()
    {
        var entries = new List<LogEntry>
        {
            Entry(LogLevel.Info, 5, "a"),
            Entry(LogLevel.Warning, 250, "b"),
            Entry(LogLevel.Error, 90, "c")
        };

        Assert.Equal(250, LogSummary.MaxDuration(entries));
    }

    [Fact]
    public void MaxDuration_Empty_ReturnsZero()
    {
        Assert.Equal(0, LogSummary.MaxDuration(new List<LogEntry>()));
    }

    [Fact]
    public void FirstError_ReturnsFirstErrorMessage()
    {
        var entries = new List<LogEntry>
        {
            Entry(LogLevel.Info, 5, "старт"),
            Entry(LogLevel.Error, 90, "первая"),
            Entry(LogLevel.Error, 100, "вторая")
        };

        Assert.Equal("первая", LogSummary.FirstError(entries));
    }

    [Fact]
    public void FirstError_NoErrors_ReturnsNull()
    {
        var entries = new List<LogEntry> { Entry(LogLevel.Info, 5, "ok") };

        Assert.Null(LogSummary.FirstError(entries));
    }
}
