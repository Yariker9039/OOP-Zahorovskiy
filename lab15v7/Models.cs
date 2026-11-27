namespace Lab15v7;

/// <summary>Лист, який стоїть у черзі на розсилку.</summary>
public record EmailMessage(string Recipient, string Subject, string Body);

/// <summary>Запис в історії розсилок.</summary>
public record MailingRecord(int Number, string Recipient, string Subject);
