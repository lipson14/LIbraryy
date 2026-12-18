using LIbraryy.Application.DTOs;
using LIbraryy.Application.Services.Interfaces;
using LIbraryy.Domain.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.Application.Services.Implementation
{
	public class BorrowService : IBorrowService
	{
		
		private readonly IBorrowRepository _borrowRepository;
		private readonly IBookRepository _bookRepository;
		private readonly IUserRepository _userRepository;

		public BorrowService(IBorrowRepository borrowRepository, IBookRepository bookRepository, IUserRepository userRepository)
		{
			_borrowRepository = borrowRepository;
			_bookRepository = bookRepository;
			_userRepository = userRepository;
		}

		public List<BorrowDTO> GetAllBorrows()
		{
			return _borrowRepository.GetAllBorrows().Select(ToDTO).ToList();
		}

		public BorrowDTO GetBorrowById(string borrowId)
		{
			return ToDTO(FindBorrow(borrowId));
		}

		public List<BorrowDTO> GetBorrowsByUserId(int userId)
		{
			return _borrowRepository.GetAllBorrows().Where(b => b.UserId == userId).Select(ToDTO).ToList();
		}

		
		public void AddBorrow(CreateBorrowDTO newBorrow)
		{
			User? user = _userRepository.GetUserById(newBorrow.UserId);
			if (user == null)
			{
				throw new Exception($"User {newBorrow.UserId} not found.");
			}
			if (!user.IsActive)
			{
				throw new Exception("The user is not active.");
			}
			if (!user.IsVerified)
			{
				throw new Exception("The user is not verified.");
			}
			if (user.Fines > 0)
			{
				throw new Exception("The user has unpaid fines.");
			}

			Book? book = _bookRepository.GetBookByIsbn(newBorrow.Isbn);
			if (book == null)
			{
				throw new Exception($"Book {newBorrow.Isbn} not found.");
			}
			if (book.Quantity <= 0)
			{
				throw new Exception("No copies available.");
			}
			if (newBorrow.Days < 1 || newBorrow.Days > 30)
			{
				throw new Exception("Days must be from 1 to 30.");
			}

			var borrows = _borrowRepository.GetAllBorrows();
			if (borrows.Any(b => b.UserId == user.Id && b.Isbn == book.Isbn
				&& (b.Status == BorrowStatus.Pending || b.Status == BorrowStatus.Approved)))
			{
				throw new Exception("The user already has this book (or a pending request for it).");
			}

			BorrowRecord borrow = new BorrowRecord
			{
				UserId = user.Id,
				Isbn = book.Isbn,
				ReturnDate = DateTime.Today.AddDays(newBorrow.Days),
				Status = BorrowStatus.Pending
			};

			_borrowRepository.AddBorrow(borrow);
		}

		public void UpdateBorrow(string borrowId, UpdateBorrowDTO updatedBorrow)
		{
			BorrowRecord borrow = FindBorrow(borrowId);
			Book? book = _bookRepository.GetBookByIsbn(borrow.Isbn);
			if (book == null)
			{
				throw new Exception($"Book {borrow.Isbn} not found.");
			}

			if (borrow.Status == BorrowStatus.Pending && updatedBorrow.Status == BorrowStatus.Approved)
			{
				if (book.Quantity <= 0)
				{
					throw new Exception("No copies left. Reject this request instead.");
				}
				book.Quantity -= 1;
				_bookRepository.UpdateBook(book);
			}
			else if (borrow.Status == BorrowStatus.Approved && updatedBorrow.Status == BorrowStatus.Returned)
			{
				book.Quantity += 1;
				_bookRepository.UpdateBook(book);
			}
			else if (borrow.Status == BorrowStatus.Pending && updatedBorrow.Status == BorrowStatus.Rejected)
			{
				
			}
			else
			{
				throw new Exception($"Cannot change status from {borrow.Status} to {updatedBorrow.Status}.");
			}

			borrow.Status = updatedBorrow.Status;
			_borrowRepository.UpdateBorrow(borrow);
		}

		public void DeleteBorrow(string borrowId)
		{
			BorrowRecord borrow = FindBorrow(borrowId);

			if (borrow.Status == BorrowStatus.Approved)
			{
				throw new Exception("Return the book first.");
			}

			_borrowRepository.DeleteBorrow(borrowId);
		}

		private BorrowRecord FindBorrow(string borrowId)
		{
			BorrowRecord? borrow = _borrowRepository.GetBorrowById(borrowId);
			if (borrow == null)
			{
				throw new Exception($"Borrow {borrowId} not found.");
			}
			return borrow;
		}

		private static BorrowDTO ToDTO(BorrowRecord borrow)
		{
			return new BorrowDTO
			{
				BorrowId = borrow.BorrowId,
				UserId = borrow.UserId,
				Isbn = borrow.Isbn,
				ReturnDate = borrow.ReturnDate,
				Status = borrow.Status.ToString()
			};
		}
	}
}
