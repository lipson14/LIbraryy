using LIbraryy.Application.DTOs;
using LIbraryy.Application.Services.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.UI.Menus
{
	public class BorrowMenu
	{
		private readonly IBorrowService _borrowService;

		public BorrowMenu(IBorrowService borrowService)
		{
			_borrowService = borrowService;
		}

		public void Show()
		{
			while (true)
			{
				Console.WriteLine("\n--- BORROWS ---");
				Console.WriteLine("1. List all");
				Console.WriteLine("2. Get by ID");
				Console.WriteLine("3. Add request (Pending)");
				Console.WriteLine("4. Change status (approve / reject / return)");
				Console.WriteLine("5. Delete");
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
							var borrows = _borrowService.GetAllBorrows();
							if (borrows.Count == 0)
							{
								Console.WriteLine("No borrows found.");
							}
							foreach (var b in borrows)
							{
								PrintBorrow(b);
							}
							break;
						case 2:
							PrintBorrow(_borrowService.GetBorrowById(Input.ReadText("Borrow ID: ")));
							break;
						case 3:
							_borrowService.AddBorrow(new CreateBorrowDTO
							{
								UserId = Input.ReadInt("User ID: "),
								Isbn = Input.ReadText("ISBN: "),
								Days = Input.ReadInt("Days (1-30): ")
							});
							Console.WriteLine("Request added with status Pending.");
							break;
						case 4:
							string id = Input.ReadText("Borrow ID: ");
							PrintBorrow(_borrowService.GetBorrowById(id));
							int action = Input.ReadInt("1 = Approve, 2 = Reject, 3 = Return: ");
							BorrowStatus status = action == 1 ? BorrowStatus.Approved
												: action == 2 ? BorrowStatus.Rejected
												: action == 3 ? BorrowStatus.Returned
												: throw new Exception("No such option.");
							_borrowService.UpdateBorrow(id, new UpdateBorrowDTO { Status = status });
							Console.WriteLine("Status changed.");
							break;
						case 5:
							_borrowService.DeleteBorrow(Input.ReadText("Borrow ID: "));
							Console.WriteLine("Borrow deleted.");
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

		private static void PrintBorrow(BorrowDTO b)
		{
			Console.WriteLine($"{b.BorrowId} | user {b.UserId} | {b.Isbn} | return by {b.ReturnDate:yyyy-MM-dd} | {b.Status}");
		}
	}
}
