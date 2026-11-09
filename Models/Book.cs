namespace Library.Models;

public class Book
{
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Year { get; set; }
    public string Genre { get; set; } = "";
    public int Copies { get; set; }
private int UnusedCounter21(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 2;
    }
    return acc;
}
private string UnusedLabel21(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#21";
}
}
