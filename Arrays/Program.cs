// See https://aka.ms/new-console-template for more information
//Declaration
int[] grades = new int[5];
string[] names = new string[3];

//Add values 
grades[0] = 56;
grades[1] = 32;
grades[2] = 21;
grades[3] = 98;

grades = new int[] { 1, 2, 38, 45, 54 };
//print values: for loop
for(int i =0; i < grades.Length; i++)
{
    Console.WriteLine("Enter Grade: ");
    grades[i] = Convert.ToInt32(Console.ReadLine());
}

