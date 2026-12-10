using LogAnalyzer;

namespace LogAnalyzer.Tests;

public class LogEntryTests
{
    [Fact]
    public void TryParse_ValidErrorLine_ReturnsTrue()
    {
        bool ok = LogEntry.TryParse("ERROR 1250 Таймаут блокировки", out LogEntry entry);

        Assert.True(ok);
        Assert.Equal(LogLevel.Error, entry.Level);
        Assert.Equal(1250, entry.DurationMs);
        Assert.Equal("Таймаут блокировки", entry.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("INFO 12")]
    [InlineData("INFO abc сообщение")]
    [InlineData("DEBUG 5 неизвестный уровень")]
    [InlineData("WARN -3 отрицательная длительность")]
    public void TryParse_InvalidLine_ReturnsFalse(string line)
    {
        Assert.False(LogEntry.TryParse(line, out _));
    }

    [Fact]
    public void TryParse_WarnLevel_MapsToWarning()
    {
        LogEntry.TryParse("WARN 7 медленно", out LogEntry entry);

        Assert.Equal(LogLevel.Warning, entry.Level);
    }
}
