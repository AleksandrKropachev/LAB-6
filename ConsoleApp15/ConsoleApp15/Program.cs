internal class Program
{
    private static void Main(string[] args)
    {

        double x = Point.ReadDouble("Введите x для 1 точки: ");
        double y = Point.ReadDouble("Введите y для 1 точки: ");
        Point p = new Point(x, y);

        double x1 = Point.ReadDouble("Введите x для 2 точки: ");
        double y1 = Point.ReadDouble("Введите y для 2 точки: ");
        Point p1 = new Point(x1, y1);

        Point copy = new Point(p);
        Console.WriteLine("p: " + copy.ToString());

        Console.WriteLine("p1: " + p1);

        int a = (int)p;
        Console.WriteLine("int: " + a);

        
        double d = p;
        Console.WriteLine("double: " + d);

        Console.WriteLine($"{p}");
        Console.WriteLine("Расстояние до начала координат: " + p.DistanceToOrigin());

        
        p--;
        Console.WriteLine("После --: " + p);

        Point swapped = !p;
        Console.WriteLine("Swap: " + swapped);

        
        Point res1 = p - 2;
        Console.WriteLine("p - 2: " + res1);

        Point res2 = 5 - p;
        Console.WriteLine("5 - p: " + res2);

        double dist = p - p1;
        Console.WriteLine("Distance p to p1: " + dist);
    }
}