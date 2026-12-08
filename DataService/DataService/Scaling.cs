using System;

namespace DataService;

public struct Scaling(Guid id, ScaleType type, float euHi, float euLo, float rawHi, float rawLo) : IComparable<Scaling>
{
	public Guid ID = id;

	public ScaleType ScaleType = type;

	public float EUHi = euHi;

	public float EULo = euLo;

	public float RawHi = rawHi;

	public float RawLo = rawLo;

	public static readonly Scaling Empty = new Scaling
	{
		ScaleType = ScaleType.None
	};

	public int CompareTo(Scaling other)
	{
		return ID.CompareTo(other.ID);
	}
}
