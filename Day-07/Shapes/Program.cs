using Shapes;


Shape[] shapes =
{
    new Circle(5, "Yellow"),
    new Rectangle(4, 8, "Blue"),
    new Square(5, "Green"),
    new Triangle(3,4,5,"Red")
};

foreach (var t in shapes)
{
    t.Draw();
    Console.WriteLine($"Area = {t.CalcArea()}");
}
