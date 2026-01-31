// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
try
{
    var a =Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(a);
}
catch (Exception)
{
    Console.WriteLine("Invalid input, please enter a number!");
}