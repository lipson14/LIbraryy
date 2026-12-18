using System.Net;
using System.Net.Mail;
using LIbraryy.Application.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace LIbraryy.Application.Services.Implementation
{
	public class EmailService : IEmailService
	{
		private readonly IConfiguration _configuration;

		public EmailService(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		public void SendEmail(string to, string subject, string body)
		{
			string? sender = _configuration["smtpEmail"];
			string? password = _configuration["smtpPassword"];
			if (string.IsNullOrWhiteSpace(sender) || string.IsNullOrWhiteSpace(password))
			{
				throw new Exception("Set smtpEmail and smtpPassword in appsettings.json.");
			}

			using SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
			client.UseDefaultCredentials = false;
			client.Credentials = new NetworkCredential(sender, password);
			client.EnableSsl = true;
			client.Timeout = 15000;

			using MailMessage mailMessage = new MailMessage();
			mailMessage.From = new MailAddress(sender);
			mailMessage.To.Add(to);
			mailMessage.Subject = subject;
			mailMessage.Body = body;
			mailMessage.IsBodyHtml = true;

			client.Send(mailMessage);
		}
	}
}
