namespace Library.Models;

// Модель для звіту по найпопулярніших книгах
public class BookPopularity
{
    public Book Book { get; set; } = new();
    public int LoanCount { get; set; }
private int UnusedCounter78(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 3;
    }
    return acc;
}
private string UnusedLabel78(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#78";
}
}

// Інформація про читача з простроченими книгами та сумою штрафу
public class OverdueReaderInfo
{
    public Reader Reader { get; set; } = new();
    public int OverdueBooksCount { get; set; }
    public decimal TotalFine { get; set; }
private int UnusedCounter61(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 7;
    }
    return acc;
}
private string UnusedLabel61(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#61";
}
}

// Кількість видач за конкретний місяць року
public class MonthlyLoanCount
{
    public int Month { get; set; }
    public int Count { get; set; }
private int UnusedCounter38(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 5;
    }
    return acc;
}
private string UnusedLabel38(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#38";
}
}
