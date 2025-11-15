namespace FinanceTracker.Utilities;

public static class ConsoleHelper
{
    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅{message}");
        Console.ResetColor();
    }
    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ {message}");
        Console.ResetColor();
    }
    public static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"⚠️ {message}");
        Console.ResetColor();
    }

    public static decimal ReadDecimal(string promt)
    {
        while (true)
        {
            Console.WriteLine(promt);
            if (decimal.TryParse(Console.ReadLine(), out decimal result) && result > 0)
                return result;
            PrintError("Введите корректную положительную сумму!");
            
        }
    }

    public static string ReadString(string promt)
    {
        Console.WriteLine(promt);
        return Console.ReadLine() ?? string.Empty;
    }
}