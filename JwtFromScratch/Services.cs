using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace JwtFromScratch;

public class Services
{
    static string? _lastToken;
    static string? _lastSecret;
    
     // ── MENU 1: Build ────────────────────────────────────────────────────────
    public static void BuildToken()
    {
        Ui.Header("BUILD A JWT TOKEN");

        var sub    = Helpers.Prompt("  sub   (user id)   ", "user-42");
        var name   = Helpers.Prompt("  name              ", "John Doe");
        var email  = Helpers.Prompt("  email             ", "john@example.com");
        var role   = Helpers.Prompt("  role              ", "Admin");
        var mins   = Helpers.PromptInt("  expiry (minutes)  ", 60);
        var secret = Helpers.Prompt("  secret key        ", "my-super-secret-key-32-bytes!!");

        Console.WriteLine();

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var exp = now + (mins * 60);

        // STEP 1: Header
        Ui.Step(1, "Build the Header JSON  →  Base64Url encode it");
        var headerJson    = JsonSerializer.Serialize(new { alg = "HS256", typ = "JWT" });
        var headerEncoded = Base64UrlEncode(headerJson);
        Ui.ShowField("  JSON    ", headerJson, ConsoleColor.Red);
        Ui.ShowField("  Encoded ", headerEncoded, ConsoleColor.Red);

        // STEP 2: Payload
        Ui.Step(2, "Build the Payload (Claims) JSON  →  Base64Url encode it");
        var payloadObj = new Dictionary<string, object>
        {
            ["sub"]   = sub,   ["name"]  = name,
            ["email"] = email, ["role"]  = role,
            ["iat"]   = now,   ["exp"]   = exp,
            ["iss"]   = "jwt-from-scratch",
            ["aud"]   = "my-api"
        };
        var payloadJson    = JsonSerializer.Serialize(payloadObj);
        var payloadEncoded = Base64UrlEncode(payloadJson);
        Ui.ShowField("  JSON    ", payloadJson, ConsoleColor.Yellow);
        Ui.ShowField("  Encoded ", payloadEncoded, ConsoleColor.Yellow);
        Helpers.Muted("  ⚠  NOT secret — anyone can decode this. Signature only proves no tampering.");

        // STEP 3: Signing input
        Ui.Step(3, "Concatenate   header.payload   →  the exact string that gets signed");
        var signingInput = $"{headerEncoded}.{payloadEncoded}";
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write($"  {Helpers.Truncate(headerEncoded, 18)}…");
        Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write(".");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"{Helpers.Truncate(payloadEncoded, 18)}…");
        Console.ResetColor();

        // STEP 4: HMAC-SHA256
        Ui.Step(4, "HMAC-SHA256(secret, signingInput)  →  raw bytes  →  Base64Url");
        var sigEncoded = Sign(secret, signingInput);
        Helpers.Muted($"  Key bytes: UTF8(\"{Helpers.Truncate(secret, 14)}…\")  =  {Encoding.UTF8.GetByteCount(secret)} bytes");
        Ui.ShowField("  Sig     ", sigEncoded, ConsoleColor.Green);

        // STEP 5: Assemble
        Ui.Step(5, "Join with dots  →  final JWT");
        Console.WriteLine();
        Ui.PrintColoredToken(headerEncoded, payloadEncoded, sigEncoded);

        // Claims table                                                              
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ┌─ Claims Summary ─────────────────────────────────────────────────────┐");
        Console.ResetColor();
        PrintClaimsTable(payloadObj);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  └──────────────────────────────────────────────────────────────────────┘");
        Console.ResetColor();

        _lastToken  = $"{headerEncoded}.{payloadEncoded}.{sigEncoded}";
        _lastSecret = secret;

        Helpers.Muted("\n  Token saved. Use options 2/3/4 to verify, inspect, or tamper.");
        Helpers.PauseForEnter();
    }

    // ── MENU 2: Verify ───────────────────────────────────────────────────────
    public static void VerifyToken()
    {
        Ui.Header("VERIFY A JWT TOKEN");
        var token  = Helpers.PromptLong("  Paste JWT", _lastToken);
        var secret = Helpers.Prompt("  Secret key", _lastSecret ?? "my-super-secret-key-32-bytes!!");
        Console.WriteLine();
        VerifyAndPrint(token, secret);
        Helpers.PauseForEnter();
    }

    // ── MENU 3: Inspect ──────────────────────────────────────────────────────
    public static void InspectToken()
    {
        Ui.Header("INSPECT / DECODE A JWT");
        var token = Helpers.PromptLong("  Paste JWT", _lastToken);
        Console.WriteLine();

        var parts = token.Split('.');
        if (parts.Length != 3) { Helpers.Warn("  ✗ Invalid — needs exactly 3 dot-separated parts."); Helpers.PauseForEnter(); return; }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ── HEADER (Part 1) ─────────────────────────────────────────");
        Console.ResetColor();
        Ui.PrintDecoded(parts[0], ConsoleColor.Red);

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ── PAYLOAD / CLAIMS (Part 2) ───────────────────────────────");
        Console.ResetColor();
        Ui.PrintDecoded(parts[1], ConsoleColor.Yellow, checkExpiry: true);

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  ── SIGNATURE (Part 3) ──────────────────────────────────────");
        Console.WriteLine($"  {parts[2]}");
        Console.ResetColor();
        Helpers.Muted("  (Need the secret key to verify — use option 2)");

        Helpers.PauseForEnter();
    }

    // ── MENU 4: Tamper demo ──────────────────────────────────────────────────
    public static void TamperDemo()
    {
        Ui.Header("TAMPER DEMO — WHY SIGNATURES MATTER");

        if (_lastToken == null || _lastSecret == null)
        { Helpers.Warn("  Build a token first (option 1)."); Helpers.PauseForEnter(); return; }

        var parts = _lastToken.Split('.');
        var pJson = Base64UrlDecode(parts[1]);
        var payload = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(pJson)!;

        var originalRole = payload.ContainsKey("role") ? payload["role"].GetString() : "User";
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($"  Original role: ");
        Console.ResetColor();
        Console.WriteLine(originalRole);

        var newRole = Helpers.Prompt("  Change role to", "SuperAdmin");

        // Rebuild payload with tampered role, keep original signature
        var tampered = new Dictionary<string, object>();
        foreach (var kv in payload)
            tampered[kv.Key] = kv.Key == "role" ? (object)newRole
                : kv.Value.ValueKind == JsonValueKind.Number ? kv.Value.GetInt64()
                : (object)(kv.Value.GetString() ?? "");

        var tamperedEncoded = Base64UrlEncode(JsonSerializer.Serialize(tampered));
        var tamperedToken   = $"{parts[0]}.{tamperedEncoded}.{parts[2]}";

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ── Tampered token (payload changed, OLD signature kept) ────");
        Console.ResetColor();
        Ui.PrintColoredToken(parts[0], tamperedEncoded, parts[2]);

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("  ── Verification result ─────────────────────────────────────");
        Console.ResetColor();
        VerifyAndPrint(tamperedToken, _lastSecret);

        Console.WriteLine();
        Helpers.Muted("  Why? The server re-runs: HMAC(secret, newHeader.newPayload)");
        Helpers.Muted("  That gives a different signature than the one in the token.");
        Helpers.Muted("  You can't fake a role without knowing the secret key.");

        Helpers.PauseForEnter();
    }
    
      // ── Core JWT logic (pure .NET built-ins) ─────────────────────────────────

    static string Base64UrlEncode(string input)
    {
        var b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
        return b64.Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    public static string Base64UrlDecode(string input)
    {
        var b64 = input.Replace('-', '+').Replace('_', '/');
        b64 = (b64.Length % 4) switch { 2 => b64 + "==", 3 => b64 + "=", _ => b64 };
        return Encoding.UTF8.GetString(Convert.FromBase64String(b64));
    }

    // This is exactly what SigningCredentials + HmacSha256 does internally
    static string Sign(string secret, string signingInput)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var sig = hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput));
        return Convert.ToBase64String(sig).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    static void VerifyAndPrint(string token, string secret)
    {
        var parts = token.Split('.');
        if (parts.Length != 3) { Helpers.Warn("  ✗ Invalid format."); return; }

        var expected = Sign(secret, $"{parts[0]}.{parts[1]}");
        var actual   = parts[2];

        // Constant-time compare — avoids timing attacks
        var valid = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(actual));

        if (valid)
        {
            Helpers.Ok("  ✓ Signature VALID — token is authentic and untampered");
            try
            {
                var pDoc = JsonDocument.Parse(Base64UrlDecode(parts[1]));
                if (pDoc.RootElement.TryGetProperty("exp", out var expEl))
                {
                    var expTime = DateTimeOffset.FromUnixTimeSeconds(expEl.GetInt64());
                    if (expTime < DateTimeOffset.UtcNow)
                        Helpers.Warn($"  ⚠  But EXPIRED at {expTime.LocalDateTime:yyyy-MM-dd HH:mm:ss}");
                    else
                        Helpers.Ok($"  ✓ Not expired — valid until {expTime.LocalDateTime:yyyy-MM-dd HH:mm:ss}");
                }
            }
            catch { }
        }
        else
        {
            Helpers.Warn("  ✗ Signature INVALID — tampered or wrong secret key");
            Helpers.Muted($"  Expected: {Helpers.Truncate(expected, 32)}…");
            Helpers.Muted($"  Got:      {Helpers.Truncate(actual, 32)}…");
        }
    }

    // ── Display helpers ───────────────────────────────────────────────────────

  

    static void PrintClaimsTable(Dictionary<string, object> payload)
    {
        var types = new Dictionary<string, string>
        {
            ["sub"] = "Registered", ["iat"] = "Registered", ["exp"] = "Registered",
            ["iss"] = "Registered", ["aud"] = "Registered", ["name"] = "Public",
            ["email"] = "Public",   ["role"] = "Private"
        };
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  {"CLAIM",-10} {"VALUE",-35} TYPE");
        Console.WriteLine("  " + new string('─', 72));
        Console.ResetColor();
        foreach (var kv in payload)
        {
            var val = kv.Value.ToString() ?? "";
            if ((kv.Key == "iat" || kv.Key == "exp") && long.TryParse(val, out var ts))
            {
                var dt = DateTimeOffset.FromUnixTimeSeconds(ts).LocalDateTime;
                val = $"{ts}  ({dt:HH:mm:ss})";
            }
            Console.ForegroundColor = ConsoleColor.Yellow;   Console.Write($"  {kv.Key,-10}");
            Console.ForegroundColor = ConsoleColor.White;    Console.Write($" {Helpers.Truncate(val, 33),-35}");
            Console.ForegroundColor = ConsoleColor.DarkGray; Console.WriteLine($" {(types.TryGetValue(kv.Key, out var t) ? t : "Private")}");
            Console.ResetColor();
        }
    }
}