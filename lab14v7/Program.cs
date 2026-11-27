using System.Text;

namespace Lab14v7;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Лабораторна робота №8. CollectionHelper<T>.All (варіант 7)");
        Console.WriteLine();

        DemoInts();
        DemoStrings();
        DemoProducts();
        DemoOtherCollections();
        DemoEdgeCases();
        DemoShortCircuit();
    }

    // ---------- List<int> ----------
    private static void DemoInts()
    {
        Console.WriteLine("--- List<int> ---");

        var positive = new List<int> { 3, 7, 12, 5, 20 };
        var mixed = new List<int> { 4, 9, -2, 15, 8 };

        Console.WriteLine($"Колекція A: [{string.Join(", ", positive)}]");
        Check("Усі числа додатні?", positive, n => n > 0);
        Check("Усі числа парні?", positive, n => n % 2 == 0);

        Console.WriteLine($"Колекція B: [{string.Join(", ", mixed)}]");
        Check("Усі числа додатні?", mixed, n => n > 0);
        Check("Усі числа менші за 100?", mixed, n => n < 100);
        Console.WriteLine();
    }

    // ---------- List<string> ----------
    private static void DemoStrings()
    {
        Console.WriteLine("--- List<string> ---");

        var names = new List<string> { "Анна", "Богдан", "Віка", "Георгій" };
        var words = new List<string> { "apple", "Banana", "cherry" };

        Console.WriteLine($"Колекція A: [{string.Join(", ", names)}]");
        Check("Усі рядки непорожні?", names, s => !string.IsNullOrWhiteSpace(s));
        Check("Усі рядки починаються з великої літери?", names, s => s.Length > 0 && char.IsUpper(s[0]));
        Check("Усі рядки довші за 4 символи?", names, s => s.Length > 4);

        Console.WriteLine($"Колекція B: [{string.Join(", ", words)}]");
        Check("Усі рядки починаються з великої літери?", words, s => s.Length > 0 && char.IsUpper(s[0]));
        Console.WriteLine();
    }

    // ---------- List<Product> (власний клас) ----------
    private static void DemoProducts()
    {
        Console.WriteLine("--- List<Product> ---");

        var warehouseA = new List<Product>
        {
            new("Ноутбук", 32000m, "Електроніка", true),
            new("Смартфон", 18500m, "Електроніка", true),
            new("Навушники", 2500m, "Аксесуари", true),
            new("Клавіатура", 1800m, "Аксесуари", true)
        };

        Console.WriteLine("Склад A:");
        foreach (Product product in warehouseA)
        {
            Console.WriteLine($"    {product}");
        }

        Check("Усі товари в наявності?", warehouseA, p => p.InStock);
        Check("Усі товари дорожчі за 1000 грн?", warehouseA, p => p.Price > 1000m);
        Check("Усі товари з категорії «Електроніка»?", warehouseA, p => p.Category == "Електроніка");

        var warehouseB = new List<Product>(warehouseA)
        {
            new("Монітор", 9700m, "Електроніка", false)
        };

        Console.WriteLine("Склад B (додано монітор, якого немає в наявності):");
        Check("Усі товари в наявності?", warehouseB, p => p.InStock);
        Console.WriteLine();
    }

    // ---------- Інші реалізації IEnumerable<T> ----------
    private static void DemoOtherCollections()
    {
        Console.WriteLine("--- Інші типи колекцій (All працює з будь-яким IEnumerable<T>) ---");

        int[] array = { 2, 4, 6, 8 };
        var set = new HashSet<int> { 1, 3, 5 };
        IEnumerable<int> range = Enumerable.Range(1, 5);

        Check("Масив [2, 4, 6, 8]: усі парні?", array, n => n % 2 == 0);
        Check("HashSet {1, 3, 5}: усі непарні?", set, n => n % 2 != 0);
        Check("Enumerable.Range(1, 5): усі менші за 5?", range, n => n < 5);
        Console.WriteLine();
    }

    // ---------- Граничні випадки ----------
    private static void DemoEdgeCases()
    {
        Console.WriteLine("--- Граничні випадки ---");

        var empty = new List<int>();
        Check("Порожній список: усі додатні?", empty, n => n > 0);
        Check("Порожній список: усі від’ємні?", empty, n => n < 0);
        Console.WriteLine("  (для порожньої колекції All повертає true: жоден елемент не порушує умову)");

        try
        {
            CollectionHelper<int>.All(null!, n => n > 0);
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"  collection = null -> ArgumentNullException (параметр: {ex.ParamName})");
        }

        try
        {
            CollectionHelper<int>.All(new List<int> { 1 }, null!);
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"  predicate = null -> ArgumentNullException (параметр: {ex.ParamName})");
        }

        Console.WriteLine();
    }

    // ---------- Ранній вихід ----------
    private static void DemoShortCircuit()
    {
        Console.WriteLine("--- Ранній вихід (short-circuit) ---");

        var numbers = new List<int> { 5, 8, -1, 4, 7, 9 };
        int calls = 0;

        // Лямбда-вираз із тілом-блоком: рахує, скільки разів було викликано предикат.
        bool result = CollectionHelper<int>.All(numbers, n =>
        {
            calls++;
            return n > 0;
        });

        Console.WriteLine($"Колекція: [{string.Join(", ", numbers)}]");
        Console.WriteLine($"  Результат: {YesNo(result)}; предикат викликано {calls} раз(и) із {numbers.Count} елементів");
    }

    // ---------- Допоміжні методи ----------
    private static void Check<T>(string question, IEnumerable<T> collection, Predicate<T> predicate)
    {
        bool result = CollectionHelper<T>.All(collection, predicate);
        Console.WriteLine($"  {question} -> {YesNo(result)}");
    }

    private static string YesNo(bool value) => value ? "так" : "ні";
}
