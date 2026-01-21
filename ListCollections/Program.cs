// See https://aka.ms/new-console-template for more information
//Lists undefined size main benefit
//Declaration
List<string>names = new List<string>();
string name = string.Empty;
//Add values to list
names.Add("Ryan");
//names.Remove("Ryan"); 

while(name != "-1")
{
    Console.WriteLine("Enter Name: ");
    name = Console.ReadLine();
    if(!string.IsNullOrEmpty(name) && !name.Equals("-1"))
    {
        names.Add(name);
    }
}

//print values in list for or for each loops work. Arrays is .length List is .Count
foreach(string item in names)
{
    Console.WriteLine(item);
}
