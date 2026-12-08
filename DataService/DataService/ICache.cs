using System;

namespace DataService;

public interface ICache : IReaderWriter
{
	int Size { get; set; }

	int ByteCount { get; }

	Array Cache { get; }

	int GetOffset(DeviceAddress start, DeviceAddress end);
}
