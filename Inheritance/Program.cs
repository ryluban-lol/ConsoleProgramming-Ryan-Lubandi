// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello World");


//Defining every variable in one go or use constructors
Console.WriteLine("Enter Length: ");
int length = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter Width: ");
int width = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter Length: ");
int height = Convert.ToInt32(Console.ReadLine());

var cube = new Cube() { Width = width, Height = height,Length = length };