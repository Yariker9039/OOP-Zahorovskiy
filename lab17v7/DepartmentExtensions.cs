namespace Lab17v7;

/// <summary>
/// Методи розширення для кафедр. Варіант 7: TotalStudents().
/// </summary>
public static class DepartmentExtensions
{
    /// <summary>
    /// Обчислює загальну кількість студентів у послідовності кафедр.
    /// Викликається як звичайний метод колекції: departments.TotalStudents().
    /// </summary>
    public static int TotalStudents(this IEnumerable<Department> departments)
    {
        ArgumentNullException.ThrowIfNull(departments);

        return departments.Sum(d => d.NumStudents);
    }
}
