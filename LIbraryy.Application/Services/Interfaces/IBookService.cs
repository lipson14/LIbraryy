using LIbraryy.Application.DTOs;

namespace LIbraryy.Application.Services.Interfaces
{
	public interface IBookService
	{
		List<BookDTO> GetAllBooks();
		BookDTO GetBookByIsbn(string isbn);
		List<BookDTO> SearchBooks(string text);
		void AddBook(CreateBookDTO newBook);
		void UpdateBook(string isbn, UpdateBookDTO updatedBook);
		void DeleteBook(string isbn);
	}
}
