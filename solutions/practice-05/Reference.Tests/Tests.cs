
using Xunit;
namespace PracticeRef;
public interface IReport { string Build(); }
public sealed class TextReport : IReport { public string Build()=>"отчёт"; }
public static class ReportService { public static string Render(IReport r)=>"["+r.Build()+"]"; }
public class ReportTests {
  [Fact] public void RendersText() => Assert.Equal("[отчёт]",ReportService.Render(new TextReport()));
  [Fact] public void InterfaceWorks() { IReport r=new TextReport(); Assert.False(string.IsNullOrWhiteSpace(r.Build())); }
}
