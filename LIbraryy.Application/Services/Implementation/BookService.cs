using LIbraryy.Application.DTOs;
using LIbraryy.Application.Services.Interfaces;
using LIbraryy.Domain.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.Application.Services.Implementation
{
	public class BookService : IBookService
	{
		
		private readonly IBookRepository _bookRepository;
		private readonly IBorrowRepository _borrowRepository;

		public BookService(IBookRepository bookRepository, IBorrowRepository borrowRepository)
		{
			_bookRepository = bookRepository;
			_borrowRepository = borrowRepository;
		}

		public List<BookDTO> GetAllBooks()
		{
			return _bookRepository.GetAllBooks().Select(ToDTO).ToList();
		}

		public BookDTO GetBookByIsbn(string isbn)
		{
			return ToDTO(FindBook(isbn));
		}

		public List<BookDTO> SearchBooks(string text)
		{
			return _bookRepository.GetAllBooks()
				.Where(b => b.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
						 || b.Author.Contains(text, StringComparison.OrdinalIgnoreCase))
				.Select(ToDTO)
				.ToList();
		}

		public void AddBook(CreateBookDTO newBook)
		{
			CheckText(newBook.Isbn, "ISBN");
			CheckText(newBook.Title, "Title");
			CheckText(newBook.Author, "Author");

			if (newBook.Quantity < 0)
			{
				throw new Exception("Quantity must be a positive whole number.");
			}
			if (_bookRepository.GetBookByIsbn(newBook.Isbn.Trim()) != null)
			{
				throw new Exception("A book with this ISBN already exists.");
			}

			Book book = new Book
			{
				Isbn = newBook.Isbn.Trim(),
				Title = newBook.Title.Trim(),
				Author = newBook.Author.Trim(),
				Quantity = newBook.Quantity
			};

			_bookRepository.AddBook(book);
		}

		public void UpdateBook(string isbn, UpdateBookDTO updatedBook)
		{
			Book book = FindBook(isbn);

			CheckText(updatedBook.Title, "Title");
			CheckText(updatedBook.Author, "Author");
			if (updatedBook.Quantity < 0)
			{
				throw new Exception("Quantity cannot be negative.");
			}

			book.Title = updatedBook.Title.Trim();
			book.Author = updatedBook.Author.Trim();
			book.Quantity = updatedBook.Quantity;

			_bookRepository.UpdateBook(book);
		}

		public void DeleteBook(string isbn)
		{
			Book book = FindBook(isbn);

			if (_borrowRepository.GetAllBorrows().Any(b => b.Isbn == book.Isbn
				&& (b.Status == BorrowStatus.Pending || b.Status == BorrowStatus.Approved)))
			{
				throw new Exception("This book has pending or active borrows.");
			}

			_bookRepository.DeleteBook(book.Isbn);
		}

		private Book FindBook(string isbn)
		{
			Book? book = _bookRepository.GetBookByIsbn(isbn);
			if (book == null)
			{
				throw new Exception($"Book {isbn} not found.");
			}
			return book;
		}

		private static void CheckText(string? value, string field)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new Exception($"{field} cannot be empty.");
			}
			if (value.Contains('|'))
			{
				throw new Exception($"{field} cannot contain '|'.");
			}
		}

		private static BookDTO ToDTO(Book book)
		{
			return new BookDTO { Isbn = book.Isbn, Title = book.Title, Author = book.Author, Quantity = book.Quantity };
		}
	}
}
