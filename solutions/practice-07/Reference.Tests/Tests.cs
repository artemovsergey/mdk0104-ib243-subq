
using Xunit;
namespace PracticeRef;
public sealed class SafeCounter { private readonly object _gate=new(); private int _value; public int Value { get { lock(_gate) return _value; } } public void Add() { lock(_gate) _value++; } }
public class SafeCounterTests {
  [Fact] public void ParallelLocked() { var c=new SafeCounter(); Parallel.For(0,1000,_=>c.Add()); Assert.Equal(1000,c.Value); }
  [Fact] public void NoLostUpdates() { var c=new SafeCounter(); for(int i=0;i<10;i++) c.Add(); Assert.Equal(10,c.Value); }
}
