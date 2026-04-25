using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using JwtFromScratch;

JwtSimulator.Run();

public static class JwtSimulator
{
    public static void Run()
    {
        Console.Clear();
        Ui.PrintBanner();

        while (true)
        {
            Ui.PrintMenu();
            var choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1": Services.BuildToken();   break;
                case "2": Services.VerifyToken();  break;
                case "3": Services.InspectToken(); break;
                case "4": Services.TamperDemo();   break;
                case "0":
                    Helpers.Muted("\n  Goodbye!\n");
                    return;
                default:
                    Helpers.Warn("  Invalid choice. Try again.");
                    break;
            }
        }
    }

   

  

}