using LIbraryy.Application.DTOs;

namespace LIbraryy.Application.Services.Interfaces
{
	public interface IUserService
	{
		List<UserDTO> GetAllUsers();
		UserDTO GetUserById(int userId);
		UserDTO GetUserByEmail(string email);
		List<UserDTO> GetAllActiveUsers();
		void AddUser(CreateUserDTO newUser);
		void UpdateUser(int userId, UpdateUserDTO updatedUser);
		void DeleteUser(int userId);
		void VerifyUser(string username, string code);
		UserDTO Login(string username, string password);
	}
}
