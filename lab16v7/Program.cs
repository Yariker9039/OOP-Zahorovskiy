using System.Diagnostics;
using System.Text;

namespace Lab16v7;

internal static class Program
{
    // Скільки разів повторюємо запит для обчислення середнього часу.
    private const int Iterations = 10_000;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<Manager> managers = SampleData.CreateManagers();
        List<Project> projects = SampleData.CreateProjects();

        Console.WriteLine("Лабораторна робота №10. LINQ: фільтри, join, агрегації (варіант 7)");
        Console.WriteLine($"Менеджерів: {managers.Count}, проєктів: {projects.Count}");
        Console.WriteLine($"Кожен запит додатково повторюється {Iterations} разів для усереднення часу.");
        Console.WriteLine();

        Query1(managers, projects);
        Query2(managers, projects);
        Query3(managers, projects);
        Query4(projects);
        DeferredExecutionDemo(projects);
        PrintConclusions();
    }

    // ---------- Запит 1: фільтрація (Where) + Join ----------
    // Проєкти, що стартували у 2023 році та належать відділу "IT".
    // Відділ зберігається у менеджера, тому для фільтрації потрібен join.
    private static void Query1(List<Manager> managers, List<Project> projects)
    {
        RunQuery(
            "Запит 1: проєкти відділу IT, що стартували у 2023 році",
            // Синтаксис запитів
            () => (from p in projects
                   join m in managers on p.ManagerId equals m.Id
                   where p.StartDate.Year == 2023 && m.Department == "IT"
                   select (Project: p.Name, Start: p.StartDate, Manager: m.Name)).ToList(),
            // Синтаксис методів
            () => projects
                .Join(managers, p => p.ManagerId, m => m.Id, (p, m) => (Project: p, Manager: m))
                .Where(x => x.Project.StartDate.Year == 2023 && x.Manager.Department == "IT")
                .Select(x => (Project: x.Project.Name, Start: x.Project.StartDate, Manager: x.Manager.Name))
                .ToList(),
            result => Lines(result.Select(x => $"{x.Project} | початок {x.Start:dd.MM.yyyy} | менеджер {x.Manager}")));
    }

    // ---------- Запит 2: Join ----------
    // Проєкти разом із менеджерами: назва проєкту та ім’я менеджера.
    private static void Query2(List<Manager> managers, List<Project> projects)
    {
        RunQuery(
            "Запит 2: JOIN — назва проєкту та ім’я менеджера",
            // Синтаксис запитів
            () => (from p in projects
                   join m in managers on p.ManagerId equals m.Id
                   select (Project: p.Name, Manager: m.Name)).ToList(),
            // Синтаксис методів
            () => projects
                .Join(managers, p => p.ManagerId, m => m.Id, (p, m) => (Project: p.Name, Manager: m.Name))
                .ToList(),
            result => Lines(result.Select(x => $"{x.Project} — {x.Manager}")));
    }

    // ---------- Запит 3: GroupJoin + агрегація Count ----------
    // Кількість проєктів для кожного менеджера (GroupJoin залишає й тих, у кого проєктів 0).
    private static void Query3(List<Manager> managers, List<Project> projects)
    {
        RunQuery(
            "Запит 3: кількість проєктів для кожного менеджера (GroupJoin + Count)",
            // Синтаксис запитів
            () => (from m in managers
                   join p in projects on m.Id equals p.ManagerId into managerProjects
                   select (Manager: m.Name, Count: managerProjects.Count())).ToList(),
            // Синтаксис методів
            () => managers
                .GroupJoin(projects, m => m.Id, p => p.ManagerId, (m, ps) => (Manager: m.Name, Count: ps.Count()))
                .ToList(),
            result => Lines(result.Select(x => $"{x.Manager}: {x.Count}")));
    }

    // ---------- Запит 4: агрегація (максимум) ----------
    // Проєкт із найдовшою тривалістю.
    private static void Query4(List<Project> projects)
    {
        RunQuery(
            "Запит 4: проєкт із найдовшою тривалістю",
            // Синтаксис запитів: сортуємо за спаданням тривалості й беремо перший (O(n log n))
            () => (from p in projects
                   orderby p.Duration descending
                   select p).First(),
            // Синтаксис методів: MaxBy проходить колекцію один раз (O(n))
            () => projects.MaxBy(p => p.Duration)!,
            p => $"  {p.Name}: {p.StartDate:dd.MM.yyyy} – {p.EndDate:dd.MM.yyyy}, тривалість {p.Duration.Days} дн.");
    }

    // ---------- Відкладене та негайне виконання ----------
    private static void DeferredExecutionDemo(List<Project> projects)
    {
        Console.WriteLine("=== Відкладене та негайне виконання ===");

        var copy = new List<Project>(projects);

        var stopwatch = Stopwatch.StartNew();
        IEnumerable<Project> deferred = copy.Where(p => p.StartDate.Year == 2024); // запит лише описано
        stopwatch.Stop();
        Console.WriteLine($"Створення запиту Where (без ітерації): {ToMicroseconds(stopwatch.ElapsedTicks):F2} мкс — нічого не виконано");

        Console.WriteLine($"Проєктів 2024 року (запит виконується під час Count): {deferred.Count()}");

        copy.Add(new Project(21, "Новий проєкт", new DateTime(2024, 9, 1), new DateTime(2024, 12, 1), 1));
        Console.WriteLine($"Той самий запит після додавання проєкту до списку: {deferred.Count()}");

        // ToList() виконує запит негайно й фіксує результат.
        List<Project> immediate = copy.Where(p => p.StartDate.Year == 2024).ToList();
        copy.Add(new Project(22, "Ще один проєкт", new DateTime(2024, 10, 1), new DateTime(2024, 12, 15), 2));
        Console.WriteLine($"Після ще одного додавання: ToList() = {immediate.Count} (знімок), відкладений запит = {deferred.Count()}");
        Console.WriteLine();
    }

    private static void PrintConclusions()
    {
        Console.WriteLine("=== Висновки ===");
        Console.WriteLine("1. Синтаксис запитів і синтаксис методів компілюються в однакові виклики, тому час практично однаковий.");
        Console.WriteLine("2. Перший запуск повільніший через JIT-компіляцію; для порівняння дивіться на середній час.");
        Console.WriteLine("3. Join/GroupJoin будують хеш-таблицю за ключем і коштують O(n + m), тому зазвичай саме вони найдорожчі.");
        Console.WriteLine("4. Where — O(n); MaxBy — O(n), а orderby + First — O(n log n) і створює зайву копію для сортування.");
        Console.WriteLine("5. Запит виконується лише під час ітерації або ToList()/First()/Count() (відкладене виконання).");
    }

    // ---------- Інфраструктура вимірювання ----------

    /// <summary>
    /// Виконує обидва варіанти запиту, перевіряє, що результати збігаються,
    /// і виводить час виконання кожного (Stopwatch).
    /// </summary>
    private static void RunQuery<TResult>(
        string title,
        Func<TResult> querySyntax,
        Func<TResult> methodSyntax,
        Func<TResult, string> format)
    {
        Console.WriteLine($"=== {title} ===");

        (TResult queryResult, double queryFirst, double queryAverage) = Measure(querySyntax);
        (TResult methodResult, double methodFirst, double methodAverage) = Measure(methodSyntax);

        string queryText = format(queryResult);
        string methodText = format(methodResult);

        Console.WriteLine("Результат:");
        Console.WriteLine(queryText);
        Console.WriteLine($"Обидва синтаксиси дали однаковий результат: {(queryText == methodText ? "так" : "НІ")}");
        Console.WriteLine($"  Синтаксис запитів: перший запуск {queryFirst,9:F2} мкс | середнє {queryAverage,8:F3} мкс");
        Console.WriteLine($"  Синтаксис методів: перший запуск {methodFirst,9:F2} мкс | середнє {methodAverage,8:F3} мкс");
        Console.WriteLine();
    }

    /// <summary>
    /// Вимірює запит Stopwatch-ем: перший запуск (з JIT) та середнє за Iterations повторів.
    /// Запит має повертати вже матеріалізований результат (ToList, First, MaxBy...).
    /// </summary>
    private static (TResult Result, double FirstRunMicroseconds, double AverageMicroseconds) Measure<TResult>(
        Func<TResult> query)
    {
        var stopwatch = Stopwatch.StartNew();
        TResult result = query();
        stopwatch.Stop();
        double first = ToMicroseconds(stopwatch.ElapsedTicks);

        stopwatch.Restart();
        for (int i = 0; i < Iterations; i++)
        {
            query();
        }

        stopwatch.Stop();
        double average = ToMicroseconds(stopwatch.ElapsedTicks) / Iterations;

        return (result, first, average);
    }

    private static double ToMicroseconds(long ticks) => ticks * 1_000_000.0 / Stopwatch.Frequency;

    private static string Lines(IEnumerable<string> lines) =>
        string.Join(Environment.NewLine, lines.Select(line => "  - " + line));
}
