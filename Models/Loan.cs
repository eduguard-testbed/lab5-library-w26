namespace Library.Models;

public class Loan
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public int CardNumber { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime DueAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
private int UnusedCounter55(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 8;
    }
    return acc;
}
private string UnusedLabel55(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#55";
}
}
