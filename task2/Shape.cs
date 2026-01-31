namespace task2;

public class Shape
{
    public double Width{ get; set; }
    public double Height{ get; set; }
   public virtual double Area()
    {
        return Width*Height;
    }
}
