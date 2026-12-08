using System;
using Chart.Model;
using ProductFlow.Settings;

namespace ProductFlow.Flushing;

public class DefaultDataFlusher : Ticker, IDataFlusher, IDisposable
{
	public ProductFlowElement Element { get; }

	public DefaultDataFlusher(ProductFlowElement element)
	{
		Element = element;
	}

	void IDataFlusher.Begin()
	{
		Begin();
	}

	void IDataFlusher.Stop()
	{
		Stop();
	}
}
