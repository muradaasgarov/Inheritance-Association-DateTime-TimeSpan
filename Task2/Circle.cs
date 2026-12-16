class Circle : Shape
{
    public double Radius;

    public Circle(string color, double radius) : base(color)
    {
        Radius = radius;
        Area = Math.PI * radius * radius;
    }
}
