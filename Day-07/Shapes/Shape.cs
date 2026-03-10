namespace Shapes;

public abstract class Shape
{
    public string Color { get; set; }

    public Shape()
    {
        Color = "Unknown";
    }

    public Shape(string color)
    {
        Color = color;
    }

    public abstract float CalcArea();

    public virtual void Draw()
    {
        Console.WriteLine($"Drawing a {Color} shape");
    }
}