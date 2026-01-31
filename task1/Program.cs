// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using task1;
Car car= new();
car.Brand="mnw";
car.Model="x";
car.Year=2020;
Console.WriteLine(car.Drive());
Car car1= new("mnw","x",2020);
Console.WriteLine(car.Drive());
