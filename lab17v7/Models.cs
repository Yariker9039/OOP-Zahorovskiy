namespace Lab17v7;

/// <summary>Кафедра (найглибший рівень вкладеності).</summary>
public class Department
{
    public Department(int id, string name, int numStudents)
    {
        Id = id;
        Name = name;
        NumStudents = numStudents;
    }

    public int Id { get; }
    public string Name { get; }
    public int NumStudents { get; }
}

/// <summary>Факультет зі списком кафедр.</summary>
public class Faculty
{
    public Faculty(int id, string name, List<Department> departments)
    {
        Id = id;
        Name = name;
        Departments = departments;
    }

    public int Id { get; }
    public string Name { get; }
    public List<Department> Departments { get; }
}

/// <summary>Університет зі списком факультетів.</summary>
public class University
{
    public University(int id, string name, List<Faculty> faculties)
    {
        Id = id;
        Name = name;
        Faculties = faculties;
    }

    public int Id { get; }
    public string Name { get; }
    public List<Faculty> Faculties { get; }
}
