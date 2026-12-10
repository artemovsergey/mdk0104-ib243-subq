
using Xunit;
namespace PracticeRef;
public sealed record Expense(int Id,string Title,decimal Amount,string Category);
public sealed class InMemoryExpenses {
  private readonly List<Expense> _items=new(); private int _next=1;
  public Expense Add(string title,decimal amount,string category){ var e=new Expense(_next++,title,amount,category); _items.Add(e); return e; }
  public IReadOnlyList<Expense> All()=>_items;
}
public class ExpenseTests {
  [Fact] public void AddAssignsId(){ var r=new InMemoryExpenses(); Assert.Equal(1,r.Add("Кофе",320,"Еда").Id); Assert.Single(r.All()); }
  [Fact] public void AddMany(){ var r=new InMemoryExpenses(); r.Add("Кофе",320,"Еда"); r.Add("Метро",65,"Транспорт"); Assert.Equal(385,r.All().Sum(x=>x.Amount)); }
}
