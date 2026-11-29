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

        Console.Write("Book ID: ");
        int id;
        do
        {
            input = Console.ReadLine();
            valid = int.TryParse(input, out id);
        } while (!valid);

        Book book = BookCatalog.GetBook(id);
        if (book == null)
            Console.WriteLine("No book found");
        else
        {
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
            // book.Waitlist.Add(memberId)
            Console.WriteLine("Book is currently checked out. You've been added to the waitlist.");
            return;
        }

        book.BorrowedBy = memberId;
        member.Borrowed.Add(bookId);
        book.DueDay = Day + 14;
        Console.WriteLine($"Book checked out. Due on day {Day + 14}");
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

        Member member = MemberRegistry.Get(book.BorrowedBy);
        member.Borrowed.Remove(bookId);
        book.BorrowedBy = null;
        book.DueDay = null;
        Console.WriteLine($"Book returned by {member.Id}.");
        // If waitlist.Count != 0 => give to next member
        // else put back on shelf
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

        if (member.Borrowed.Count == 0)
        {
            Console.WriteLine("No books currently checked out");
            return;
        }

        foreach (int bookId in member.Borrowed)
        {
            Book book = BookCatalog.GetBook(bookId);
            if (book == null)
                continue;
            string bookString = $"{book.Id} {book.Title,-20} {book.Author,-15} {FormatAvailability(book)}";
            Console.WriteLine(bookString);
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

        Console.WriteLine("Overdue books:");
        foreach (int bookId in member.Borrowed)
        {
            Book book = BookCatalog.GetBook(bookId);
            if (book == null)
                continue;
            if (book.DueDay < Day)
            {
                string bookString = $"{book.Id} {book.Title,-20} {book.Author,-15} {FormatAvailability(book)}";
                Console.WriteLine(bookString);
            }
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
