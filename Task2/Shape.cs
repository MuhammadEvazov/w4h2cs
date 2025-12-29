using System;

namespace Task2;

public abstract class Shape
{
    private string _color {get;set;} = string.Empty;

    public Shape(string color)
    {
        _color = color;
    }
    public abstract double Area();

    public abstract double Perimeter();

    public override string ToString()
    {
        return $"Color: {_color}";
    }
}
