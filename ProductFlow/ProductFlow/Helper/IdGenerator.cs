using System.Threading;

namespace ProductFlow.Helper;

public class IdGenerator
{
	private long current;

	public long Seek { get; }

	public long Current => current;

	public IdGenerator(long seek)
	{
		Seek = seek;
	}

	public long Get()
	{
		return Interlocked.Increment(ref current);
	}

	public static IdGenerator New()
	{
		return new IdGenerator(1L);
	}
}
