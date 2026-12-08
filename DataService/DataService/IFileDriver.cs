using System;

namespace DataService;

public interface IFileDriver : IDriver, IDisposable, IReaderWriter
{
	string FileName { get; set; }

	FileData[] ReadAll(short groupId);
}
