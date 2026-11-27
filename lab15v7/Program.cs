using System.Diagnostics;
using System.Text;

namespace Lab15v7;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Лабораторна робота №9. Система підписок (варіант 7)");
        Console.WriteLine();

        var manager = new SubscriptionManager();

        DemoHashSet(manager);
        DemoQueue(manager);
        DemoStack(manager);
        DemoPerformance();
    }

    // ---------- 1. HashSet: унікальні підписники ----------
    private static void DemoHashSet(SubscriptionManager manager)
    {
        Console.WriteLine("=== 1. HashSet<string>: унікальні підписники (email) ===");

        string[] incoming =
        {
            "olena@mail.com", "andriy@mail.com", "maria@mail.com",
            "Olena@Mail.com", "andriy@mail.com", "ihor@mail.com"
        };

        Console.WriteLine("Додавання (Add повертає false для дубліката):");
        foreach (string email in incoming)
        {
            bool added = manager.Subscribe(email);
            Console.WriteLine($"  {email,-16} -> {(added ? "додано" : "дублікат, ігноровано")}");
        }

        Console.WriteLine($"Унікальних підписників: {manager.Count}");

        Console.WriteLine("Перевірка наявності (Contains, без урахування регістру):");
        Console.WriteLine($"  MARIA@mail.com -> {YesNo(manager.IsSubscribed("MARIA@mail.com"))}");
        Console.WriteLine($"  petro@mail.com -> {YesNo(manager.IsSubscribed("petro@mail.com"))}");

        Console.WriteLine("Видалення (Remove):");
        Console.WriteLine($"  maria@mail.com -> {(manager.Unsubscribe("maria@mail.com") ? "видалено" : "не знайдено")}");
        Console.WriteLine($"  maria@mail.com -> {(manager.Unsubscribe("maria@mail.com") ? "видалено" : "не знайдено")}");

        manager.Subscribe("sofia@mail.com");
        manager.Subscribe("taras@mail.com");
        Console.WriteLine("Додано sofia@mail.com і taras@mail.com.");

        try
        {
            manager.Subscribe("not-an-email");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("  not-an-email -> відхилено: некоректний формат email");
        }

        Console.WriteLine($"Поточні підписники ({manager.Count}): {Format(manager.Subscribers)}");

        // Операції над множинами — на копіях, щоб не змінювати список підписників.
        string[] otherNewsletter = { "ihor@mail.com", "sofia@mail.com", "bohdan@mail.com", "kateryna@mail.com" };
        Console.WriteLine($"Підписники іншої розсилки: {Format(otherNewsletter)}");

        var union = new HashSet<string>(manager.Subscribers, StringComparer.OrdinalIgnoreCase);
        union.UnionWith(otherNewsletter);

        var intersection = new HashSet<string>(manager.Subscribers, StringComparer.OrdinalIgnoreCase);
        intersection.IntersectWith(otherNewsletter);

        var difference = new HashSet<string>(manager.Subscribers, StringComparer.OrdinalIgnoreCase);
        difference.ExceptWith(otherNewsletter);

        Console.WriteLine($"  UnionWith (об’єднання):  {Format(union)}");
        Console.WriteLine($"  IntersectWith (перетин): {Format(intersection)}");
        Console.WriteLine($"  ExceptWith (різниця):    {Format(difference)}");
        Console.WriteLine();
    }

    // ---------- 2. Queue: черга листів на розсилку ----------
    private static void DemoQueue(SubscriptionManager manager)
    {
        Console.WriteLine("=== 2. Queue<EmailMessage>: черга розсилки (FIFO) ===");

        manager.EnqueueMailing("Новини тижня", "Дайджест головних новин.");
        manager.Enqueue(new EmailMessage("taras@mail.com", "Вітаємо у розсилці!", "Дякуємо за підписку."));
        Console.WriteLine($"Листів у черзі: {manager.QueueLength}");

        EmailMessage? next = manager.PeekNext();
        Console.WriteLine($"Peek (не видаляє): наступним піде лист для {next?.Recipient}");
        Console.WriteLine($"Листів у черзі після Peek: {manager.QueueLength}");

        Console.WriteLine("Обробка черги (Dequeue):");
        EmailMessage? sent;
        while ((sent = manager.SendNext()) is not null)
        {
            Console.WriteLine($"  надіслано -> {sent.Recipient,-16} | {sent.Subject}");
        }

        Console.WriteLine($"Листів у черзі після обробки: {manager.QueueLength}");
        Console.WriteLine("Привітальний лист для taras@mail.com потрапив у кінець черги — це FIFO.");
        Console.WriteLine();
    }

    // ---------- 3. Stack: історія розсилок ----------
    private static void DemoStack(SubscriptionManager manager)
    {
        Console.WriteLine("=== 3. Stack<MailingRecord>: історія розсилок (LIFO) ===");
        Console.WriteLine($"Записів в історії: {manager.HistoryLength}");

        MailingRecord? last = manager.PeekLastMailing();
        Console.WriteLine($"Peek (вершина стека): #{last?.Number} -> {last?.Recipient} | {last?.Subject}");

        Console.WriteLine("Вміст історії від вершини до дна (порядок LIFO):");
        foreach (MailingRecord record in manager.History)
        {
            Console.WriteLine($"  #{record.Number} {record.Recipient,-16} | {record.Subject}");
        }

        Console.WriteLine("Скасування двох останніх записів (Pop):");
        for (int i = 0; i < 2; i++)
        {
            MailingRecord? removed = manager.RevokeLastMailing();
            Console.WriteLine($"  видалено #{removed?.Number} ({removed?.Recipient})");
        }

        Console.WriteLine($"Нова вершина: #{manager.PeekLastMailing()?.Number}; записів лишилось: {manager.HistoryLength}");
        Console.WriteLine("Листи надсилали в порядку #1 → #6 (Queue), а історію читаємо у зворотному порядку: #6 → #1 (Stack).");
        Console.WriteLine();
    }

    // ---------- 4. Порівняння продуктивності ----------
    private static void DemoPerformance()
    {
        Console.WriteLine("=== 4. Порівняння продуктивності ===");

        const int Size = 50_000;
        const int Searches = 1_000;

        var list = new List<string>(Size);
        var set = new HashSet<string>();
        for (int i = 0; i < Size; i++)
        {
            string email = $"user{i}@mail.com";
            list.Add(email);
            set.Add(email);
        }

        // Останній елемент — найгірший випадок для пошуку в списку.
        string target = $"user{Size - 1}@mail.com";
        bool found = false;

        Console.WriteLine($"Пошук елемента серед {Size} email, {Searches} разів:");
        Measure("List<string>.Contains (O(n))", () =>
        {
            for (int i = 0; i < Searches; i++)
            {
                found |= list.Contains(target);
            }
        });
        Measure("HashSet<string>.Contains (O(1) в середньому)", () =>
        {
            for (int i = 0; i < Searches; i++)
            {
                found &= set.Contains(target);
            }
        });
        Console.WriteLine($"  (елемент знайдено в обох колекціях: {YesNo(found)})");

        const int QueueSize = 20_000;
        Console.WriteLine($"Вилучення {QueueSize} елементів з початку колекції:");
        Measure("List<int>.RemoveAt(0) (O(n), зсув елементів)", () =>
        {
            List<int> items = Enumerable.Range(0, QueueSize).ToList();
            while (items.Count > 0)
            {
                items.RemoveAt(0);
            }
        });
        Measure("Queue<int>.Dequeue() (O(1))", () =>
        {
            var items = new Queue<int>(Enumerable.Range(0, QueueSize));
            while (items.Count > 0)
            {
                items.Dequeue();
            }
        });

        Console.WriteLine("Абсолютні значення залежать від комп’ютера, але різниця на порядки очевидна.");
    }

    // ---------- Допоміжні методи ----------
    private static void Measure(string label, Action action)
    {
        var stopwatch = Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        Console.WriteLine($"  {label,-48} {stopwatch.Elapsed.TotalMilliseconds,10:F3} мс");
    }

    // HashSet не гарантує порядок, тому для стабільного виводу сортуємо.
    private static string Format(IEnumerable<string> items) =>
        string.Join(", ", items.OrderBy(e => e, StringComparer.OrdinalIgnoreCase));

    private static string YesNo(bool value) => value ? "так" : "ні";
}
