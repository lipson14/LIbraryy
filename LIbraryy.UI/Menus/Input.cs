using Spectre.Console;

namespace LIbraryy.UI.Menus
{
	public static class Input
	{
		public static string ReadText(string prompt)
		{
			Console.Write(prompt);
			return (Console.ReadLine() ?? "").Trim();
		}

		public static string ReadPassword(string prompt)
		{
			return AnsiConsole.Prompt(new TextPrompt<string>(prompt).Secret());
		}

		public static int ReadInt(string prompt)
		{
			while (true)
			{
				Console.Write(prompt);
				if (int.TryParse(Console.ReadLine(), out int value))
				{
					return value;
				}
				Console.WriteLine("Enter a whole number.");
			}
		}

		public static bool ReadYesNo(string prompt)
		{
			while (true)
			{
				Console.Write(prompt + " (y/n): ");
				string answer = (Console.ReadLine() ?? "").Trim().ToLower();
				if (answer == "y")
				{
					return true;
				}
				if (answer == "n")
				{
					return false;
				}
				Console.WriteLine("Enter y or n.");
			}
		}
	}
}
