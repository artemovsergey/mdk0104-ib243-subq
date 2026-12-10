
using Xunit;
namespace PracticeRef;
public sealed class Book { public string Title {get;init;}=""; public decimal Price {get;init;} }
public sealed class Library {
  private readonly List<Book> _books = new();
  public void Add(Book b) => _books.Add(b);
  public int Count => _books.Count;
  public decimal Total => _books.Sum(b => b.Price);
}
public class LibraryTests {
  [Fact] public void AddAndTotal() { var l=new Library(); l.Add(new Book{Title="C#",Price=1200}); l.Add(new Book{Title="SQL",Price=800}); Assert.Equal(2,l.Count); Assert.Equal(2000,l.Total); }
  [Fact] public void EmptyTotal() => Assert.Equal(0,new Library().Total);
}
