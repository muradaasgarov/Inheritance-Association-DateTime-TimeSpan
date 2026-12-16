
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("How many books?: ");
        int bookCount = int.Parse(Console.ReadLine());

        Book[] books = new Book[bookCount];

        for (int i = 0; i < bookCount; i++)
        {
            Console.WriteLine("Enter the book name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter the book price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter the book count: ");
            int Count = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the book genre: ");
            string genre = Console.ReadLine();

            Book b = new Book(name, price, genre);
            b.Count = Count;

            books[i] = b;


        }
        string choice = "";

        while (choice != "0")
        {
            Console.WriteLine("1.Kitablari qiymete gore filterle");
            Console.WriteLine("2.Butun kitablari goster");
            Console.WriteLine("0.Proqrami bagla");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Enter the min price: ");
                decimal min = decimal.Parse(Console.ReadLine());

                Console.WriteLine("Enter the max price: ");
                decimal max = decimal.Parse(Console.ReadLine());

                for (int i = 0; i < books.Length; i++)
                {
                    if (books[i].Price >= min && books[i].Price <= max)
                    {
                        Console.WriteLine(books[i].Detail());
                    }
                }
            }
            else if (choice == "2")
            {

                Console.WriteLine("--- All books ---");

                for (int i = 0; i < books.Length; i++)
                {
                    Console.WriteLine(books[i].Detail());
                }

            }
            else if (choice == "0")
            {
                Console.WriteLine("Proqram baglandi");
            }
            else
            {
                Console.WriteLine("Yanlis secim");
            }
        }

    }

}
