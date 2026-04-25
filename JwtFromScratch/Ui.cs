using System.Text.Json;

namespace JwtFromScratch;

public class Ui
{
    public static void PrintBanner()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"
  ╔══════════════════════════════════════════════════════╗
  ║         J W T   F R O M   S C R A T C H             ║
  ║     No packages. Only System.Security.Cryptography   ║
  ╚══════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    public static void PrintMenu()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ┌─ Menu ──────────────────────────────┐");
        Console.ResetColor();
        Console.WriteLine("  │  1  Build a JWT token               │");
        Console.WriteLine("  │  2  Verify a JWT token              │");
        Console.WriteLine("  │  3  Inspect / decode a JWT          │");
        Console.WriteLine("  │  4  Tamper demo (see why it breaks) │");
        Console.WriteLine("  │  0  Exit                            │");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  └─────────────────────────────────────┘");
        Console.ResetColor();
        Console.Write("Choice: ");
    }

    public static void Header(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  ══ {title} ══");
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void Step(int n, string desc)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write($"  ── Step {n}: ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(desc);
        Console.ResetColor();
    }

    public static void ShowField(string label, string val, ConsoleColor color)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write(label);
        Console.ForegroundColor = color;                 Console.WriteLine(val);
        Console.ResetColor();
    }

    public static void PrintColoredToken(string h, string p, string s)
    {
        Console.ForegroundColor = ConsoleColor.Red;     Console.Write($"  {h}");
        Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write(".");
        Console.ForegroundColor = ConsoleColor.Yellow;  Console.Write(p);
        Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write(".");
        Console.ForegroundColor = ConsoleColor.Green;   Console.WriteLine(s);
        Console.ResetColor();
    }

    public static void PrintDecoded(string encoded, ConsoleColor valColor, bool checkExpiry = false)
    {
        try
        {
            var json = Services.Base64UrlDecode(encoded);
            var doc  = JsonDocument.Parse(json);
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"  {prop.Name,-10}: ");
                Console.ForegroundColor = valColor;
                if ((prop.Name == "iat" || prop.Name == "exp") && prop.Value.ValueKind == JsonValueKind.Number)
                {
                    var dt = DateTimeOffset.FromUnixTimeSeconds(prop.Value.GetInt64()).LocalDateTime;
                    Console.Write(prop.Value);
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write($"  ({dt:yyyy-MM-dd HH:mm:ss})");
                }
                else Console.Write(prop.Value);
                Console.WriteLine();
                Console.ResetColor();
            }
            if (checkExpiry && doc.RootElement.TryGetProperty("exp", out var expEl))
            {
                var expTime = DateTimeOffset.FromUnixTimeSeconds(expEl.GetInt64());
                Console.WriteLine();
                if (expTime < DateTimeOffset.UtcNow) Helpers.Warn($"  ⚠  EXPIRED at {expTime.LocalDateTime:yyyy-MM-dd HH:mm:ss}");
                else Helpers.Ok($"  ✓ Valid until {expTime.LocalDateTime:yyyy-MM-dd HH:mm:ss}");
            }
        }
        catch { Helpers.Warn("  Could not decode — invalid Base64Url or JSON."); }
    }
}