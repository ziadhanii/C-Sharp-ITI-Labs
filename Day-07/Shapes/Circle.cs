namespace Shapes;

public class Circle : Shape
{
    public float Radius { get; set; }
    public Circle()
    {
        
    }

    public Circle(float radius, string color) : base(color)
    {
        Radius = radius;
    }

    public override float CalcArea()
    {
        return (float)(Math.PI * Radius * Radius);
    }

    public override void Draw()
    {
        Console.WriteLine($"Drawing a {Color} Circle with radius {Radius}");
    }
}