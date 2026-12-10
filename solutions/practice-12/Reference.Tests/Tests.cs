
using Xunit;
namespace PracticeRef;
public sealed record Expense(int Id,string Title,decimal Amount,string Category);
public static class ExpenseQuery {
  public static IReadOnlyList<Expense> Apply(IEnumerable<Expense> source,string? category=null,int page=1,int size=2){
    var q=source.Where(x=>category is null||x.Category==category).OrderByDescending(x=>x.Amount);
    return q.Skip((page-1)*size).Take(size).ToList();
  }
}
public class QueryTests {
  [Fact] public void SortsByAmountDesc() { var r=ExpenseQuery.Apply(new[]{new Expense(1,"a",10,"x"),new Expense(2,"b",30,"x"),new Expense(3,"c",20,"x")}); Assert.Equal(30,r[0].Amount); }
  [Fact] public void FiltersAndPages() { var d=new[]{new Expense(1,"a",10,"x"),new Expense(2,"b",20,"y"),new Expense(3,"c",30,"x")}; var r=ExpenseQuery.Apply(d,"x",1,1); Assert.Single(r); Assert.Equal(30,r[0].Amount); }
  [Fact] public void SecondPage() { var d=Enumerable.Range(1,5).Select(i=>new Expense(i,"t"+i,i,"x")).ToArray(); var r=ExpenseQuery.Apply(d,null,2,2); Assert.Equal(2,r.Count); Assert.Equal(3,r[0].Amount); }
}
