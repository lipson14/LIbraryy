using System.Globalization;
using LIbraryy.Domain.Interfaces;
using LIbraryy.Domain.Models;

namespace LIbraryy.Infrastructure.Repositories
{
	public class BorrowRepository : IBorrowRepository
	{
		private readonly string _path = "C:\\Users\\acer 59\\Desktop\\LIbraryy\\LIbraryy.Infrastructure\\Data\\Borrow.txt";

		public List<BorrowRecord> GetAllBorrows()
		{
			var borrows = new List<BorrowRecord>();

			if (!File.Exists(_path))
			{
				return borrows;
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

					BorrowRecord borrow = new BorrowRecord
					{
						BorrowId = parts[0],
						UserId = int.Parse(parts[1]),
						Isbn = parts[2],
						ReturnDate = DateTime.ParseExact(parts[3], "yyyy-MM-dd", CultureInfo.InvariantCulture),
						Status = Enum.Parse<BorrowStatus>(parts[4], true)
					};

					borrows.Add(borrow);
				}
				catch (Exception e) when (e is FormatException || e is IndexOutOfRangeException || e is ArgumentException)
				{
					Console.WriteLine($"Skipped invalid line in Borrow.txt: {item}");
				}
			}

			return borrows;
		}

		public BorrowRecord? GetBorrowById(string borrowId)
		{
			return GetAllBorrows().FirstOrDefault(b => b.BorrowId.Equals(borrowId, StringComparison.OrdinalIgnoreCase));
		}

		public void AddBorrow(BorrowRecord borrow)
		{
			var borrows = GetAllBorrows();

			int max = 200;
			foreach (var b in borrows)
			{
				if (b.BorrowId.Length > 1 && int.TryParse(b.BorrowId.Substring(1), out int number) && number > max)
				{
					max = number;
				}
			}
			borrow.BorrowId = "B" + (max + 1);

			borrows.Add(borrow);
			SaveAll(borrows);
		}

		public void UpdateBorrow(BorrowRecord updatedBorrow)
		{
			var borrows = GetAllBorrows();
			var borrowToUpdate = borrows.FirstOrDefault(b => b.BorrowId == updatedBorrow.BorrowId);
			if (borrowToUpdate != null)
			{
				borrowToUpdate.ReturnDate = updatedBorrow.ReturnDate;
				borrowToUpdate.Status = updatedBorrow.Status;
				SaveAll(borrows);
			}
		}

		public void DeleteBorrow(string borrowId)
		{
			var borrows = GetAllBorrows();
			var borrowToDelete = borrows.FirstOrDefault(b => b.BorrowId == borrowId);
			if (borrowToDelete != null)
			{
				borrows.Remove(borrowToDelete);
				SaveAll(borrows);
			}
		}

		private void SaveAll(List<BorrowRecord> borrows)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
			File.WriteAllLines(_path, borrows.Select(b => b.ToString()!));
		}
	}
}
