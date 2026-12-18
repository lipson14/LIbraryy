namespace LIbraryy.Application.DTOs
{
	public class CreateBorrowDTO
	{
		public int UserId { get; set; }
		public string Isbn { get; set; } = string.Empty;
		public int Days { get; set; }
	}
}
