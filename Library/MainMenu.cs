namespace Library;

public class MainMenu
{
	private bool Running { get; set; } = true;
	private int Day { get; set; } = 1;
	public void Launch()
	{
		while (Running)
		{
			PrintOptions();
			while (true)
			{
				Console.Write("> ");

				MenuOption input = 0;
				int intInput;
				string stringInput;
				bool validInput;
				do
				{
					stringInput = "" + Console.ReadKey(true).KeyChar;
					validInput = int.TryParse(stringInput, out intInput);
					if (validInput)
					{
						validInput = Enum.IsDefined((MenuOption)intInput);
						input = (MenuOption)intInput;
					}
				} while (!validInput);
				Console.WriteLine(intInput);

				Action submenu = input switch
				{
					MenuOption.Exit => Exit,
					MenuOption.AddBook => AddBook,
					MenuOption.AddMember => AddMember,
					MenuOption.FindBook => FindBook,
					MenuOption.Borrow => Borrow,
					MenuOption.Return => Return,
					MenuOption.MyBooks => MyBooks,
					MenuOption.FullCatalog => FullCatalog,
					MenuOption.NextDay => NextDay,
					MenuOption.OverdueReport => OverdueReport,
				};

				if (submenu == NextDay)
				{
					Day++;
					break;
				}
				if (submenu == Exit)
				{
					Running = false;
					break;
				}
				submenu.Invoke();

			}
		}
	}

	private void PrintOptions()
	{
		string options = @$"=== Library === (day {Day})
1. Add book 2. Add member 3. Find book 4. Borrow 5. Return
6. My books 7. Full catalog 8. Next day 9. Overdue report 0. Exit";

		Console.WriteLine(options);
	}

	private void Exit() { }

	private void AddBook()
	{
		string input;
		bool valid;
		Console.WriteLine();

		Console.Write("Book ID: ");
		int id;
		do
		{
			input = Console.ReadLine();
			valid = int.TryParse(input, out id);
		} while (!valid);
		if (BookCatalog.GetBook(id) != null)
		{
			Console.WriteLine("There is already a book with that ID.");
			return;
		}

		Console.Write("Title: ");
		do
		{
			input = Console.ReadLine();
			valid = input != "";
		} while (!valid);
		string title = input;

		Console.Write("Author: ");
		do
		{
			input = Console.ReadLine();
			valid = input != "";
		} while (!valid);
		string author = input;

		BookCatalog.AddBook(id, title, author);
		Console.WriteLine("Book added");
	}

	private void AddMember()
	{
		string input;
		bool valid;

		Console.Write("Name: ");
		do
		{
			input = Console.ReadLine();
			valid = input != "";
		} while (!valid);
		string name = input;
		string id = $"M{MemberRegistry.Count + 1}";

		Member member = new(id, name);
		MemberRegistry.AddMember(member);

		Console.WriteLine("Member added");
		Console.WriteLine($"ID: {id}");
	}

	private void FindBook()
	{
		string input;
		bool valid;

		Console.Write("Member ID: ");
		string memberId;

		do
		{
			memberId = Console.ReadLine();
			valid = memberId != "";
		} while (!valid);

		Member? member = MemberRegistry.Get(memberId);

		if (member == null)
		{
			Console.WriteLine("Member not found");
			return;
		}

		Console.Write("Book ID: ");
		int id;
		do
		{
			input = Console.ReadLine();
			valid = int.TryParse(input, out id);
		} while (!valid);

		Book? book = BookCatalog.GetBook(id);
		if (book == null)
			Console.WriteLine("No book found");
		else
		{
			member.RecentlyViewed.Push(book);
			string bookString = $"{book.Id} {book.Title,-20} {book.Author,-15} {FormatAvailability(book)}";
			Console.WriteLine(bookString);
		}
	}

	private void Borrow()
	{
		string input;
		bool valid;

		Console.Write("Member ID: ");
		string memberId;
		do
		{
			memberId = Console.ReadLine();
			valid = memberId != "";
		} while (!valid);

		Member? member = MemberRegistry.Get(memberId);
		if (member == null)
		{
			Console.WriteLine("Member not found");
			return;
		}

		Console.Write("Book ID: ");
		int bookId;
		do
		{
			input = Console.ReadLine();
			valid = int.TryParse(input, out bookId);
		} while (!valid);

		Book? book = BookCatalog.GetBook(bookId);
		if (book == null)
		{
			Console.WriteLine("Book not found");
			return;
		}

		if (book.BorrowedBy != null)
		{
			if (book.BorrowedBy == member.Id)
			{
				Console.WriteLine($"{book.Id} is already checked out by you");
				return;
			}

			book.Waitlist.AddToWaitlist(memberId);
			return;
		}

		book.BorrowedBy = memberId;
		member.Borrowed.Add(bookId);
		book.DueDay = Day + 14;
		Console.WriteLine($"Book checked out. Due on day {book.DueDay}");
	}

	private void Return()
	{
		string input;
		bool valid;

		Console.Write("Book ID: ");
		int bookId;
		do
		{
			input = Console.ReadLine();
			valid = int.TryParse(input, out bookId);
		} while (!valid);

		Book? book = BookCatalog.GetBook(bookId);
		if (book == null)
		{
			Console.WriteLine("Book not found");
			return;
		}
		if (book.BorrowedBy == null)
		{
			Console.WriteLine($"{book.Id} is not currently checked out.");
			return;
		}

		Member? member = MemberRegistry.Get(book.BorrowedBy);
		if (member == null)
		{
			Console.WriteLine($"{bookId} is not checked out and cannot be returned");
			return;
		}
		member.Borrowed.Remove(bookId);
		Member? nextInLine = book.Waitlist.RemoveFromWaitlist();
		if (nextInLine != null)
		{
			nextInLine.Borrowed.Add(bookId);
			book.BorrowedBy = nextInLine.Id;
			book.DueDay = Day + 14;
			Console.WriteLine($"Book was transfered to {nextInLine.Id}. Due on day {book.DueDay}");
		}
		else
		{
			book.BorrowedBy = null;
			book.DueDay = null;
			Console.WriteLine($"Book returned by {member.Id}.");
		}
	}

	private void MyBooks()
	{
		bool valid;

		Console.Write("Member ID: ");
		string memberId;
		do
		{
			memberId = Console.ReadLine();
			valid = memberId != "";
		} while (!valid);

		Member? member = MemberRegistry.Get(memberId);
		if (member == null)
		{
			Console.WriteLine("Member not found");
			return;
		}

		Console.WriteLine("\n=== Borrowed Books ===");

		if (member.Borrowed.Count == 0)
		{
			Console.WriteLine("No books currently checked out");
		}

		foreach (int bookId in member.Borrowed)
		{
			Book book = BookCatalog.GetBook(bookId);
			if (book == null)
				continue;
			string bookString = $"{book.Id} {book.Title,-20} {book.Author,-15} {FormatAvailability(book)}";
			Console.WriteLine(bookString);
		}

		Console.WriteLine("\n=== Recently Viewed ===");

		if (member.RecentlyViewed.IsEmpty())
		{
			Console.WriteLine("No recently viewed books");
			return;
		}
		else
		{
			foreach (Book book in member.RecentlyViewed.GetAll())
			{
				string bookString = $"{book.Id} {book.Title,-20} {book.Author,-15}";
				Console.WriteLine(bookString);
			}
			return;
		}

	}

	private void FullCatalog()
	{
		List<Book> fullCatalog = BookCatalog.GetFullCatalog();
		foreach (Book book in fullCatalog)
		{
			string bookString = $"{book.Id} {book.Title,-20} {book.Author,-15} {FormatAvailability(book)}";
			Console.WriteLine(bookString);
		}
	}

	private void NextDay() { }

	private void OverdueReport()
	{
		List<Book> books = new();
		foreach (Book book in BookCatalog.GetFullCatalog())
		{
			if (book.DueDay < Day)
			{
				books.Add(book);
			}
		}

		InsertionSort(books);

		Console.WriteLine("Overdue books:");
		if (books.Count == 0) Console.WriteLine("No overdue books.");
		foreach (Book book in books)
		{
			Console.WriteLine($"{book.Id} {book.Title,-20} {book.Author,-15} {FormatAvailability(book)}");
		}
	}

	private string FormatAvailability(Book book)
	{
		if (book == null)
			return "";

		if (book.BorrowedBy == null)
			return "On shelf";
		else
			return $"Borrowed by {book.BorrowedBy}. Due on day {book.DueDay}";
	}

	static void InsertionSort(List<Book> array)
	{
		for (int i = 1; i < array.Count; i++)
		{
			Book temp = array[i];
			int j = i - 1;
			while (j >= 0 && temp.DueDay < array[j].DueDay)
			{
				array[j + 1] = array[j];
				j--;
			}
			array[j + 1] = temp;
		}
	}

	public enum MenuOption
	{
		Exit,
		AddBook,
		AddMember,
		FindBook,
		Borrow,
		Return,
		MyBooks,
		FullCatalog,
		NextDay,
		OverdueReport
	}
}
