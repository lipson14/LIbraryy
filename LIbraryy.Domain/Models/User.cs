using System.Globalization;

namespace LIbraryy.Domain.Models
{
	public class User
	{
		private int _id;
		private string _username = string.Empty;
		private string _email = string.Empty;
		private string _password = string.Empty;
		private UserRole _role = UserRole.User;
		private bool _isActive;
		private bool _isVerified;
		private string _verificationCode = string.Empty;
		private decimal _fines;

		public int Id
		{
			get { return _id; }
			set { _id = value; }
		}

		public string Username
		{
			get { return _username; }
			set { _username = value; }
		}

		public string Email
		{
			get { return _email; }
			set { _email = value; }
		}

		public string Password
		{
			get { return _password; }
			set { _password = value; }
		}

		public UserRole Role
		{
			get { return _role; }
			set { _role = value; }
		}

		public bool IsActive
		{
			get { return _isActive; }
			set { _isActive = value; }
		}

		public bool IsVerified
		{
			get { return _isVerified; }
			set { _isVerified = value; }
		}

		public string VerificationCode
		{
			get { return _verificationCode; }
			set { _verificationCode = value; }
		}

		public decimal Fines
		{
			get { return _fines; }
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Fines cannot be negative.");
				}
				_fines = value;
			}
		}

		public override string? ToString()
		{
			return $"{Id}|{Username}|{Email}|{Password}|{Role}|{IsActive}|{IsVerified}|{VerificationCode}|{Fines.ToString("0.00", CultureInfo.InvariantCulture)}";
		}
	}
}
