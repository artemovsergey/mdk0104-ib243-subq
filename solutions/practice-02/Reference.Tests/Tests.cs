using Xunit;

namespace GradeCalculator;

public static class Stats
{
    public static double Average(int sum, int count)
        => count == 0 ? 0 : (double)sum / count;

    public static int Level(double average)
        => average >= 4.5 ? 5
        : average >= 3.5 ? 4
        : average >= 2.5 ? 3
        : 2;

    public static string Verdict(int level) => level switch
    {
        5 => "Отлично",
        4 => "Хорошо",
        3 => "Удовлетворительно",
        _ => "Нужно подтянуть"
    };
}

public class StatsTests
{
    [Fact]
    public void AverageCountsFraction() => Assert.Equal(4.0, Stats.Average(12, 3), 3);

    [Fact]
    public void AverageOfEmptyIsZero() => Assert.Equal(0, Stats.Average(0, 0));

    [Theory]
    [InlineData(4.0, 4, "Хорошо")]
    [InlineData(4.5, 5, "Отлично")]
    [InlineData(2.5, 3, "Удовлетворительно")]
    [InlineData(2.0, 2, "Нужно подтянуть")]
    public void LevelAndVerdict(double average, int level, string verdict)
    {
        Assert.Equal(level, Stats.Level(average));
        Assert.Equal(verdict, Stats.Verdict(level));
    }
}
