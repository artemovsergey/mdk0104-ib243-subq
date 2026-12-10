
using Xunit;
namespace PracticeRef;
public sealed class ExpenseOptions { public int MaxTitleLength {get;init;}=120; public int MaxCategoryLength {get;init;}=40;
  public bool IsValid(string title,string category)=>!string.IsNullOrWhiteSpace(title)&&title.Length<=MaxTitleLength&&!string.IsNullOrWhiteSpace(category)&&category.Length<=MaxCategoryLength; }
public class OptionsTests {
  [Fact] public void Valid() => Assert.True(new ExpenseOptions().IsValid("Кофе","Еда"));
  [Fact] public void LongTitle() => Assert.False(new ExpenseOptions{MaxTitleLength=3}.IsValid("Кофе","Еда"));
  [Fact] public void EmptyCategory() => Assert.False(new ExpenseOptions().IsValid("Кофе",""));
}
