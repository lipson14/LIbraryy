using System.Globalization;
using LIbraryy.Domain.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly string _path = "C:\\Users\\acer 59\\Desktop\\LIbraryy\\LIbraryy.Infrastructure\\Data\\User.txt";


		public List<User> GetAllUsers()
		{
			var users = new List<User>();

			if (!File.Exists(_path))
			{
				return users;
			}

			foreach (var item in File.ReadAllLines(_path))
			{
				if (string.IsNullOrWhiteSpace(item))
				{
					continue;
				}

				try
				{
					var parts = item.Split('|');

					User user = new User();
					user.Id = int.Parse(parts[0]);
					user.Username = parts[1];
					user.Email = parts[2];
					user.Password = parts[3];
					user.Role = Enum.Parse<UserRole>(parts[4], true);
					user.IsActive = bool.Parse(parts[5]);
					user.IsVerified = bool.Parse(parts[6]);
					user.VerificationCode = parts[7];
					user.Fines = decimal.Parse(parts[8], CultureInfo.InvariantCulture);

					users.Add(user);
				}
				catch (Exception e) when (e is FormatException || e is IndexOutOfRangeException || e is ArgumentException)
				{
					Console.WriteLine($"Skipped invalid line in User.txt: {item}");
				}
			}

			return users;
		}

		public User? GetUserById(int userId)
		{
			return GetAllUsers().FirstOrDefault(u => u.Id == userId);
		}

		public User? GetUserByEmail(string email)
		{
			return GetAllUsers().FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
		}

		public List<User> GetAllActiveUsers()
		{
			return GetAllUsers().Where(u => u.IsActive).ToList();
		}

		public void AddUser(User user)
		{
			var users = GetAllUsers();
			user.Id = users.Count == 0 ? 1001 : users.Max(u => u.Id) + 1;

			users.Add(user);
			SaveAll(users);
		}

		public void UpdateUser(User updatedUser)
		{
			var users = GetAllUsers();
			var userToUpdate = users.FirstOrDefault(u => u.Id == updatedUser.Id);
			if (userToUpdate != null)
			{
				userToUpdate.Username = updatedUser.Username;
				userToUpdate.Email = updatedUser.Email;
				userToUpdate.Password = updatedUser.Password;
				userToUpdate.Role = updatedUser.Role;
				userToUpdate.IsActive = updatedUser.IsActive;
				userToUpdate.IsVerified = updatedUser.IsVerified;
				userToUpdate.VerificationCode = updatedUser.VerificationCode;
				userToUpdate.Fines = updatedUser.Fines;
				SaveAll(users);
			}
		}

		public void DeleteUser(int userId)
		{
			var users = GetAllUsers();
			var userToDelete = users.FirstOrDefault(u => u.Id == userId);
			if (userToDelete != null)
			{
				users.Remove(userToDelete);
				SaveAll(users);
			}
		}

		private void SaveAll(List<User> users)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
			File.WriteAllLines(_path, users.Select(u => u.ToString()!));
		}
	}
}
