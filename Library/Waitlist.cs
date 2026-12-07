namespace Library;

public class Waitlist
{
	private Queue<Member> waitlist { get; set; } = [];
	public int Count { get; private set; } = 0;

	public void AddToWaitlist(string memberID)
	{
		Member? member = MemberRegistry.Get(memberID);
		if (!waitlist.Contains(member) && member != null)
		{
			waitlist.Enqueue(member);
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