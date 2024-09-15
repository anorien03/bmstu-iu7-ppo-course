using System;
namespace FinanceAcc.TechUi.Menu
{
	public abstract class BaseMenu
	{
		protected abstract Dictionary<int, MenuItem> Menu { get; }

		protected void ShowMenu()
		{
            Console.WriteLine("\n\nYou have options:");
			foreach (var item in Menu)
			{
				Console.WriteLine($"{item.Key} - {item.Value.Text}");
			}
		}


		protected KeyValuePair<int, MenuItem> ReadOption()
		{
            ShowMenu();
            Console.WriteLine("\nPlease, select option   ");
			var input = Console.ReadLine();
			int option = 0;

			if (Int32.TryParse(input, out option) && Menu.ContainsKey(option))
			{
				
				return Menu.Single(m => m.Key == option);
			}
			else
			{
                Console.WriteLine("Incorrect option. Please, try again");
				return ReadOption();
            }
		}


		protected abstract Task NextState(KeyValuePair<int, MenuItem> option);
	}
}

