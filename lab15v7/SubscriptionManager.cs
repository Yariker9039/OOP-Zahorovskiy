namespace Lab15v7;

/// <summary>
/// Система підписок (варіант 7). Кожна колекція відповідає за свою підзадачу:
/// HashSet — унікальні підписники (email), Queue — черга листів на розсилку,
/// Stack — історія розсилок.
/// </summary>
public class SubscriptionManager
{
    // HashSet: унікальні email. Порівняння без урахування регістру,
    // тому "Olena@Mail.com" і "olena@mail.com" — це той самий підписник.
    private readonly HashSet<string> _subscribers = new(StringComparer.OrdinalIgnoreCase);

    // Queue: черга листів на розсилку (FIFO: що першим додали — те першим надішлемо).
    private readonly Queue<EmailMessage> _outbox = new();

    // Stack: історія розсилок (LIFO: вершина стека — остання розсилка).
    private readonly Stack<MailingRecord> _history = new();

    private int _sentCounter;

    public int Count => _subscribers.Count;
    public IReadOnlyCollection<string> Subscribers => _subscribers;
    public int QueueLength => _outbox.Count;
    public int HistoryLength => _history.Count;

    /// <summary>Історія від вершини стека до дна (від новіших записів до старіших).</summary>
    public IEnumerable<MailingRecord> History => _history;

    // ===== HashSet =====

    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        int at = email.IndexOf('@');
        return at > 0 && at < email.Length - 1;
    }

    /// <summary>Додає підписника. Повертає false, якщо такий email уже є (дублікат).</summary>
    /// <exception cref="ArgumentException">Якщо email має некоректний формат.</exception>
    public bool Subscribe(string email)
    {
        if (!IsValidEmail(email))
        {
            throw new ArgumentException("Некоректний формат email.", nameof(email));
        }

        return _subscribers.Add(email.Trim());
    }

    public bool Unsubscribe(string email) => _subscribers.Remove(email);

    public bool IsSubscribed(string email) => _subscribers.Contains(email);

    // ===== Queue =====

    /// <summary>Ставить в чергу окремий лист (потрапляє в кінець черги).</summary>
    public void Enqueue(EmailMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        _outbox.Enqueue(message);
    }

    /// <summary>Ставить у чергу однаковий лист для кожного підписника.</summary>
    public void EnqueueMailing(string subject, string body)
    {
        // Порядок обходу HashSet не гарантується, тому для передбачуваності сортуємо.
        foreach (string email in _subscribers.OrderBy(e => e, StringComparer.OrdinalIgnoreCase))
        {
            _outbox.Enqueue(new EmailMessage(email, subject, body));
        }
    }

    /// <summary>Peek: переглядає перший лист у черзі, не видаляючи його.</summary>
    public EmailMessage? PeekNext() => _outbox.TryPeek(out var message) ? message : null;

    /// <summary>
    /// Dequeue: бере перший лист із черги, "надсилає" його
    /// і записує відправку в історію (Push у стек).
    /// </summary>
    public EmailMessage? SendNext()
    {
        if (!_outbox.TryDequeue(out var message))
        {
            return null;
        }

        _history.Push(new MailingRecord(++_sentCounter, message.Recipient, message.Subject));
        return message;
    }

    // ===== Stack =====

    /// <summary>Peek: переглядає вершину історії, не видаляючи запис.</summary>
    public MailingRecord? PeekLastMailing() => _history.TryPeek(out var record) ? record : null;

    /// <summary>Pop: видаляє з історії останній (найновіший) запис.</summary>
    public MailingRecord? RevokeLastMailing() => _history.TryPop(out var record) ? record : null;
}
