using System;

    internal class Point
    {

    
    private double x;
    private double y;

    
    public double X
    {
        get { return x; }
        set { x = value; }
    }

    public double Y
    {
        get { return y; }
        set { y = value; }
    }

    public static double ReadDouble(string message)
    {
        double value;

        Console.Write(message);

        while (!double.TryParse(Console.ReadLine(), out value))
        {
            Console.WriteLine("Ошибка! Введите число:");
        }

        return value;
    }

    public Point()
    {
        x = 0;
        y = 0;
    }

    
    public Point(double x, double y)
    {
        this.x = x;
        this.y = y;
    }

    public Point(Point p)
    {
        this.X = p.X;
        this.Y = p.Y;
    }



    public double DistanceToOrigin()
    {
        return Math.Sqrt(x * x + y * y);
    }


    public static explicit operator int(Point p)
    {
        return (int)p.X;
    }

    public static implicit operator double(Point p)
    {
        return p.Y;
    }

    
    public static Point operator --(Point p)
    {
        return new Point(p.x - 1, p.y - 1);
    }

    
    public static Point operator !(Point p)
    {
        return new Point(p.y, p.x);
    }

    
    public static Point operator -(Point p, int value)
    {
        return new Point(p.x - value, p.y);
    }

 
    public static Point operator -(int value, Point p)
    {
        return new Point(p.x, p.y - value);
    }

    
    public static double operator -(Point p, Point p1)
    {
        return Math.Sqrt(
            (p.x - p1.x) * (p.x - p1.x) +
            (p.y - p1.y) * (p.y - p1.y)
        );
    }


    
    public override string ToString()
    {
        return "Point: x = " + x + ", y = " + y;
    }
}
