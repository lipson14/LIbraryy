using LIbraryy.Application.Common;
using LIbraryy.Application.DTOs;
using LIbraryy.Application.Services.Interfaces;
using LIbraryy.Domain.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.Application.Services.Implementation
{
	public class UserService : IUserService
	{
		
		private readonly IUserRepository _userRepository;
		private readonly IBorrowRepository _borrowRepository;
		private readonly IEmailService _emailService;

		public UserService(IUserRepository userRepository, IBorrowRepository borrowRepository, IEmailService emailService)
		{
			_userRepository = userRepository;
			_borrowRepository = borrowRepository;
			_emailService = emailService;
		}

		public List<UserDTO> GetAllUsers()
		{
			return _userRepository.GetAllUsers().Select(ToDTO).ToList();
		}

		public UserDTO GetUserById(int userId)
		{
			return ToDTO(FindUser(userId));
		}

	
		public UserDTO GetUserByEmail(string email)
		{
			User? user = _userRepository.GetUserByEmail(email.Trim());
			if (user == null)
			{
				throw new Exception($"No user with email {email}.");
			}
			return ToDTO(user);
		}

		public List<UserDTO> GetAllActiveUsers()
		{
			return _userRepository.GetAllActiveUsers().Select(ToDTO).ToList();
		}

		public void AddUser(CreateUserDTO newUser)
		{
			CheckText(newUser.Username, "Username");
			CheckText(newUser.Email, "Email");
			CheckText(newUser.Password, "Password");

			if (newUser.Username.Length < 3 || newUser.Username.Contains(" "))
			{
				throw new Exception("Username: at least 3 characters, no spaces.");
			}
			CheckEmail(newUser.Email);
			CheckPassword(newUser.Password);
			CheckRole(newUser.Role);

			var users = _userRepository.GetAllUsers();
			if (users.Any(u => u.Username.Equals(newUser.Username, StringComparison.OrdinalIgnoreCase)))
			{
				throw new Exception("This username is already taken.");
			}
			if (_userRepository.GetUserByEmail(newUser.Email.Trim()) != null)
			{
				throw new Exception("This email is already used.");
			}

			string code = Random.Shared.Next(100000, 1000000).ToString();

			SendVerificationEmail(newUser.Email.Trim(), newUser.Username.Trim(), code);

			User user = new User
			{
				Username = newUser.Username.Trim(),
				Email = newUser.Email.Trim().ToLower(),
				Password = PasswordHasher.Hash(newUser.Password),
				Role = newUser.Role,
				IsActive = true,
				IsVerified = false,
				VerificationCode = code,
				Fines = 0
			};

			_userRepository.AddUser(user);
		}

		public void UpdateUser(int userId, UpdateUserDTO updatedUser)
		{
			User user = FindUser(userId);

			CheckText(updatedUser.Email, "Email");
			CheckText(updatedUser.Password, "Password");
			CheckEmail(updatedUser.Email);
			CheckPassword(updatedUser.Password);
			CheckRole(updatedUser.Role);

			User? sameEmail = _userRepository.GetUserByEmail(updatedUser.Email.Trim());
			if (sameEmail != null && sameEmail.Id != userId)
			{
				throw new Exception("This email is already used.");
			}

			user.Email = updatedUser.Email.Trim().ToLower();
			user.Password = PasswordHasher.Hash(updatedUser.Password);
			user.Role = updatedUser.Role;
			user.IsActive = updatedUser.IsActive;

			_userRepository.UpdateUser(user);
		}

		public void DeleteUser(int userId)
		{
			FindUser(userId);

			if (_borrowRepository.GetAllBorrows().Any(b => b.UserId == userId
				&& (b.Status == BorrowStatus.Pending || b.Status == BorrowStatus.Approved)))
			{
				throw new Exception("This user has pending or active borrows.");
			}

			_userRepository.DeleteUser(userId);
		}

		public UserDTO Login(string username, string password)
		{
			User? user = _userRepository.GetAllUsers()
				.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));

			if (user == null || !PasswordMatches(user, password))
			{
				throw new Exception("Wrong username or password.");
			}
			if (!user.IsVerified)
			{
				throw new Exception("Your account is not verified. Choose Verify in the main menu.");
			}
			if (!user.IsActive)
			{
				throw new Exception("Your account is deactivated.");
			}

			return ToDTO(user);
		}

		public void VerifyUser(string username, string code)
		{
			User? user = _userRepository.GetAllUsers()
				.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));

			if (user == null)
			{
				throw new Exception("User not found.");
			}

			if (user.IsVerified)
			{
				throw new Exception("The user is already verified.");
			}
			if (user.VerificationCode != code.Trim())
			{
				throw new Exception("Wrong verification code.");
			}

			user.IsVerified = true;
			user.VerificationCode = string.Empty;

			_userRepository.UpdateUser(user);
		}

		// Old plain-text passwords (from before hashing) still work once and are converted to a hash on a successful login
		private bool PasswordMatches(User user, string password)
		{
			if (PasswordHasher.IsHash(user.Password))
			{
				return PasswordHasher.Verify(password, user.Password);
			}

			if (user.Password != password)
			{
				return false;
			}

			user.Password = PasswordHasher.Hash(password);
			_userRepository.UpdateUser(user);
			return true;
		}

		private void SendVerificationEmail(string email, string username, string code)
		{
			string body = $"""
				<body style="margin:0;padding:40px 10px;background:#101018;font-family:Arial,sans-serif;">
				  <table align="center" width="100%" cellpadding="0" cellspacing="0"
				         style="max-width:500px;background:#1c1c29;border-radius:12px;overflow:hidden;text-align:center;">
				    <tr><td style="background:#1f6f5c;padding:30px;color:#ffffff;">
				      <h1 style="margin:0;font-size:28px;">📚 LIBRARY</h1>
				    </td></tr>
				    <tr><td style="padding:35px 30px;color:#b8b8c7;font-size:15px;line-height:1.6;">
				      <h2 style="color:#ffffff;margin-top:0;">Welcome, {System.Net.WebUtility.HtmlEncode(username)}!</h2>
				      <p>To complete your registration, use the verification code below.</p>
				      <div style="background:#292938;border:2px dashed #3ecfa8;border-radius:10px;padding:20px;margin:30px 0;">
				        <p style="margin:0 0 10px;font-size:13px;">YOUR VERIFICATION CODE</p>
				        <h1 style="margin:0;color:#3ecfa8;font-size:32px;letter-spacing:10px;">{code}</h1>
				      </div>
				      <p style="font-size:13px;">Choose Verify in the main menu and enter this code.<br>
				      If you did not create an account, you can ignore this email.</p>
				    </td></tr>
				  </table>
				</body>
				""";

			try
			{
				_emailService.SendEmail(email, "Library - verify your account", body);
			}
			catch (Exception e)
			{
				throw new Exception("Could not send the verification e-mail: " + e.Message);
			}
		}

		private User FindUser(int userId)
		{
			User? user = _userRepository.GetUserById(userId);
			if (user == null)
			{
				throw new Exception($"User {userId} not found.");
			}
			return user;
		}

		private static void CheckEmail(string email)
		{
			if (!email.Contains("@") || !email.Contains("."))
			{
				throw new Exception("Email is not valid.");
			}
		}

		private static void CheckPassword(string password)
		{
			if (password.Length < 6 || password.Length > 50)
			{
				throw new Exception("Password must be 6-50 characters.");
			}
		}

		private static void CheckRole(UserRole role)
		{
			if (!Enum.IsDefined(role))
			{
				throw new Exception("Role must be Admin or User.");
			}
		}

		
		private static void CheckText(string? value, string field)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new Exception($"{field} cannot be empty.");
			}
			if (value.Contains("|"))
			{
				throw new Exception($"{field} cannot contain the pipe character.");
			}
		}

		private static UserDTO ToDTO(User user)
		{
			return new UserDTO
			{
				Id = user.Id,
				Username = user.Username,
				Email = user.Email,
				Role = user.Role,
				IsActive = user.IsActive,
				IsVerified = user.IsVerified,
				Fines = user.Fines
			};
		}
	}
}
