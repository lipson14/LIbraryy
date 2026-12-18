namespace LIbraryy.Domain.Models
{
	public class BorrowRecord
	{
		private string _borrowId = string.Empty;
		private int _userId;
		private string _isbn = string.Empty;
		private DateTime _returnDate;
		private BorrowStatus _status;

		public string BorrowId
		{
			get { return _borrowId; }
			set { _borrowId = value; }
		}

		public int UserId
		{
			get { return _userId; }
			set { _userId = value; }
		}

		public string Isbn
		{
			get { return _isbn; }
			set { _isbn = value; }
		}

		public DateTime ReturnDate
		{
			get { return _returnDate; }
			set { _returnDate = value; }
		}

		public BorrowStatus Status
		{
			get { return _status; }
			set { _status = value; }
		}

		public override string? ToString()
		{
			return $"{BorrowId}|{UserId}|{Isbn}|{ReturnDate:yyyy-MM-dd}|{Status}";
		}
	}
}
