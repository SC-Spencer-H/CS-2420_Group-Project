namespace Library;

public class RecentlyViewed
{
	private Stack<Book> books { get; set; } = new();
	public int Count()
	{
		return books.Count;
	}
	public void Push(Book book)
	{
		books.Push(book);
	}
	public Book? Peek()
	{
		if (IsEmpty()) return null;
		return books.Peek();
	}
	public Book? Pop()
	{
		if (books.Count == 0)
			return null;

		return books.Pop();
	}

	public bool IsEmpty()
	{
		return books.Count == 0;
	}

	public IEnumerable<Book> GetAll()
	{
		return books;
	}
}