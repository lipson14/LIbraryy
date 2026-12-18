using LIbraryy.Application.DTOs;
using LIbraryy.Application.Services.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.UI.Menus
{
	public class UserMenu
	{
		private readonly IUserService _userService;

		public UserMenu(IUserService userService)
		{
			_userService = userService;
		}

		public void Show()
		{
			while (true)
			{
				Console.WriteLine("\n--- USERS ---");
				Console.WriteLine("1. List all");
				Console.WriteLine("2. Get by ID");
				Console.WriteLine("3. Add");
				Console.WriteLine("4. Update");
				Console.WriteLine("5. Delete");
				Console.WriteLine("6. Verify (enter code)");
				Console.WriteLine("7. Get by email");
				Console.WriteLine("8. Show all active");
				Console.WriteLine("0. Back");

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
							var users = _userService.GetAllUsers();
							if (users.Count == 0)
							{
								Console.WriteLine("No users found.");
							}
							foreach (var u in users)
							{
								PrintUser(u);
							}
							break;
						case 2:
							PrintUser(_userService.GetUserById(Input.ReadInt("User ID: ")));
							break;
						case 3:
							CreateUserDTO newUser = new CreateUserDTO
							{
								Username = Input.ReadText("Username: "),
								Email = Input.ReadText("Email: "),
								Password = Input.ReadPassword("Password: "),
								Role = ReadRole()
							};
							Console.WriteLine("Sending the verification e-mail...");
							_userService.AddUser(newUser);
							Console.WriteLine($"User added. A verification code was sent to {newUser.Email}.");
							break;
						case 4:
							int id = Input.ReadInt("User ID: ");
							PrintUser(_userService.GetUserById(id));
							_userService.UpdateUser(id, new UpdateUserDTO
							{
								Email = Input.ReadText("New email: "),
								Password = Input.ReadPassword("New password: "),
								Role = ReadRole(),
								IsActive = Input.ReadYesNo("Is active")
							});
							Console.WriteLine("User updated.");
							break;
						case 5:
							_userService.DeleteUser(Input.ReadInt("User ID: "));
							Console.WriteLine("User deleted.");
							break;
						case 6:
							_userService.VerifyUser(Input.ReadText("Username: "), Input.ReadText("Verification code: "));
							Console.WriteLine("User verified.");
							break;
						case 7:
							PrintUser(_userService.GetUserByEmail(Input.ReadText("Email: ")));
							break;
						case 8:
							var activeUsers = _userService.GetAllActiveUsers();
							if (activeUsers.Count == 0)
							{
								Console.WriteLine("No active users found.");
							}
							foreach (var u in activeUsers)
							{
								PrintUser(u);
							}
							break;
						default:
							Console.WriteLine("No such menu option.");
							break;
					}
				}
				catch (Exception e)
				{
					Console.WriteLine("Error: " + e.Message);
				}
			}
		}

		private static UserRole ReadRole()
		{
			while (true)
			{
				int choice = Input.ReadInt("Role (1 = Admin, 2 = User): ");
				if (choice == 1)
				{
					return UserRole.Admin;
				}
				if (choice == 2)
				{
					return UserRole.User;
				}
				Console.WriteLine("Choose 1 or 2.");
			}
		}

		private static void PrintUser(UserDTO u)
		{
			Console.WriteLine($"#{u.Id} | {u.Username} | {u.Email} | {u.Role} | active: {u.IsActive} | verified: {u.IsVerified} | fines: {u.Fines:0.00}");
		}
	}
}
