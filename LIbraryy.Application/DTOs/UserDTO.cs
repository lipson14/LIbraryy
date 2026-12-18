using LIbraryy.Domain.Models;

namespace LIbraryy.Application.DTOs
{
	public class UserDTO
	{
		public int Id { get; set; }
		public string Username { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public UserRole Role { get; set; }
		public bool IsActive { get; set; }
		public bool IsVerified { get; set; }
		public decimal Fines { get; set; }
	}
}
