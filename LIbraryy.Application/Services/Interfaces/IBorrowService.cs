using LIbraryy.Application.DTOs;

namespace LIbraryy.Application.Services.Interfaces
{
	public interface IBorrowService
	{
		List<BorrowDTO> GetAllBorrows();
		BorrowDTO GetBorrowById(string borrowId);
		List<BorrowDTO> GetBorrowsByUserId(int userId);
		void AddBorrow(CreateBorrowDTO newBorrow);
		void UpdateBorrow(string borrowId, UpdateBorrowDTO updatedBorrow);
		void DeleteBorrow(string borrowId);
	}
}
