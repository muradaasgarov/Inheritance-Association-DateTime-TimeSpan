

class Product
{

    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Count { get; set; }


    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public virtual string Detail()
    {
        return $"Name:{Name} ; Price:{Price} ; Count:{Count}";
    }
    public decimal Discount(int faiz)
    {
        decimal result = Price - (Price * faiz / 100);
        return result;
    }  
}



