using System;

namespace DataService;

public struct OldData(Guid id, string tagname, object value) : IComparable<OldData>
{
	public Guid ID = id;

	public string TagName = tagname;

	public object Value = value;

	public static readonly OldData Empty;

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is OldData)
		{
			return this == (OldData)obj;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ID.GetHashCode();
	}

	public static bool operator ==(OldData x, OldData y)
	{
		return x.ID == y.ID;
	}

	public static bool operator !=(OldData x, OldData y)
	{
		return x.ID != y.ID;
	}

	public int CompareTo(OldData other)
	{
		return ID.CompareTo(other.ID);
	}
}
