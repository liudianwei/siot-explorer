using System;

namespace DataService;

public struct FileData(short id, Storage value, string text) : IComparable<FileData>
{
	public short ID = id;

	public Storage Value = value;

	public string Text = text;

	public int CompareTo(FileData other)
	{
		return ID.CompareTo(other.ID);
	}
}
