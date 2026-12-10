
using Xunit;
namespace PracticeRef;
public abstract class Shape { public abstract double Area(); }
public sealed class Circle : Shape { public double R {get;init;} public override double Area()=>Math.PI*R*R; }
public sealed class Rectangle : Shape { public double W {get;init;} public double H {get;init;} public override double Area()=>W*H; }
public class ShapeTests {
  [Fact] public void CircleArea() => Assert.Equal(Math.PI*4,new Circle{R=2}.Area(),3);
  [Fact] public void RectangleArea() => Assert.Equal(12,new Rectangle{W=3,H=4}.Area(),3);
  [Fact] public void Polymorphism() { Shape[] s={new Circle{R=1},new Rectangle{W=2,H=3}}; Assert.Equal(2,s.Length); Assert.All(s,x=>Assert.True(x.Area()>0)); }
}
