// See https://aka.ms/new-console-template for more information
int num1 = 10;
int num2 = 0;
//try, catch, finally, throw
try
{
    int quotient = num1 / num2;
}
catch (DivideByZeroException)
{
    
}
catch (Exception ex) //can store the exception in an variable 
{
  
    throw ex; //ends the program execution
}
finally
{
    Console.WriteLine("This is the end of the program");
}