namespace Lab14v7;

/// <summary>
/// Статичний узагальнений клас-утиліта для роботи з колекціями.
/// Варіант 7: метод <see cref="All"/>.
/// </summary>
/// <typeparam name="T">Тип елементів колекції.</typeparam>
public static class CollectionHelper<T>
{
    /// <summary>
    /// Перевіряє, чи всі елементи колекції задовольняють умову <paramref name="predicate"/>.
    /// Реалізовано власним кодом, без виклику Enumerable.All.
    /// </summary>
    /// <param name="collection">Колекція, що перевіряється.</param>
    /// <param name="predicate">Умова, яку має задовольняти кожен елемент.</param>
    /// <returns>
    /// <c>true</c> — якщо кожен елемент задовольняє умову (а також якщо колекція порожня);
    /// <c>false</c> — щойно знайдено перший елемент, що умову не задовольняє.
    /// </returns>
    /// <exception cref="ArgumentNullException">Якщо collection або predicate дорівнює null.</exception>
    public static bool All(IEnumerable<T> collection, Predicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(predicate);

        foreach (T item in collection)
        {
            if (!predicate(item))
            {
                // Ранній вихід: знайшли порушника, далі перевіряти немає сенсу.
                return false;
            }
        }

        // Сюди потрапляємо, якщо порушників немає. Порожня колекція теж дає true.
        return true;
    }
}
