using System;
using ProductFlow.Settings;

namespace ProductFlow.Flushing;

public interface IDataFlusher : IDisposable
{
	ProductFlowElement Element { get; }

	TimeSpan Interval { get; set; }

	bool IsBegin { get; }

	void Begin();

	void Stop();
}
