using System;

namespace DataService;

public struct TagMetaData(Guid id, Guid grpId, string name, string address, DataType type, ushort size, bool archive = false, float max = 0f, float min = 0f, double vzoom = 1.0, int cycle = 0, bool isprocessdata = false) : IComparable<TagMetaData>
{
	public Guid ID = id;

	public Guid GroupID = grpId;

	public string Name = name;

	public string Address = address;

	public DataType DataType = type;

	public ushort Size = size;

	public bool Archive = archive;

	public float Maximum = max;

	public float Minimum = min;

	public double Vzoom = vzoom;

	public int Cycle = cycle;

	public bool IsProcessData = isprocessdata;

	public int CompareTo(TagMetaData other)
	{
		return ID.CompareTo(other.ID);
	}

	public override string ToString()
	{
		return Name;
	}
}
