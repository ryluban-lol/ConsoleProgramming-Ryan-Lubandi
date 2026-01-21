// See https://aka.ms/new-console-template for more information
 class Cube: Shape,IShape
{
    //ctor to create a constructor
    public double Width {  get; set; }

    public double getArea()
    {
        return Length * Length;
    }
}