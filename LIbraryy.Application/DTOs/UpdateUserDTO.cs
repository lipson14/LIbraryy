using LIbraryy.Domain.Models;

namespace LIbraryy.Application.DTOs
{
	public class UpdateUserDTO
	{
		public string Email { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public UserRole Role { get; set; }
		public bool IsActive { get; set; }
	}
}
