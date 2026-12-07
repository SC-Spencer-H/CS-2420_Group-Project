namespace Library;

public class Waitlist
{
	private Queue<Member> waitlist { get; set; } = [];
	public int Count { get; private set; } = 0;

	public void AddToWaitlist(string memberID)
	{
		Member? member = MemberRegistry.Get(memberID);
		if (waitlist.Contains(member))
		{
			Console.WriteLine($"{memberID} is already on this waitlist.");
		}
		else if (member == null)
		{
			Console.WriteLine($"{memberID} is not an existing library member.");
		}
		else
		{
			waitlist.Enqueue(member);
			Console.WriteLine("Book is currently checked out. You've been added to the waitlist.");
			Count++;
		}
	}
	public Member? RemoveFromWaitlist()
	{
		if (Count > 0)
		{
			Count--;
			return waitlist.Dequeue();
		}
		else return null;
	}
}