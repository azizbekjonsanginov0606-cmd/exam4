
namespace task1;
public class Car
{
    public string Brand{ get; set; }=string.Empty;
    public string Model{ get; set; }=string.Empty;
    public int Year { get; set; }
    public Car()
    {
        
    }
    public Car(string model, string brand, int year)
    {
        Brand=brand;
        Model=model;
        Year=year;
    }
    public string Drive()
    {
        return $"<{Brand}> <{Model}> is driving.";
    }
}
