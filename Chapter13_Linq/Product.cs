namespace Chapter13_Linq;

public class Product
{
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock;
    }
}
