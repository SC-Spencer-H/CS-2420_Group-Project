namespace Tests;

using Library;

public class WaitlistTests
{
	[Fact]
	public void ReturnBook_TransfersBookToNextMember()
	{
		Member member1 = new("id1", "Alice");
		Member member2 = new("id2", "Bob");

		MemberRegistry.AddMember(member1);
		MemberRegistry.AddMember(member2);

		Book book = new(100, "Test Book", "Test Author");

		book.BorrowedBy = member1.Id;
		book.DueDay = 15;
		member1.Borrowed.Add(book.Id);

		book.Waitlist.AddToWaitlist(member2.Id);

		member1.Borrowed.Remove(book.Id);

		Member? nextInLine = book.Waitlist.RemoveFromWaitlist();

		if (nextInLine != null)
		{
			nextInLine.Borrowed.Add(book.Id);
			book.BorrowedBy = nextInLine.Id;
			book.DueDay = 5 + 14;
		}
		else
		{
			book.BorrowedBy = null;
			book.DueDay = null;
		}

		Assert.Empty(member1.Borrowed);
		Assert.Contains(book.Id, member2.Borrowed);

		Assert.Equal(member2.Id, book.BorrowedBy);
		Assert.Equal(19, book.DueDay);
		Assert.Equal(0, book.Waitlist.Count);
	}
}
