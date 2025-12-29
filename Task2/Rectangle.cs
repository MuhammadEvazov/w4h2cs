using System;

namespace Task2;

public class Rectangle : Shape
{
    private double _width { get; set; }

    private double _length { get; set; }
    
    public Rectangle(string color, double width, double length) : base(color)
    {
        _width = width;
        _length = length;
    }


    public override double Area()
    {
        return _width * _length;
    }

    public override double Perimeter()
    {
        return 2 * (_width + _length);
    }
}
