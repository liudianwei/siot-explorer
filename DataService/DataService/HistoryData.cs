using System;

namespace DataService;

public struct HistoryData(Guid id, QUALITIES qualitie, Storage value, DateTime timeStamp) : IComparable<HistoryData>
{
	public Guid ID = id;

	public QUALITIES Quality = qualitie;

	public Storage Value = value;

	public DateTime TimeStamp = timeStamp;

	public static readonly HistoryData Empty;

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is HistoryData)
		{
			return this == (HistoryData)obj;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ID.GetHashCode() ^ TimeStamp.GetHashCode();
	}

	public static bool operator ==(HistoryData x, HistoryData y)
	{
		if (x.ID == y.ID)
		{
			return x.TimeStamp == y.TimeStamp;
		}
		return false;
	}

	public static bool operator !=(HistoryData x, HistoryData y)
	{
		if (!(x.ID != y.ID))
		{
			return x.TimeStamp != y.TimeStamp;
		}
		return true;
	}

	public int CompareTo(HistoryData other)
	{
		int comp = TimeStamp.CompareTo(other.TimeStamp);
		if (comp != 0)
		{
			return comp;
		}
		return ID.CompareTo(other.ID);
	}
}
