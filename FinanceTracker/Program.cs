//using FinanceTracker.Data;
//using FinanceTracker.Models.Enums;
//using FinanceTracker.Services;
//using FinanceTracker.Utilities;

//namespace FinanceTracker
//{
//    class Program
//    {
//        private static ITransactionService _transactionService;

//        static void Main(string[] args)
//        {
//            InitializeServices();
//            ShowMainMenu();
//        }

//        static void InitializeServices()
//        {
//            var repository = new FileTransactionRepository();
//            _transactionService = new TransactionService(repository);
//        }

//        static void ShowMainMenu()
//        {
//            while (true)
//            {
//                Console.Clear();
//                Console.WriteLine("=== PERSONAL FINANCE MANAGER ===");
//                Console.WriteLine("1. Add Transaction");
//                Console.WriteLine("2. Show All Transactions");
//                Console.WriteLine("3. Show Balance");
//                Console.WriteLine("0. Exit");
//                Console.Write("Choose an option: ");

//                var choice = Console.ReadLine();

//                switch (choice)
//                {
//                    case "1":
//                        AddTransactionMenu();
//                        break;

//                    case "2":
//                        ShowAllTransactions();
//                        break;

//                    case "3":
//                        ShowBalance();
//                        break;

//                    case "0":
//                        return;

//                    default:
//                        ConsoleHelper.PrintError("Invalid choice!");
//                        break;
//                }
//            }
//        }

//        static void AddTransactionMenu()
//        {
//            Console.Clear();
//            Console.WriteLine("=== ADD TRANSACTION ===");

//            var amount = ConsoleHelper.ReadDecimal("Amount: ");
//            var description = ConsoleHelper.ReadString("Description: ");

//            Console.WriteLine("Transaction Type:");
//            Console.WriteLine("1. Income");
//            Console.WriteLine("2. Expense");

//            var typeChoice = Console.ReadLine();
//            var type = typeChoice == "1" ? TransactionType.Income : TransactionType.Expense;

//            var category = ConsoleHelper.ReadString("Category: ");

//            _transactionService.AddTransaction(amount, description, type, category);

//            ConsoleHelper.PrintSuccess("Transaction added successfully!");
//            Console.ReadKey();
//        }

//        static void ShowAllTransactions()
//        {
//            Console.Clear();
//            Console.WriteLine("=== ALL TRANSACTIONS ===");

//            var transactions = _transactionService.GetAllTransactions();

//            if (!transactions.Any())
//            {
//                ConsoleHelper.PrintWarning("No transactions found.");
//            }
//            else
//            {
//                foreach (var transaction in transactions)
//                {
//                    var typeSymbol = transaction.Type == TransactionType.Income ? "📈" : "📉";

//                    Console.WriteLine(
//                        $"{typeSymbol} {transaction.Date:dd.MM.yyyy} | " +
//                        $"{transaction.Amount,10:C} | {transaction.Description}"
//                    );
//                }
//            }

//            Console.WriteLine("\nPress any key to continue...");
//            Console.ReadKey();
//        }

//        static void ShowBalance()
//        {
//            Console.Clear();

//            var balance = _transactionService.GetTotalBalance();

//            Console.WriteLine("=== CURRENT BALANCE ===");
//            Console.WriteLine($"Balance: {balance:C}");

//            Console.WriteLine("\nPress any key to continue...");
//            Console.ReadKey();
//        }
//    }
//}



using System.Diagnostics; // Assertion ke liye
using FinanceTracker.Data;
using FinanceTracker.Models.Enums;
using FinanceTracker.Services;
using FinanceTracker.Utilities;

namespace FinanceTracker
{
    class Program
    {
        // Encapsulation: service ko private rakha
        private static ITransactionService _transactionService;

        static void Main(string[] args)
        {
            try // Defensive Programming: unexpected errors handle
            {
                InitializeServices();

                // Assertion: ensure service initialized successfully
                Debug.Assert(_transactionService != null,
                    "TransactionService should not be null.");

                ShowMainMenu();
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Unexpected Error: {ex.Message}");
            }
        }

        static void InitializeServices()
        {
            // Refactoring: meaningful variable name
            var repository = new FileTransactionRepository();

            _transactionService = new TransactionService(repository);
        }

        static void ShowMainMenu()
        {
            bool isRunning = true;   // Refactoring: avoid while(true)

            while (isRunning)
            {
                Console.Clear();
                DisplayMenu(); // Refactoring: extracted method

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTransactionMenu();
                        break;

                    case "2":
                        ShowAllTransactions();
                        break;

                    case "3":
                        ShowBalance();
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        ConsoleHelper.PrintError("Invalid choice!");
                        PauseScreen();
                        break;
                }
            }
        }

        // Refactoring: separated menu display logic
        static void DisplayMenu()
        {
            Console.WriteLine("=== PERSONAL FINANCE MANAGER ===");
            Console.WriteLine("1. Add Transaction");
            Console.WriteLine("2. Show All Transactions");
            Console.WriteLine("3. Show Balance");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
        }

        static void AddTransactionMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ADD TRANSACTION ===");

            var amount = ConsoleHelper.ReadDecimal("Amount: ");

            // Assertion: amount must always be positive
            Debug.Assert(amount > 0,
                "Amount must be greater than zero.");

            var description = ConsoleHelper.ReadString("Description: ");

            Console.WriteLine("Transaction Type:");
            Console.WriteLine("1. Income");
            Console.WriteLine("2. Expense");

            var typeChoice = Console.ReadLine();

            // Defensive Programming: validate input
            if (typeChoice != "1" && typeChoice != "2")
            {
                ConsoleHelper.PrintError("Invalid transaction type!");
                PauseScreen();
                return;
            }

            var type = typeChoice == "1"
                ? TransactionType.Income
                : TransactionType.Expense;

            var category = ConsoleHelper.ReadString("Category: ");

            // Defensive Programming: check empty strings
            if (string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(category))
            {
                ConsoleHelper.PrintError(
                    "Description and Category cannot be empty!");
                PauseScreen();
                return;
            }

            _transactionService.AddTransaction(
                amount,
                description,
                type,
                category
            );

            ConsoleHelper.PrintSuccess(
                "Transaction added successfully!");
            PauseScreen();
        }

        static void ShowAllTransactions()
        {
            Console.Clear();
            Console.WriteLine("=== ALL TRANSACTIONS ===");

            // Optimization: store result once
            var transactions =
                _transactionService.GetAllTransactions().ToList();

            if (!transactions.Any())
            {
                ConsoleHelper.PrintWarning(
                    "No transactions found.");
            }
            else
            {
                foreach (var transaction in transactions)
                {
                    var typeSymbol =
                        transaction.Type == TransactionType.Income
                        ? "📈"
                        : "📉";

                    Console.WriteLine(
                        $"{typeSymbol} " +
                        $"{transaction.Date:dd.MM.yyyy} | " +
                        $"{transaction.Amount,10:C} | " +
                        $"{transaction.Description}"
                    );
                }
            }

            PauseScreen();
        }

        static void ShowBalance()
        {
            Console.Clear();

            var balance =
                _transactionService.GetTotalBalance();

            Console.WriteLine(
                "=== CURRENT BALANCE ===");
            Console.WriteLine(
                $"Balance: {balance:C}");

            PauseScreen();
        }

        // Refactoring: reused method
        static void PauseScreen()
        {
            Console.WriteLine(
                "\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}