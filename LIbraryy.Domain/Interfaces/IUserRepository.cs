using LIbraryy.Domain.Models;

namespace LIbraryy.Domain.Interfaces
{
	public interface IUserRepository
	{
		List<User> GetAllUsers();
		User? GetUserById(int userId);
		User? GetUserByEmail(string email);
		List<User> GetAllActiveUsers();
		void AddUser(User user);
		void UpdateUser(User updatedUser);
		void DeleteUser(int userId);
	}
}
