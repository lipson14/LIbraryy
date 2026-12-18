namespace LIbraryy.Application.Common
{
	public static class PasswordHasher
	{
		public static string Hash(string password)
		{
			return BCrypt.Net.BCrypt.HashPassword(password);
		}

		// BCrypt hashes look like $2a$11$... and are always 60 characters long
		public static bool IsHash(string value)
		{
			return value.Length == 60 && value.StartsWith("$2");
		}

		public static bool Verify(string password, string hash)
		{
			try
			{
				return BCrypt.Net.BCrypt.Verify(password, hash);
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
