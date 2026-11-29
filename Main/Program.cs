using Library;
using Tests;

internal class Program
{
    static void Main()
    {
        BookCatalog.AddBook(new Book(1012, "Holes", "Louis Sachar"));
        BookCatalog.AddBook(new Book(1045, "Charlotte's Web", "E. B. White"));
        BookCatalog.AddBook(new Book(1101, "Wonder", "R. J. Palacio"));

        MainMenu menu = new();
        menu.Launch();
    }
}