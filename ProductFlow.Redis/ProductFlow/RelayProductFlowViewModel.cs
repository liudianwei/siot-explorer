using System;
using ProductFlow.Flushing;
using ProductFlow.Settings;

namespace ProductFlow;

public class RelayProductFlowViewModel : ProductFlowViewModelBase, IDisposable
{
	public RedisFlushAsyncAction AsyncAction { get; }

	public DefaultDataFlusher Ticker { get; }

	public RelayProductFlowViewModel(ProductFlowElement element)
		: base(element)
	{
		Ticker = new DefaultDataFlusher(element);
		AsyncAction = new RedisFlushAsyncAction(element, DirectProductContentAdapter.FromDefault(), DataContainer);
		Ticker.Add(AsyncAction);
	}

	public RelayProductFlowViewModel(ProductFlowElement element, IProductContentAdapter adapter)
		: base(element)
	{
		Ticker = new DefaultDataFlusher(element);
		AsyncAction = new RedisFlushAsyncAction(element, adapter, DataContainer);
		Ticker.Add(AsyncAction);
	}

	public void Dispose()
	{
		Ticker.Dispose();
	}
}
