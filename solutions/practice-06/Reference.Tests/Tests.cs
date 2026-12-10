
using Xunit;
namespace PracticeRef;
public sealed class Counter { private int _value; public int Value=>_value; public void Add()=>Interlocked.Increment(ref _value); }
public class CounterTests {
  [Fact] public void ParallelIncrements() { var c=new Counter(); Parallel.For(0,1000,_=>c.Add()); Assert.Equal(1000,c.Value); }
  [Fact] public void SingleIncrement() { var c=new Counter(); c.Add(); Assert.Equal(1,c.Value); }
}
