namespace JwtFromScratch;

public static class Helpers
{
    public static void Muted(string msg) { Console.ForegroundColor = ConsoleColor.DarkGray; Console.WriteLine(msg); Console.ResetColor(); }
    public static void Warn(string msg)  { Console.ForegroundColor = ConsoleColor.Red;      Console.WriteLine(msg); Console.ResetColor(); }
    public static void Ok(string msg)    { Console.ForegroundColor = ConsoleColor.Green;    Console.WriteLine(msg); Console.ResetColor(); }

    public static string Prompt(string label, string def)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"{label} [{def}]: ");
        Console.ResetColor();
        var v = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(v) ? def : v;
    }

    public static string PromptLong(string label, string? def)
    {
        if (!string.IsNullOrEmpty(def)) Muted("  (press Enter to use last built token)");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"{label}: ");
        Console.ResetColor();
        var v = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(v) ? (def ?? "") : v;
    }

    public static int PromptInt(string label, int def)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"{label} [{def}]: ");
        Console.ResetColor();
        return int.TryParse(Console.ReadLine()?.Trim(), out var v) ? v : def;
    }

    public static void PauseForEnter()
    {
        Console.WriteLine();
        Muted("  Press Enter to return to menu…");
        Console.ReadLine();
        Console.Clear();
        Ui.PrintBanner();
    }

    public static string Truncate(string s, int max) => s.Length <= max ? s : s[..max];
}