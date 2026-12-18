namespace LIbraryy.Application.DTOs
{
	public class BorrowDTO
	{
		public string BorrowId { get; set; } = string.Empty;
		public int UserId { get; set; }
		public string Isbn { get; set; } = string.Empty;
		public DateTime ReturnDate { get; set; }
		public string Status { get; set; } = string.Empty;
	}
}
