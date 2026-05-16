//namespace FinanceTracker.Utilities;

//public static class ConsoleHelper
//{
//    public static void PrintSuccess(string message)
//    {
//        Console.ForegroundColor = ConsoleColor.Green;
//        Console.WriteLine($"✅ {message}");
//        Console.ResetColor();
//    }

//    public static void PrintError(string message)
//    {
//        Console.ForegroundColor = ConsoleColor.Red;
//        Console.WriteLine($"❌ {message}");
//        Console.ResetColor();
//    }

//    public static void PrintWarning(string message)
//    {
//        Console.ForegroundColor = ConsoleColor.Yellow;
//        Console.WriteLine($"⚠️ {message}");
//        Console.ResetColor();
//    }

//    public static decimal ReadDecimal(string prompt)
//    {
//        while (true)
//        {
//            Console.Write(prompt);

//            if (decimal.TryParse(Console.ReadLine(), out decimal result) && result > 0)
//                return result;

//            PrintError("Please enter a valid positive amount!");
//        }
//    }

//    public static string ReadString(string prompt)
//    {
//        Console.Write(prompt);
//        return Console.ReadLine() ?? string.Empty;
//    }
//}


using System;

namespace FinanceTracker.Utilities;

public static class ConsoleHelper
{
    // Refactoring: Reusable UI method for success messages
    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ {message}");
        Console.ResetColor();
    }

    // Refactoring: Reusable UI method for error messages
    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ {message}");
        Console.ResetColor();
    }

    // Refactoring: Reusable UI method for warning messages
    public static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"⚠️ {message}");
        Console.ResetColor();
    }

    // Defensive Programming: strict input validation
    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string? input = Console.ReadLine();

            // Defensive Programming: null/empty check
            if (string.IsNullOrWhiteSpace(input))
            {
                PrintError("Input cannot be empty!");
                continue;
            }

            // Defensive Programming: type + range validation
            if (decimal.TryParse(input, out decimal result))
            {
                if (result > 0)
                    return result;

                PrintError("Amount must be greater than 0!");
            }
            else
            {
                PrintError("Invalid number format!");
            }
        }
    }

    // Optimization + Defensive Programming
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);

        string? input = Console.ReadLine();

        // Defensive Programming: avoid null return
        if (string.IsNullOrWhiteSpace(input))
        {
            PrintWarning("Empty input detected, using default value.");
            return "N/A";
        }

        return input.Trim(); // Optimization: remove unnecessary spaces
    }
}