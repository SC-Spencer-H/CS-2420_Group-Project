namespace Library;

public class Waitlist
{
	private Queue<Member> waitlist { get; set; } = [];
	public int Count
	{
		get
		{ return waitlist.Count; }
	}

	public void AddToWaitlist(string memberID)
	{
		Member? member = MemberRegistry.Get(memberID);
		if (member == null)
		{
			Console.WriteLine($"{memberID} is not an existing library member.");
			return;
		}
		if (waitlist.Contains(member))
		{
			Console.WriteLine($"{memberID} is already on this waitlist.");
			return;
		}
		Console.WriteLine("Book is currently checked out. Would you like to be added to the waitlist.");
		Console.WriteLine("(y/n)");
		bool valid = false;
		do
		{
			string input = Console.ReadLine();
			if (input == "y" || input == "Y")
			{
				waitlist.Enqueue(member);
				Console.WriteLine("You have been added to the waitlist");
				valid = true;
			}
			else if (input == "n" || input == "N")
			{
				Console.WriteLine("You will not be added to the waitlist.");
				valid = true;
			}
			else Console.WriteLine("Invalid Input");
		} while (!valid);


	}
	public Member? RemoveFromWaitlist()
	{
		if (Count > 0)
		{
			return waitlist.Dequeue();
		}
		else return null;
	}
}