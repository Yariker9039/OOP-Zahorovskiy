using System.Text;

namespace Lab17v7;

internal static class Program
{
    // За умовою варіанту 7: факультети виводимо по 3 на сторінку.
    private const int FacultyPageSize = 3;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Лабораторна робота №11. LINQ: SelectMany, пагінація, методи розширення (варіант 7)");
        Console.WriteLine();

        List<University> universities = SampleData.CreateUniversities();

        PrintDataSummary(universities);
        DemoSelectMany(universities);
        DemoPagination(universities);
        DemoExtensionMethod(universities);
    }

    // ---------- Опис тестових даних ----------
    private static void PrintDataSummary(List<University> universities)
    {
        int facultyCount = universities.Sum(u => u.Faculties.Count);
        int departmentCount = universities.Sum(u => u.Faculties.Sum(f => f.Departments.Count));

        Console.WriteLine("=== Тестові дані ===");
        Console.WriteLine($"Університетів: {universities.Count}, факультетів: {facultyCount}, кафедр: {departmentCount}");

        foreach (University university in universities)
        {
            Console.WriteLine($"  {university.Name}");
            foreach (Faculty faculty in university.Faculties)
            {
                Console.WriteLine($"    - {faculty.Name} (кафедр: {faculty.Departments.Count})");
            }
        }

        Console.WriteLine();
    }

    // ---------- 1. SelectMany ----------
    private static void DemoSelectMany(List<University> universities)
    {
        Console.WriteLine("=== 1. SelectMany: усі кафедри всіх факультетів усіх університетів ===");

        // Синтаксис методів: два рівні вкладеності — два SelectMany.
        List<Department> allDepartments = universities
            .SelectMany(u => u.Faculties)
            .SelectMany(f => f.Departments)
            .ToList();

        // Синтаксис запитів: кілька from підряд — теж SelectMany.
        List<Department> allDepartmentsQuery = (
            from u in universities
            from f in u.Faculties
            from d in f.Departments
            select d).ToList();

        Console.WriteLine($"Кафедр (синтаксис методів): {allDepartments.Count}; (синтаксис запитів): {allDepartmentsQuery.Count}");
        foreach (Department department in allDepartments)
        {
            Console.WriteLine($"  {department.Id}: {department.Name} ({department.NumStudents} студ.)");
        }

        // Відмінність від Select: Select залишає вкладеність, SelectMany її "розгортає".
        List<List<Faculty>> nested = universities.Select(u => u.Faculties).ToList();
        List<Faculty> flat = universities.SelectMany(u => u.Faculties).ToList();
        Console.WriteLine($"Select: {nested.Count} вкладених списків (по одному на університет);");
        Console.WriteLine($"SelectMany: один плаский список із {flat.Count} факультетів.");

        // SelectMany із селектором результату: зберігаємо шлях до кафедри.
        Console.WriteLine("Перші три кафедри з повним шляхом (SelectMany із селектором результату):");
        IEnumerable<string> paths = universities
            .SelectMany(u => u.Faculties, (u, f) => new { University = u, Faculty = f })
            .SelectMany(x => x.Faculty.Departments, (x, d) => $"{x.University.Name} / {x.Faculty.Name} / {d.Name}")
            .Take(3);
        foreach (string path in paths)
        {
            Console.WriteLine($"  {path}");
        }

        Console.WriteLine();
    }

    // ---------- 2. Пагінація (Skip / Take) ----------
    private static void DemoPagination(List<University> universities)
    {
        Console.WriteLine($"=== 2. Пагінація: факультети по {FacultyPageSize} на сторінку ===");

        List<Faculty> faculties = universities.SelectMany(u => u.Faculties).ToList();
        int totalPages = (faculties.Count + FacultyPageSize - 1) / FacultyPageSize;

        for (int page = 1; page <= totalPages; page++)
        {
            Console.WriteLine($"--- Сторінка {page} з {totalPages} ---");

            foreach (Faculty faculty in GetPage(faculties, page, FacultyPageSize))
            {
                Console.WriteLine($"  {faculty.Id,2}. {faculty.Name} (кафедр: {faculty.Departments.Count})");
            }
        }

        // Сторінка за межами даних просто порожня.
        int beyond = GetPage(faculties, totalPages + 1, FacultyPageSize).Count();
        Console.WriteLine($"Сторінка {totalPages + 1} (за межами даних): елементів {beyond}");
        Console.WriteLine();
    }

    /// <summary>Повертає сторінку з pageSize елементів (нумерація сторінок з 1).</summary>
    private static IEnumerable<T> GetPage<T>(IEnumerable<T> source, int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Номер сторінки починається з 1.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Розмір сторінки має бути додатним.");
        }

        return source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
    }

    // ---------- 3. Власний метод розширення TotalStudents() ----------
    private static void DemoExtensionMethod(List<University> universities)
    {
        Console.WriteLine("=== 3. Метод розширення TotalStudents() для IEnumerable<Department> ===");

        List<Department> allDepartments = universities
            .SelectMany(u => u.Faculties)
            .SelectMany(f => f.Departments)
            .ToList();

        Console.WriteLine($"Усього студентів у всіх кафедрах: {allDepartments.TotalStudents()}");

        Console.WriteLine("За університетами:");
        foreach (University university in universities)
        {
            int total = university.Faculties
                .SelectMany(f => f.Departments)
                .TotalStudents();
            Console.WriteLine($"  {university.Name}: {total}");
        }

        Console.WriteLine($"За факультетами першого університету ({universities[0].Name}):");
        foreach (Faculty faculty in universities[0].Faculties)
        {
            Console.WriteLine($"  {faculty.Name}: {faculty.Departments.TotalStudents()}");
        }

        // Метод розширення вбудовується в ланцюжок LINQ, як і стандартні оператори.
        int bigDepartments = allDepartments
            .Where(d => d.NumStudents > 150)
            .TotalStudents();
        Console.WriteLine($"Студентів на кафедрах, де їх більше 150: {bigDepartments}");
    }
}
