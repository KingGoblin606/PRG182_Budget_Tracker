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
        enum MenuOptions
        {
            Add_Income = 1,
            Add_Expense,
            View_Transactions,
            Search_Transactions,
            View_Summary,
            Exit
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
            
	    }
            
	    // Method for adding income to Income List
	    static void AddIncome()
	    {

	    }

	    // Method for adding expense to Expenses List
	    static void AddExpense()
	    {

	    }

	    // Method for viewing summaries of data
	    static void ViewSummary()
	    {

	    }

	    // Method for viewing transactions()
	    static void ViewTransaction()
	    {

	    }
	}
    }
}
