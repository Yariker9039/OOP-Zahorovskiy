namespace Lab16v7;

/// <summary>Тестові дані: 10 менеджерів і 20 проєктів.</summary>
public static class SampleData
{
    public static List<Manager> CreateManagers() => new()
    {
        new Manager(1, "Олена Коваленко", "IT"),
        new Manager(2, "Андрій Шевченко", "IT"),
        new Manager(3, "Марія Бондаренко", "HR"),
        new Manager(4, "Ігор Мельник", "Finance"),
        new Manager(5, "Софія Ткаченко", "IT"),
        new Manager(6, "Дмитро Кравчук", "Marketing"),
        new Manager(7, "Наталія Олійник", "Sales"),
        new Manager(8, "Віктор Петренко", "Finance"),
        new Manager(9, "Юлія Лисенко", "HR"),
        new Manager(10, "Роман Гончар", "Marketing") // навмисно без жодного проєкту
    };

    public static List<Project> CreateProjects() => new()
    {
        new Project(1, "Корпоративний портал", new DateTime(2023, 1, 15), new DateTime(2023, 9, 30), 1),
        new Project(2, "Мобільний застосунок", new DateTime(2023, 3, 1), new DateTime(2024, 2, 28), 2),
        new Project(3, "Міграція в хмару", new DateTime(2022, 11, 10), new DateTime(2023, 6, 30), 1),
        new Project(4, "Система аналітики", new DateTime(2023, 5, 20), new DateTime(2023, 12, 20), 5),
        new Project(5, "Рекрутинг 2023", new DateTime(2023, 2, 1), new DateTime(2023, 5, 31), 3),
        new Project(6, "Бюджет 2024", new DateTime(2023, 9, 1), new DateTime(2024, 1, 31), 4),
        new Project(7, "Рекламна кампанія", new DateTime(2023, 4, 1), new DateTime(2023, 8, 31), 6),
        new Project(8, "CRM-система", new DateTime(2023, 7, 10), new DateTime(2024, 4, 15), 7),
        new Project(9, "Кібербезпека", new DateTime(2024, 1, 10), new DateTime(2024, 11, 30), 5),
        new Project(10, "Аудит витрат", new DateTime(2022, 6, 1), new DateTime(2022, 12, 31), 8),
        new Project(11, "Навчання персоналу", new DateTime(2024, 2, 15), new DateTime(2024, 6, 15), 9),
        new Project(12, "Ребрендинг", new DateTime(2024, 3, 1), new DateTime(2024, 10, 31), 6),
        new Project(13, "Автоматизація тестування", new DateTime(2023, 10, 5), new DateTime(2024, 3, 20), 2),
        new Project(14, "Сховище даних", new DateTime(2021, 9, 1), new DateTime(2023, 12, 31), 1),
        new Project(15, "Звітність МСФЗ", new DateTime(2023, 1, 9), new DateTime(2023, 4, 28), 4),
        new Project(16, "Промо-сайт", new DateTime(2024, 5, 6), new DateTime(2024, 7, 26), 6),
        new Project(17, "Оптимізація продажів", new DateTime(2022, 3, 1), new DateTime(2022, 9, 15), 7),
        new Project(18, "Система тікетів", new DateTime(2023, 11, 1), new DateTime(2024, 5, 31), 5),
        new Project(19, "Онбординг", new DateTime(2023, 6, 1), new DateTime(2023, 9, 15), 9),
        new Project(20, "Внутрішній чат", new DateTime(2023, 8, 14), new DateTime(2024, 1, 12), 2)
    };
}
