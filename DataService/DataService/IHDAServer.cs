using System;
using System.Collections.Generic;

namespace DataService;

public interface IHDAServer : IDisposable
{
	IEnumerable<HistoryData> ReadAtTime(params DateTime[] timeStamps);

	IEnumerable<HistoryData> ReadAtTime(short ID, params DateTime[] timeStamps);

	IEnumerable<HistoryData> ReadRaw(DateTime start, DateTime end);

	IEnumerable<HistoryData> ReadRaw(DateTime start, DateTime end, Guid ID);
}
