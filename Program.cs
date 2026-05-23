using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PRG182_Budget_Tracker
{
    internal class Program
    {

        // enums: main menu
        enum MenuOptions
        {
            Add_Income = 1,
            Add_Expense,
            View_Transactions,
            Search_Transactions,
            View_Summary,
            Exit
        }

        // enums: categories
        public enum IncomeCategory
        {
            Salary = 1,
            Freelance,
            Business,
            Gift,
            Other
        }

        public enum ExpenseCategory
        {
            Rent = 1,
            Food,
            Transport,
            Entertainment,
            Utilities,
            Other
        }

        // data storage
        static List<string> types = new List<string>();
        static List<string> descriptions = new List<string>();
        static List<decimal> amounts = new List<decimal>();
        static List<IncomeCategory?> incomeCategories = new List<IncomeCategory?>();
        static List<ExpenseCategory?> expenseCategories = new List<ExpenseCategory?>();

        // methods

        static void AddIncome()
        {
            string input;
            IncomeCategory selectedCategory;
            Console.WriteLine("Select an income category:");
            Console.WriteLine();

            foreach (IncomeCategory item in Enum.GetValues(typeof(IncomeCategory)))
            {
                Console.WriteLine($"{(int)item} - {item}");
            }
            input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                selectedCategory = (IncomeCategory)number;
            }
            else if (Enum.TryParse(input, true, out selectedCategory))
            {
                // parsed by name
            }
            else
            {
                Console.WriteLine("Invalid category, please try again.");
                return;
            }

            Console.WriteLine("Enter a description:");
            string description = Console.ReadLine();

            Console.WriteLine("Enter amount:");
            decimal amount;

            while (!decimal.TryParse(Console.ReadLine(), out amount))
            {
                Console.WriteLine("Invalid amount, please enter a number:");
            }

            types.Add("Income");
            descriptions.Add(description);
            amounts.Add(amount);
            incomeCategories.Add(selectedCategory);
            expenseCategories.Add(null);

            Console.WriteLine($"Income of {amount:C} added successfully!");
        
        }
        
        static void AddExpense()
        {
            
        }

        static void ViewTransactions()
        {
        }

        static void SearchTransactions()
        {
        }
        static void ViewSummary()
        {
        } 

        static void Main(string[] args)
        {
            //Var declarations
            string input;
            MenuOptions selected;

            while (true)
            {


                // Display menu
                Console.WriteLine("Select a budget category:");
                Console.WriteLine();

                foreach (MenuOptions item in Enum.GetValues(typeof(MenuOptions)))
                {
                    string display = item.ToString().Replace("_", " ");
                    Console.WriteLine($"{(int)item} - {display}");
                }

                input = Console.ReadLine();


                if (int.TryParse(input, out int number))
                {
                    selected = (MenuOptions)number;
                }
                else if (Enum.TryParse(input.Replace(" ", "_"), true, out selected))
                {
                    // parsed by name
                }
                else
                {
                    Console.WriteLine("Invalid option, please try again.");
                    continue;
                }

                switch (selected)
                {
                    case MenuOptions.Add_Income:
                        Console.WriteLine("You selected Add Income.");
                        AddIncome();
                        break;

                    case MenuOptions.Add_Expense:
                        Console.WriteLine("You selected Add Expense.");
                        break;

                    case MenuOptions.View_Transactions:
                        Console.WriteLine("You selected View Transactions.");
                        break;

                    case MenuOptions.Search_Transactions:
                        Console.WriteLine("You selected Search Transactions.");
                        break;

                    case MenuOptions.View_Summary:
                        Console.WriteLine("You selected View Summary.");
                        break;

                    case MenuOptions.Exit:
                        Console.WriteLine("Exiting the program. GoodBye!");
                        break;

                    default:
                        Console.WriteLine("Unknown option.");
                        break;
                }

                if (selected == MenuOptions.Exit)
                    break;

                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}
