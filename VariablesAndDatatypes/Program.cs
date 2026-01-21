// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
string fullName = string.Empty; //default value for a string
int age = 0;
double salary = 0;
char gender = char.MinValue;
bool working = false;

Console.Write("Please Enter Your Name: ");
fullName = Console.ReadLine();

Console.Write("Please Enter Your Age: ");
age =  Convert.ToInt32(Console.ReadLine());

Console.Write("Please Enter Your Salary: ");
salary = Convert.ToDouble(Console.ReadLine());

Console.Write("Please Enter Your Gender: ");
gender= Convert.ToChar(Console.ReadLine());

Console.Write("Are You Working:  ");
working = Convert.ToBoolean(Console.ReadLine());

Console.WriteLine("Your Name is: " + fullName); //concatenation
Console.WriteLine("Your Age is: {0}", age);
Console.WriteLine($"Your Salary is: {salary}"); //interpolation
