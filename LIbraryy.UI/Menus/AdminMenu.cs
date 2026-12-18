using LIbraryy.Application.DTOs;

namespace LIbraryy.UI.Menus
{
	public class AdminMenu
	{
		private readonly BookMenu _bookMenu;
		private readonly UserMenu _userMenu;
		private readonly BorrowMenu _borrowMenu;

		public AdminMenu(BookMenu bookMenu, UserMenu userMenu, BorrowMenu borrowMenu)
		{
			_bookMenu = bookMenu;
			_userMenu = userMenu;
			_borrowMenu = borrowMenu;
		}

		public void Show(UserDTO admin)
		{
			while (true)
			{
				Console.WriteLine($"\n===== ADMIN MENU ({admin.Username}) =====");
				Console.WriteLine("1. Books");
				Console.WriteLine("2. Users");
				Console.WriteLine("3. Borrows");
				Console.WriteLine("0. Logout");

				int choice = Input.ReadInt("Choose: ");
				if (choice == 0)
				{
					return;
				}
				else if (choice == 1)
				{
					_bookMenu.Show();
				}
				else if (choice == 2)
				{
					_userMenu.Show();
				}
				else if (choice == 3)
				{
					_borrowMenu.Show();
				}
				else
				{
					Console.WriteLine("No such menu option.");
				}
			}
		}
	}
}
