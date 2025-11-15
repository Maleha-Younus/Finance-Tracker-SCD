using FinanceTracker.Data;
using FinanceTracker.Models.Enums;
using FinanceTracker.Services;
using FinanceTracker.Utilities;

namespace FinanceTracker
{
    class Program
    {
        private static ITransactionService _transactionService;
        static void Main(string[] args)
        {
            InitializeServices();
            ShowMainMenu();
        }

        static void InitializeServices()
        {
            var repisitory = new FileTransactionRepository();
            _transactionService = new TransactionService(repisitory);
        }

        static void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== PERSONAL FINANCE MANAGER ===");
                Console.WriteLine("1. Добавить операцию");
                Console.WriteLine("2. Показать все операции"); 
                Console.WriteLine("3. Показать баланс");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");
                
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddTransactionMenu();
                        break;
                    case "2": ShowAllTransactions();
                        break;
                    case "3": ShowBalance();
                        break;
                    case "0": return;
                    default: ConsoleHelper.PrintError("Неверный выбор!"); 
                        break;
                    
                }
            }
        }

        static void AddTransactionMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ ОПЕРАЦИИ ===");

            var amount = ConsoleHelper.ReadDecimal("Сумма: ");
            var description = ConsoleHelper.ReadString("Описание: ");

            Console.WriteLine("Тип операции");
            Console.WriteLine("1. Доход");
            Console.WriteLine("2. Расход");
            var typeChoice = Console.ReadLine();
            
            var type = typeChoice == "1" ? TransactionType.Income : TransactionType.Expense;            
            var category = ConsoleHelper.ReadString("Категория: ");
            
            _transactionService.AddTransaction(amount, description, type, category);
            ConsoleHelper.PrintSuccess("Операция добавлена");
            Console.ReadKey();
        }

        static void ShowAllTransactions()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ ОПЕРАЦИИ ===");
            
            var transactions = _transactionService.GetAllTransactions();
            if (!transactions.Any())
            {
                ConsoleHelper.PrintWarning("Операций нет");
            }
            else
            {
                foreach (var transaction in transactions)
                {
                    var typeSymbol = transaction.Type == TransactionType.Income ? "📈" : "📉";
                    Console.WriteLine($"{typeSymbol} {transaction.Date:dd.MM.yyyy} | " +
                                      $"{transaction.Amount,10:C} | {transaction.Description}");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ShowBalance()
        {
            Console.Clear();
            var balance = _transactionService.GetTotalBalance();
            Console.WriteLine($"=== ТЕКУЩИЙ БАЛАНС ===");
            Console.WriteLine($"Баланс: {balance:C}");
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}