using LIbraryy.Application.DTOs;
using LIbraryy.Application.Services.Interfaces;

namespace LIbraryy.UI.Menus
{
	public class BookMenu
	{
		private readonly IBookService _bookService;

		public BookMenu(IBookService bookService)
		{
			_bookService = bookService;
		}

		public void Show()
		{
			while (true)
			{
				Console.WriteLine("\n--- BOOKS ---");
				Console.WriteLine("1. List all");
				Console.WriteLine("2. Get by ISBN");
				Console.WriteLine("3. Search (title / author)");
				Console.WriteLine("4. Add");
				Console.WriteLine("5. Update");
				Console.WriteLine("6. Delete");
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
							PrintBooks(_bookService.GetAllBooks());
							break;
						case 2:
							PrintBook(_bookService.GetBookByIsbn(Input.ReadText("ISBN: ")));
							break;
						case 3:
							PrintBooks(_bookService.SearchBooks(Input.ReadText("Text: ")));
							break;
						case 4:
							_bookService.AddBook(new CreateBookDTO
							{
								Isbn = Input.ReadText("ISBN: "),
								Title = Input.ReadText("Title: "),
								Author = Input.ReadText("Author: "),
								Quantity = Input.ReadInt("Quantity: ")
							});
							Console.WriteLine("Book added.");
							break;
						case 5:
							string isbn = Input.ReadText("ISBN: ");
							PrintBook(_bookService.GetBookByIsbn(isbn));
							_bookService.UpdateBook(isbn, new UpdateBookDTO
							{
								Title = Input.ReadText("New title: "),
								Author = Input.ReadText("New author: "),
								Quantity = Input.ReadInt("New quantity: ")
							});
							Console.WriteLine("Book updated.");
							break;
						case 6:
							_bookService.DeleteBook(Input.ReadText("ISBN: "));
							Console.WriteLine("Book deleted.");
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

		private static void PrintBooks(List<BookDTO> books)
		{
			if (books.Count == 0)
			{
				Console.WriteLine("No books found.");
			}
			foreach (var b in books)
			{
				PrintBook(b);
			}
		}

		private static void PrintBook(BookDTO b)
		{
			Console.WriteLine($"{b.Isbn} | {b.Title} | {b.Author} | qty: {b.Quantity}");
		}
	}
}
