class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the circle color: ");
        string circleColor = Console.ReadLine();

        Console.WriteLine("Enter the circle radius: ");
        double radius = double.Parse(Console.ReadLine());

        Circle circle = new Circle(circleColor, radius);

        Console.WriteLine("Enter the rectangle color: ");
        string rectangleColor = Console.ReadLine();

        Console.WriteLine("Enter the rectangle length: ");
        double length = double.Parse(Console.ReadLine());

        Rectangle rectangle = new Rectangle(rectangleColor, length);

        Console.WriteLine("--- Shapes ---");
        circle.GetInfo();
        rectangle.GetInfo();
    }
}
