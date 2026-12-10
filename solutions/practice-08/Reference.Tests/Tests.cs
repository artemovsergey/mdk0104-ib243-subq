
using Xunit;
namespace PracticeRef;
public static class AsyncSum { public static async Task<int> SumAsync(IEnumerable<int> values) { await Task.Yield(); return values.Sum(); } }
public class AsyncTests {
  [Fact] public async Task Sums() => Assert.Equal(6,await AsyncSum.SumAsync(new[]{1,2,3}));
  [Fact] public async Task Empty() => Assert.Equal(0,await AsyncSum.SumAsync(Array.Empty<int>()));
}
