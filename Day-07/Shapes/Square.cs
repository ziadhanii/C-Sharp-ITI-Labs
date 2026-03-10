namespace Shapes;

public class Square : Rectangle
{
    public Square(float side, string color) : base(side, side, color)
    {
    }

    public override void Draw()
    {
        Console.WriteLine($"Drawing a {Color} Square");
    }
}