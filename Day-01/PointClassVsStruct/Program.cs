namespace Day_01;

public class Program
{

    class Point
    {
        private int x;
        private int y;

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void Print()
        {
            Console.WriteLine($"({x} , {y})");
        }
    }

    //struct Point
    //{
    //    private int x;
    //    private int y;

    //    public int X
    //    {
    //        get { return x; }
    //        set { x = value; }
    //    }

    //    public int Y
    //    {
    //        get { return y; }
    //        set { y = value; }
    //    }

    //    public Point(int x, int y)
    //    {
    //        this.x = x;
    //        this.y = y;
    //    }

    //    public void Print()
    //    {
    //        Console.WriteLine($"({x} , {y})");
    //    }
    //}

    static void Main()
    {
        Console.Write("Enter x1: ");
        int x1 = int.Parse(Console.ReadLine());

        Console.Write("Enter y1: ");
        int y1 = int.Parse(Console.ReadLine());

        Console.Write("Enter x2: ");
        int x2 = int.Parse(Console.ReadLine());

        Console.Write("Enter y2: ");
        int y2 = int.Parse(Console.ReadLine());

        Point p1 = new Point(x1, y1);
        Point p2 = new Point(x2, y2);

        p1.Print();
        p2.Print();

        // Console.WriteLine(p1 == p2); // compile error in case struct 

        Console.WriteLine(p1 == p2); // run correct but print false becasuse the equality operator == checks identity equality reference comparison not state equality
    }
}