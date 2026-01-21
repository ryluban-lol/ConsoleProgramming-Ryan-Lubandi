// See https://aka.ms/new-console-template for more information
class Triangle : Shape, IShape
{
    public double Hypotenuese { get; set; }

    public double getArea()
    {
        return Length * Height * Hypotenuese;
    }
}