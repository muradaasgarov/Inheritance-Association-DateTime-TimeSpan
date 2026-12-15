namespace ConsoleApp1
{
   
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product("Laptop", 1500.00m, 10);
            product.MehsulYarat();
        }


        public class Product
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Count { get; set; }

            public Product(string name, decimal price, int count)
            {
                Name = name;
                Price = price;
                Count = count;
            }

            public void MehsulYarat()
            {
                Console.Write($"Product Name: {Name}");
                Name = Console.ReadLine();
                Console.Write($"Product Price: {Price}");
                Price = Convert.ToDecimal(Console.ReadLine());
                Console.Write($"Product Count: {Count}");
                Count = Convert.ToInt32(Console.ReadLine());


            }

            //
            

            
        }

    }
}

    

