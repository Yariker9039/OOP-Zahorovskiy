namespace Lab16v7;

/// <summary>Менеджер проєктів.</summary>
public class Manager
{
    public Manager(int id, string name, string department)
    {
        Id = id;
        Name = name;
        Department = department;
    }

    public int Id { get; }
    public string Name { get; }
    public string Department { get; }
}

/// <summary>Проєкт, яким керує менеджер (зв’язок за ManagerId).</summary>
public class Project
{
    public Project(int id, string name, DateTime startDate, DateTime endDate, int managerId)
    {
        Id = id;
        Name = name;
        StartDate = startDate;
        EndDate = endDate;
        ManagerId = managerId;
    }

    public int Id { get; }
    public string Name { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public int ManagerId { get; }

    /// <summary>Тривалість проєкту.</summary>
    public TimeSpan Duration => EndDate - StartDate;
}
