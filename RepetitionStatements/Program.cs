// See https://aka.ms/new-console-template for more information
//For Loop(Counter Controlled
/*for(int i = 0; i < 5; i++)
{
    Console.WriteLine("I am in a loop");
    Console.WriteLine($"Counter value: {i}");
}
*/
//While Loop(Condition Controlled- PRe Check)
/*int num = 0;
    while(num < 5){
    Console.WriteLine("Input a number: ");
     num = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Your entered {num}: ");
    }
*/

// Do.. While Loop (Condition Controlled - Post Check)
using System;

int num = 0;
do
{
    Console.WriteLine("Input a number: ");
    num = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"Your entered {num}: ");
} while (num < 5);
// Foreach 
//foreach(var item in collection){