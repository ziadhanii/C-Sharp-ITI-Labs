namespace Shapes;

public class Triangle : Shape
{
    public float Dim1 { get; set; }
    public float Dim2 { get; set; }
    public float Dim3 { get; set; }

    public Triangle(float d1, float d2, float d3, string color) : base(color)
    {
        Dim1 = d1;
        Dim2 = d2;
        Dim3 = d3;
    }

    public override float CalcArea()
    {
        return (Dim1 / 2) * Dim2;
    }

    public override void Draw()
    {
        Console.WriteLine($"Drawing a {Color} Triangle");
    }
}