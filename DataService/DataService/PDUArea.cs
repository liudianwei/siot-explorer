using System;

namespace DataService;

public class PDUArea
{
	public DeviceAddress Start { get; set; }

	public int Len { get; set; }

	public int StartIndex { get; set; }

	public int Count { get; set; }

	public int BitCount { get; set; }

	public int Number { get; set; }

	public int Offset { get; set; }

	public byte[] Cache { get; set; }

	public byte[] Command { get; set; }

	public object LockCache { get; set; } = new object();

	public bool LastError { get; set; }

	public bool IsChange { get; set; }

	public bool Reconnect { get; set; }

	public DateTime UpdateTime { get; set; }

	public PDUArea(DeviceAddress start, int len, int startIndex, int count)
	{
		Start = start;
		Len = len;
		StartIndex = startIndex;
		Count = count;
	}
}
