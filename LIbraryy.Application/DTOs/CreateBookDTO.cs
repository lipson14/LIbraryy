namespace LIbraryy.Application.DTOs
{
	public class CreateBookDTO
	{
		public string Isbn { get; set; } = string.Empty;
		public string Title { get; set; } = string.Empty;
		public string Author { get; set; } = string.Empty;
		public int Quantity { get; set; }
	}
}
