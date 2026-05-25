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
        static List<decimal> amounts = new List<decimal>();
        static List<IncomeCategory?> incomeCategories = new List<IncomeCategory?>();
        static List<ExpenseCategory?> expenseCategories = new List<ExpenseCategory?>();

        // methods

        static void AddIncome()
        {
            while (true)
            {
                string input;
                decimal amount;
                int number;
                IncomeCategory selectedCategory;
                
                Console.WriteLine("Select an income category:");
                Console.WriteLine();

                foreach (IncomeCategory item in Enum.GetValues(typeof(IncomeCategory)))
                {
                    Console.WriteLine($"{(int)item} - {item}");
                }
                input = Console.ReadLine();

                if ( input == "0" )
                {
                    return;
                }

                if (int.TryParse(input, out number))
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
                    continue;
                }
                Console.Clear();
                Console.WriteLine("Enter amount:");
                amount = GetValidAmount();

                types.Add("Income");
                amounts.Add(amount);
                incomeCategories.Add(selectedCategory);
                expenseCategories.Add(null);

                Console.WriteLine($"Income of R{amount} added successfully!");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("Select an income category or press0 to return to main menu:");
            }
        }

        static void AddExpense()
        {
            while (true)
            {

                string input;
                decimal amount;
                int number;
                ExpenseCategory selectedCategory;
;
                Console.WriteLine("Select an expense category:");
                Console.WriteLine();

                foreach (ExpenseCategory item in Enum.GetValues(typeof(ExpenseCategory)))
                {
                    Console.WriteLine($"{(int)item} - {item}");
                }
                input = Console.ReadLine();
                if (input == "0")
                {
                    return;
                }

                if (int.TryParse(input, out number))
                {
                    selectedCategory = (ExpenseCategory)number;
                }
                else if (Enum.TryParse(input, true, out selectedCategory))
                {
                    // parsed by name
                }
                else
                {
                    Console.WriteLine("Invalid category, please try again.");
                    continue;
                }
                Console.Clear();
                Console.WriteLine("Enter amount:");
                amount = GetValidAmount();

                types.Add("Expense");
                amounts.Add(amount);
                incomeCategories.Add(null);
                expenseCategories.Add(selectedCategory);

                Console.WriteLine($"Expense of R{amount} added successfully!");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("Select an expense category or press 0 to return to main menu:");
            }
        }

        static void ViewTransactions()
        {
            if (types.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            Console.WriteLine("--- All Transactions ---");
            Console.WriteLine();

            for (int i = 0; i < types.Count; i++)
            {
                string category;

                if (types[i] == "Income")
                {
                    category = incomeCategories[i].ToString();
                }
                else
                {
                    category = expenseCategories[i].ToString();
                }

                Console.WriteLine($"{types[i]} | {category} | R{amounts[i]}");
            }
        }

        static void SearchTransactions()
        {
            bool found = false;
            string typeInput;
            string input;

            if (types.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            Console.WriteLine("Search by type:");
            Console.WriteLine("1 - Income");
            Console.WriteLine("2 - Expense");
            Console.WriteLine();

            typeInput = Console.ReadLine();

            if (typeInput == "1")
            {
                Console.WriteLine();
                Console.WriteLine("Select an income category:");
                Console.WriteLine();

                foreach (IncomeCategory item in Enum.GetValues(typeof(IncomeCategory)))
                {
                    Console.WriteLine($"{(int)item} - {item}");
                }

                IncomeCategory selectedCategory;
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

                Console.WriteLine();
                Console.WriteLine($"--- Income | {selectedCategory} ---");
                Console.WriteLine();

                for (int i = 0; i < types.Count; i++)
                {
                    if (types[i] == "Income" && incomeCategories[i] == selectedCategory)
                    {
                        Console.WriteLine($"{types[i]} | {incomeCategories[i]} | R{amounts[i]}");
                        found = true;
                    }
                }
            }
            else if (typeInput == "2")
            {
                Console.WriteLine();
                Console.WriteLine("Select an expense category:");
                Console.WriteLine();

                foreach (ExpenseCategory item in Enum.GetValues(typeof(ExpenseCategory)))
                {
                    Console.WriteLine($"{(int)item} - {item}");
                }

                ExpenseCategory selectedCategory;
                input = Console.ReadLine();

                if (int.TryParse(input, out int number))
                {
                    selectedCategory = (ExpenseCategory)number;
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

                Console.WriteLine();
                Console.WriteLine($"--- Expense | {selectedCategory} ---");
                Console.WriteLine();

                for (int i = 0; i < types.Count; i++)
                {
                    if (types[i] == "Expense" && expenseCategories[i] == selectedCategory)
                    {
                        Console.WriteLine($"{types[i]} | {expenseCategories[i]} | R{amounts[i]}");
                        found = true;
                    }
                }
            }

            else
            {
                Console.WriteLine("Invalid option, please try again.");
                return;
            }

            if (!found)
            {
                Console.WriteLine("No transactions found for that category.");
            }
        
        }

        static void ViewSummary()
        {
            decimal balance = 0;
            decimal totalIncome = 0;
            decimal totalExpenses = 0;
            if (types.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            totalIncome = 0;
            totalExpenses = 0;

            for (int i = 0; i < types.Count; i++)
            {
                if (types[i] == "Income")
                {
                    totalIncome += amounts[i];
                }
                else
                {
                    totalExpenses += amounts[i];
                }
            }

            balance = totalIncome - totalExpenses;

            Console.WriteLine("--- Budget Summary ---");
            Console.WriteLine();
            Console.WriteLine($"Total Income:   R{totalIncome}");
            Console.WriteLine($"Total Expenses: R{totalExpenses}");
            Console.WriteLine();
            Console.WriteLine($"Balance:        R{balance}");
            Console.WriteLine();

            if (balance > 0)
            {
                Console.WriteLine("You are within budget!");
            }
            else if (balance == 0)
            {
                Console.WriteLine("You are exactly on budget!");
            }
            else
            {
                Console.WriteLine("You are over budget!");
            }
        }

        //Validation checking methods
        static decimal GetValidAmount()
        {
            decimal amount;
            while (true)
            {
                if (!decimal.TryParse(Console.ReadLine(), out amount))
                {
                    Console.WriteLine("Invalid amount, please enter a number:");
                }
                else if (amount <= 0)
                {
                    Console.WriteLine("Amount must be greater than zero, please try again:");
                }
                else
                {
                    return amount;
                }
            }
        }

        //Main Program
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
                        Console.Clear();
                        Console.WriteLine("You selected Add Income.");
                        AddIncome();
                        break;

                    case MenuOptions.Add_Expense:
                        Console.Clear();
                        Console.WriteLine("You selected Add Expense.");
                        AddExpense();
                        break;

                    case MenuOptions.View_Transactions:
                        Console.Clear();
                        Console.WriteLine("You selected View Transactions.");
                        ViewTransactions();
                        break;

                    case MenuOptions.Search_Transactions:
                        Console.Clear();
                        Console.WriteLine("You selected Search Transactions.");
                        SearchTransactions();
                        break;

                    case MenuOptions.View_Summary:
                        Console.Clear();
                        Console.WriteLine("You selected View Summary.");
                        ViewSummary();
                        break;

                    case MenuOptions.Exit:
                        Console.Clear();
                        Console.WriteLine("Exiting the program. GoodBye!");
                        break;

                    default:
                        Console.Clear();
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
