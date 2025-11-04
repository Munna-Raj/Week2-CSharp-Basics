using System;

class Circle
{
    public const double PI = 3.14; 
    public double Radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double GetArea()
    {
        return PI * Radius * Radius;
    }

    public double GetPerimeter()
    {
        return 2 * PI * Radius;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Circle circle = new Circle(5);

        Console.WriteLine("Area: " + circle.GetArea());

        Circle.PI = 77.14159;

        Console.WriteLine("PI: " + Circle.PI);
    }
}
