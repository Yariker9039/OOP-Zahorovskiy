namespace Lab17v7;

/// <summary>Тестові дані: 4 університети, 12 факультетів, 26 кафедр.</summary>
public static class SampleData
{
    public static List<University> CreateUniversities() => new()
    {
        new University(1, "Київський національний університет", new List<Faculty>
        {
            new Faculty(1, "Факультет інформаційних технологій", new List<Department>
            {
                new Department(101, "Кафедра програмної інженерії", 240),
                new Department(102, "Кафедра штучного інтелекту", 180),
                new Department(103, "Кафедра кібербезпеки", 150)
            }),
            new Faculty(2, "Механіко-математичний факультет", new List<Department>
            {
                new Department(104, "Кафедра алгебри", 90),
                new Department(105, "Кафедра математичного аналізу", 110)
            }),
            new Faculty(3, "Економічний факультет", new List<Department>
            {
                new Department(106, "Кафедра фінансів", 200),
                new Department(107, "Кафедра менеджменту", 170)
            })
        }),

        new University(2, "Львівська політехніка", new List<Faculty>
        {
            new Faculty(4, "Інститут комп’ютерних наук", new List<Department>
            {
                new Department(201, "Кафедра інформаційних систем", 260),
                new Department(202, "Кафедра електронних обчислювальних машин", 190)
            }),
            new Faculty(5, "Інститут архітектури", new List<Department>
            {
                new Department(203, "Кафедра дизайну", 120),
                new Department(204, "Кафедра архітектурного проєктування", 140)
            }),
            new Faculty(6, "Інститут будівництва", new List<Department>
            {
                new Department(205, "Кафедра будівельних конструкцій", 130),
                new Department(206, "Кафедра геодезії", 80)
            })
        }),

        new University(3, "Національний університет водного господарства та природокористування", new List<Faculty>
        {
            new Faculty(7, "Гідротехнічний факультет", new List<Department>
            {
                new Department(301, "Кафедра гідротехнічного будівництва", 100),
                new Department(302, "Кафедра гідравліки", 70)
            }),
            new Faculty(8, "Факультет автоматики та комп’ютерних технологій", new List<Department>
            {
                new Department(303, "Кафедра комп’ютерних наук", 210),
                new Department(304, "Кафедра автоматизації", 95)
            }),
            new Faculty(9, "Юридичний факультет", new List<Department>
            {
                new Department(305, "Кафедра цивільного права", 160),
                new Department(306, "Кафедра кримінального права", 140)
            })
        }),

        new University(4, "Харківський університет радіоелектроніки", new List<Faculty>
        {
            new Faculty(10, "Факультет комп’ютерної інженерії", new List<Department>
            {
                new Department(401, "Кафедра системної інженерії", 175),
                new Department(402, "Кафедра обчислювальної техніки", 165)
            }),
            new Faculty(11, "Факультет радіоелектроніки", new List<Department>
            {
                new Department(403, "Кафедра радіотехніки", 85),
                new Department(404, "Кафедра мікроелектроніки", 60)
            }),
            new Faculty(12, "Факультет прикладної математики", new List<Department>
            {
                new Department(405, "Кафедра прикладної математики", 125),
                new Department(406, "Кафедра статистики", 105),
                new Department(407, "Кафедра дискретної математики", 75)
            })
        })
    };
}
