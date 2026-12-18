using LIbraryy.Application.Services.Implementation;
using LIbraryy.Application.Services.Interfaces;
using LIbraryy.Domain.Interfaces;
using LIbraryy.Infrastructure.Repositories;
using LIbraryy.UI.Menus;
using Microsoft.Extensions.Configuration;

namespace LIbraryy.UI
{
	internal class Program
	{
		static void Main(string[] args)
		{
			IConfiguration configuration = new ConfigurationBuilder()
				.SetBasePath(AppContext.BaseDirectory)
				.AddJsonFile("appsettings.json", optional: true)
				.Build();
			LogRepository logRepository = new LogRepository();

			IUserRepository userRepository = new UserRepository();
			IBookRepository bookRepository = new BookRepository();
			IBorrowRepository borrowRepository = new BorrowRepository();

			IEmailService emailService = new EmailService(configuration);
			IUserService userService = new UserService(userRepository, borrowRepository, emailService);
			IBookService bookService = new BookService(bookRepository, borrowRepository);
			IBorrowService borrowService = new BorrowService(borrowRepository, bookRepository, userRepository);

			AdminMenu adminMenu = new AdminMenu(
				new BookMenu(bookService),
				new UserMenu(userService),
				new BorrowMenu(borrowService));
			ClientMenu clientMenu = new ClientMenu(bookService, borrowService);

			MainMenu mainMenu = new MainMenu(userService, adminMenu, clientMenu, logRepository, configuration);
			mainMenu.Show();
		}
	}
}
