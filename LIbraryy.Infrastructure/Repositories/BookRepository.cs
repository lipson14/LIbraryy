using LIbraryy.Domain.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.Infrastructure.Repositories
{
	public class BookRepository : IBookRepository
	{
		private readonly string _path = "C:\\Users\\acer 59\\Desktop\\LIbraryy\\LIbraryy.Infrastructure\\Data\\Book.txt";

	
		public List<Book> GetAllBooks()
		{
			var books = new List<Book>();

			if (!File.Exists(_path))
			{
				return books;
			}

			foreach (var item in File.ReadAllLines(_path))
			{
				if (string.IsNullOrWhiteSpace(item))
				{
					continue;
				}

				try
				{
					var parts = item.Split('|');

					Book book = new Book
					{
						Isbn = parts[0],
						Title = parts[1],
						Author = parts[2],
						Quantity = int.Parse(parts[3])
					};

					books.Add(book);
				}
				catch (Exception e) when (e is FormatException || e is IndexOutOfRangeException || e is ArgumentException)
				{
					Console.WriteLine($"Skipped invalid line in Book.txt: {item}");
				}
			}

			return books;
		}

		public Book? GetBookByIsbn(string isbn)
		{
			return GetAllBooks().FirstOrDefault(b => b.Isbn.Equals(isbn, StringComparison.OrdinalIgnoreCase));
		}

		public void AddBook(Book book)
		{
			var books = GetAllBooks();
			books.Add(book);
			SaveAll(books);
		}

		public void UpdateBook(Book updatedBook)
		{
			var books = GetAllBooks();
			var bookToUpdate = books.FirstOrDefault(b => b.Isbn == updatedBook.Isbn);
			if (bookToUpdate != null)
			{
				bookToUpdate.Title = updatedBook.Title;
				bookToUpdate.Author = updatedBook.Author;
				bookToUpdate.Quantity = updatedBook.Quantity;
				SaveAll(books);
			}
		}

		public void DeleteBook(string isbn)
		{
			var books = GetAllBooks();
			var bookToDelete = books.FirstOrDefault(b => b.Isbn == isbn);
			if (bookToDelete != null)
			{
				books.Remove(bookToDelete);
				SaveAll(books);
			}
		}

		private void SaveAll(List<Book> books)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
			File.WriteAllLines(_path, books.Select(b => b.ToString()!));
		}
	}
}
