namespace Lab14v7;

/// <summary>Власний клас для демонстрації роботи CollectionHelper&lt;T&gt;.</summary>
public class Product
{
    public Product(string name, decimal price, string category, bool inStock)
    {
        Name = name;
        Price = price;
        Category = category;
        InStock = inStock;
    }

    public string Name { get; }
    public decimal Price { get; }
    public string Category { get; }
    public bool InStock { get; }

    public override string ToString() =>
        $"{Name} ({Category}, {Price} грн, {(InStock ? "в наявності" : "немає в наявності")})";
}
