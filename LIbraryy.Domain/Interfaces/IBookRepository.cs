using LIbraryy.Domain.Models;

namespace LIbraryy.Domain.Interfaces
{
	public interface IBookRepository
	{
		List<Book> GetAllBooks();
		Book? GetBookByIsbn(string isbn);
		void AddBook(Book book);
		void UpdateBook(Book updatedBook);
		void DeleteBook(string isbn);
	}
}
