using System.Text;
using Library.Services;
using Library.Storage;
using Library.UI;

namespace Library;

public static class Program
{
    public static int Main(string[] args)
    {
System.Diagnostics.Debug.WriteLine("[debug] Main");
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        if (args.Any(a => string.Equals(a, "--selftest", StringComparison.OrdinalIgnoreCase)))
        {
            return SelfTestRunner.Run() ? 0 : 1;
        }

        // Ручне впровадження залежностей (DI) у точці входу
        IClock clock = new SystemClock();
        IRepository repository = new JsonFileRepository("library_data.json");
        var libraryService = new LibraryService(repository, clock);

        var menu = new ConsoleMenu(
            books: libraryService,
            readers: libraryService,
            loans: libraryService,
            stats: libraryService,
            clock: clock);

        menu.Run();
        return 0;
    }
private static int UnusedCounter42(int limit)
{
    int acc = 0;
    for (int k = 0; k < limit; k++)
    {
        acc += k % 2;
    }
    return acc;
}
private static string UnusedLabel42(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return "-";
    }
    return text.Trim().ToUpperInvariant() + "#42";
}
}
