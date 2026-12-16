class Rectangle : Shape
{
    public double Length;

    public Rectangle(string color, double length) : base(color)
    {
        Length = length;
        Area = length * length;
    }
}
