using LIbraryy.Application.DTOs;
using LIbraryy.Application.Services.Interfaces;
using LIbraryy.Domain.Models;
using LIbraryy.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Spectre.Console;

namespace LIbraryy.UI.Menus
{
	public class MainMenu
	{
		private readonly IUserService _userService;
		private readonly AdminMenu _adminMenu;
		private readonly ClientMenu _clientMenu;
		private readonly LogRepository _logRepository;
		private readonly IConfiguration _configuration;

		public MainMenu(IUserService userService, AdminMenu adminMenu, ClientMenu clientMenu,
			LogRepository logRepository, IConfiguration configuration)
		{
			_userService = userService;
			_adminMenu = adminMenu;
			_clientMenu = clientMenu;
			_logRepository = logRepository;
			_configuration = configuration;
		}

		public void Show()
		{
			while (true)
			{
				Console.WriteLine("\nWelcome to the Library Application!");
				Console.WriteLine("Please select an option:");
				Console.WriteLine("1. Register");
				Console.WriteLine("2. Login");
				Console.WriteLine("3. Verify");
				Console.WriteLine("0. Exit");

				int choice = Input.ReadInt("Choose: ");
				if (choice == 0)
				{
					return;
				}

				try
				{
					switch (choice)
					{
						case 1:
							Register();
							break;
						case 2:
							Login();
							break;
						case 3:
							Verify();
							break;
						default:
							Console.WriteLine("No such menu option.");
							break;
					}
				}
				catch (Exception e)
				{
					Console.WriteLine("Error: " + e.Message);
					_logRepository.Log($"Error in main menu option {choice}: {e.Message}");
				}
			}
		}

		private void Register()
		{
			CreateUserDTO newUser = new CreateUserDTO
			{
				Username = Input.ReadText("Username: "),
				Email = Input.ReadText("Email: "),
				Password = Input.ReadPassword("Password: "),
				Role = Enum.Parse<UserRole>(AnsiConsole.Prompt(
					new SelectionPrompt<string>()
						.Title("Select your role")
						.AddChoices("User", "Admin")))
			};

			if (newUser.Role == UserRole.Admin && !IsSecretWordCorrect())
			{
				Console.WriteLine("Incorrect secret word. You cannot register as Admin.");
				_logRepository.Log($"Admin registration refused for {newUser.Email}");
				return;
			}

			Console.WriteLine("Sending the verification e-mail...");
			_userService.AddUser(newUser);
			_logRepository.Log($"User {newUser.Email} registered as {newUser.Role}");

			Console.WriteLine($"Registered. A verification code was sent to {newUser.Email}.");
			Console.WriteLine("Choose Verify to activate your account.");
		}

		private bool IsSecretWordCorrect()
		{
			string? expected = _configuration["secretWord"];
			string entered = Input.ReadPassword("Secret word: ");
			return !string.IsNullOrWhiteSpace(expected) && entered == expected;
		}

		private void Login()
		{
			UserDTO user = _userService.Login(Input.ReadText("Username: "), Input.ReadPassword("Password: "));
			_logRepository.Log($"User {user.Username} logged in");
			Console.WriteLine($"\nHello, {user.Username}!");

			if (user.Role == UserRole.Admin)
			{
				_adminMenu.Show(user);
			}
			else
			{
				_clientMenu.Show(user);
			}
		}

		private void Verify()
		{
			string username = Input.ReadText("Username: ");
			_userService.VerifyUser(username, Input.ReadText("Verification code: "));
			_logRepository.Log($"User {username} verified");
			Console.WriteLine("Account verified. You can log in now.");
		}
	}
}
