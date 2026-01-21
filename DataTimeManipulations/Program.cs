// See https://aka.ms/new-console-template for more information
//Empty DataTime

using System.Globalization;

DateTime date = new DateTime();
// Create a DataTime from date and time
DateTime dateofBirth = new DateTime(2006, 1, 22);
Console.WriteLine(dateofBirth);

//Create a DataTime from current timestamp

DateTime now = DateTime.Now;
Console.WriteLine("The time Now is " + now);
//Create a DataTime from a String
DateTime datefromString = DateTime.Parse("1/22/2006",CultureInfo.InvariantCulture);
Console.WriteLine("The Date from string is : " + datefromString);
//Add Additional TIme

Console.WriteLine("1 hour from now " + now.AddHours(1));

//Ticks from DateTime

Console.WriteLine("Time as an numeral: " + now.Ticks);

//Date only
DateOnly dateonlyofBirth = DateOnly.FromDateTime(date);

// Time Only
TimeOnly timeonlyofBirth =  TimeOnly.FromDateTime(date);