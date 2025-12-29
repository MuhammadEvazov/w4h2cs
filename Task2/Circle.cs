using System;

namespace Task2;

public class Circle : Shape
{
    private double _radius {get;set;}

    public Circle(string color, double radius) : base(color)
    {
        _radius = radius;
    }

    public override double Area()
    {
        return 3.14 * _radius * _radius;
    }

    public override double Perimeter()
    {
        return 2 * 3.14 * _radius;
    }
}
