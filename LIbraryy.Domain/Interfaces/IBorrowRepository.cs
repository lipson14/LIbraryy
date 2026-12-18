using LIbraryy.Domain.Models;

namespace LIbraryy.Domain.Interfaces
{
	public interface IBorrowRepository
	{
		List<BorrowRecord> GetAllBorrows();
		BorrowRecord? GetBorrowById(string borrowId);
		void AddBorrow(BorrowRecord borrow);
		void UpdateBorrow(BorrowRecord updatedBorrow);
		void DeleteBorrow(string borrowId);
	}
}
