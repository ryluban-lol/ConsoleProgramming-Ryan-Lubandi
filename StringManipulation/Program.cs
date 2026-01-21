// See https://aka.ms/new-console-template for more information
string firstName = "Ryan";
string lastName = "Lubandi";

//Print to screen + concatenation
Console.WriteLine(firstName + " " + lastName);
Console.WriteLine($"My full name is {lastName} , {firstName}");

//String length
int length = firstName.Length;
Console.WriteLine($"Your name is {length} letters long");

//Replace string parts
string newName = firstName.Replace('R', 'L');
Console.WriteLine($"Your new name is {newName}");

string newName2 = firstName.Replace('R', ' ');
Console.WriteLine($"Your new name is {newName2}");

//Append to other string variable 
String fullName = firstName + " " + lastName;

//Split String
string[] splitName = fullName.Split('y');
for(int i = 0; i < splitName.Length; i++)
{
    Console.WriteLine(splitName[i]);
}

//Compare Strings
string nullString = null;
string emptyString = ""; //string.Empty
string whitespaceString = " ";
if (string.IsNullOrEmpty(nullString))
{
    Console.WriteLine("String is null");

}
int comparisonResult = string.Compare(firstName, lastName);

if(comparisonResult == 0)
{
    Console.WriteLine("Names are equal");
}
else
{
    Console.WriteLine("names are not equal");
}

//Convert to String
string convertedString = string.Empty;
int number = 43020201;

convertedString = number.ToString();

Console.WriteLine(convertedString);