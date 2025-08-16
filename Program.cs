// See https://aka.ms/new-console-template for more information
Console.WriteLine("Welcome to Cube APP");
System.Console.WriteLine("Enter A number");
if (int.TryParse(Console.ReadLine(), out int ourNum))
{
    System.Console.WriteLine($"The cube of {ourNum} is = \t " + Calc.Cube(ourNum));
}
else
{
    System.Console.WriteLine("Invalid Input!!!");
}