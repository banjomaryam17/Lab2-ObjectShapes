namespace Lab2_ObjectShapes;

public class Rectangle
{
    private int xPosition;
    private int yPosition;
    private double length;
    private double width;
    
    public int XPosition
    {
        get { return xPosition; }
        set { xPosition = value; }
    }

    public int YPosition
    {
        get { return yPosition; }
        set { yPosition = value; }
    }

    public double Length
    {
        get { return length; }
        set { length = value; }
    }

    public double Width
    {
        get { return width; }
        set { width = value; }
    }

    public Rectangle()
    {
        xPosition = 0;
        yPosition = 0;
        length = 1;
        width = 1;
    }

    public Rectangle(int xPosition, int yPosition, double length, double width)
    {
        this.xPosition = xPosition;
        this.yPosition = yPosition;
        this.length = length;
        this.width = width;
    }
        //Calculate Area
        public double CalcArea()
    {
        double area = length * width;
        return area;
    }

    public void MoveOrigin(int newXPosition, int newYPosition)
    {
        this.xPosition = newXPosition;
        this.yPosition = newYPosition;
    }

    public void Grow()
    {
        width += 1;
        length += 1;
    }

    public void Shrink()
    {
        if (width > 0)
        {
            width -= 1;
        }

        if (length > 0)
        {
            length -= 1;
        }
    }

    public override string ToString()
    {
        return $"Rectangle's dimension - x: {xPosition}, y: {yPosition}, length: {length}, width: {width}";
    }
}