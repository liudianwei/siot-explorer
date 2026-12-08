using System;
using Chart.Model;

namespace ProductFlow;

public abstract class AutoProductCreator : NotifyableObject, IDisposable
{
	public Ticker PollingTicker { get; }

	public AutoProductCreator()
	{
		PollingTicker = new Ticker();
	}

	public virtual void Dispose()
	{
		PollingTicker.Dispose();
	}
}
