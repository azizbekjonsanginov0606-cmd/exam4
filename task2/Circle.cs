namespace task2;

public class Circle : Shape
{
    public double Radius { get; set; }
    public override double Area()
    {
        return (Math.PI * Radius * Radius);
    }
}
