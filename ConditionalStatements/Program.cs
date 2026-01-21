// See https://aka.ms/new-console-template for more information
Console.WriteLine("Enter First Number: ");
int num = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter Second Number: ");
int num2 = Convert.ToInt32(Console.ReadLine());

if(num > num2)
{
    Console.WriteLine("Your First Number is bigger than your second number");
} else if(num < num2)
{
    Console.WriteLine("Second Number is bigger");
}
else
{
    Console.WriteLine("Both numbers are equal");
    
}

Console.WriteLine("Enter final grade: ");
int grade = Convert.ToInt32(Console.ReadLine());
//Switch Statements
switch (grade)
{
    case int n when n <= 59:
        Console.WriteLine("You Failed");
        break;
    case int n when n >= 60 && n < 100:
        Console.WriteLine("You Passed");
        break;
    default:
        Console.WriteLine("Invalid Grade");
        break;
}

//Ternary Operator: designed to have one condition 
var message = num > num2 ? "You have more Apples" : "You have more Oranges";
Console.WriteLine(message);