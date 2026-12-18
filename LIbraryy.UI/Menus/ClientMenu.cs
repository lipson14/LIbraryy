using LIbraryy.Application.DTOs;
using LIbraryy.Application.Services.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.UI.Menus
{
	public class ClientMenu
	{
		private readonly IBookService _bookService;
		private readonly IBorrowService _borrowService;

		public ClientMenu(IBookService bookService, IBorrowService borrowService)
		{
			_bookService = bookService;
			_borrowService = borrowService;
		}

		public void Show(UserDTO user)
		{
			while (true)
			{
				Console.WriteLine($"\n===== USER MENU ({user.Username}) =====");
				Console.WriteLine("1. Browse catalog");
				Console.WriteLine("2. Search books");
				Console.WriteLine("3. Request a book");
				Console.WriteLine("4. My borrows");
				Console.WriteLine("5. Return a book");
				Console.WriteLine("0. Logout");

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
							PrintBooks(_bookService.GetAllBooks());
							break;
						case 2:
							PrintBooks(_bookService.SearchBooks(Input.ReadText("Title or author: ")));
							break;
						case 3:
							_borrowService.AddBorrow(new CreateBorrowDTO
							{
								UserId = user.Id,
								Isbn = Input.ReadText("ISBN: "),
								Days = Input.ReadInt("Days (1-30): ")
							});
							Console.WriteLine("Request sent. Status: Pending, wait for the admin to approve it.");
							break;
						case 4:
							PrintBorrows(_borrowService.GetBorrowsByUserId(user.Id));
							break;
						case 5:
							ReturnBook(user);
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

		private void ReturnBook(UserDTO user)
		{
			var borrows = _borrowService.GetBorrowsByUserId(user.Id);
			PrintBorrows(borrows);

			string id = Input.ReadText("Borrow ID to return: ");
			if (!borrows.Any(b => b.BorrowId.Equals(id, StringComparison.OrdinalIgnoreCase)))
			{
				throw new Exception("This is not your borrow.");
			}

			_borrowService.UpdateBorrow(id, new UpdateBorrowDTO { Status = BorrowStatus.Returned });
			Console.WriteLine("Book returned. Thank you!");
		}

		private static void PrintBooks(List<BookDTO> books)
		{
			if (books.Count == 0)
			{
				Console.WriteLine("No books found.");
			}
			foreach (var b in books)
			{
				Console.WriteLine($"{b.Isbn} | {b.Title} | {b.Author} | qty: {b.Quantity}");
			}
		}

		private static void PrintBorrows(List<BorrowDTO> borrows)
		{
			if (borrows.Count == 0)
			{
				Console.WriteLine("You have no borrows.");
			}
			foreach (var b in borrows)
			{
				Console.WriteLine($"{b.BorrowId} | {b.Isbn} | return by {b.ReturnDate:yyyy-MM-dd} | {b.Status}");
			}
		}
	}
}
