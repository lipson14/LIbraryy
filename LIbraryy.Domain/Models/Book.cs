namespace LIbraryy.Domain.Models
{
	public class Book
	{
		private string _isbn = string.Empty;
		private string _title = string.Empty;
		private string _author = string.Empty;
		private int _quantity;

		public string Isbn
		{
			get { return _isbn; }
			set { _isbn = value; }
		}

		public string Title
		{
			get { return _title; }
			set { _title = value; }
		}

		public string Author
		{
			get { return _author; }
			set { _author = value; }
		}

		public int Quantity
		{
			get { return _quantity; }
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Quantity cannot be negative.");
				}
				_quantity = value;
			}
		}

		public override string? ToString()
		{
			return $"{Isbn}|{Title}|{Author}|{Quantity}";
		}
	}
}
