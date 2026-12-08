using DataService;

namespace DatabaseLib;

internal struct HDataFormat(short id, DataType type, int count, int offset)
{
	public short ID = id;

	public DataType Type = type;

	public int Count = count;

	public int Offset = offset;
}
