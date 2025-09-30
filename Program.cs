namespace Lab2_ObjectShapes;

class Program
{
    static void Main(string[] args)
    {
        Rectangle r1 = new Rectangle();
        Rectangle r2 = new Rectangle(2, 4, 3.5, 4.5);
        Console.WriteLine(r1);
        Console.WriteLine(r2);
        
        
        //Display the Area of the rectangles
        Console.WriteLine("The Area of rectangle of r2 is " + r2.CalcArea());
        r2.MoveOrigin(4, 5);
        //Move the starting origin of the rectangle
        Console.WriteLine($"The new origin of rectangle r2 is {r2.XPosition}, {r2.YPosition}");
    }
}