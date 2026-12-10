
using Xunit;
namespace PracticeRef;
public sealed record Expense(int Id,string Title,decimal Amount);
public sealed class ExpenseService {
  private readonly Dictionary<int,Expense> _items=new(); private int _next=1;
  public Expense Create(string title,decimal amount){ var e=new Expense(_next++,title,amount); _items[e.Id]=e; return e; }
  public Expense? Get(int id)=>_items.GetValueOrDefault(id);
  public bool Update(int id,string title,decimal amount){ if(!_items.ContainsKey(id)) return false; _items[id]=new Expense(id,title,amount); return true; }
  public bool Delete(int id)=>_items.Remove(id);
}
public class ServiceTests {
  [Fact] public void Crud(){ var s=new ExpenseService(); var e=s.Create("Кофе",320); Assert.Equal(e,s.Get(e.Id)); Assert.True(s.Update(e.Id,"Чай",100)); Assert.Equal(100,s.Get(e.Id)!.Amount); Assert.True(s.Delete(e.Id)); Assert.Null(s.Get(e.Id)); }
  [Fact] public void MissingReturnsFalse() => Assert.False(new ExpenseService().Update(99,"x",1));
}
