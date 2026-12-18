using System.Net;
using System.Net.Sockets;

namespace LIbraryy.Infrastructure.Repositories
{
	public class LogRepository
	{
		private readonly string _path = "C:\\Users\\acer 59\\Desktop\\LIbraryy\\LIbraryy.Infrastructure\\Data\\logs.txt";

		public void Log(string message)
		{
			// a logging problem must not break register or login
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
				File.AppendAllText(_path, $"{DateTime.Now} - {GetLocalIpAddress()} - {message}{Environment.NewLine}");
			}
			catch (Exception e)
			{
				Console.WriteLine("Could not write the log: " + e.Message);
			}
		}

		private static string GetLocalIpAddress()
		{
			var host = Dns.GetHostEntry(Dns.GetHostName());
			var ip = host.AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
			return ip?.ToString() ?? "unknown network";
		}
	}
}
