using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Chart.Model.Datas;
using Chart.Model.Identity.Filter;

namespace Chart.Model;

public class ChartController<TElement, TProcessingContext> : IDisposable, IChartController<TElement, TProcessingContext> where TElement : INotifyPropertyChanged where TProcessingContext : ProcessingContext
{
	public IReadOnlyDictionary<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[]> Handlers { get; set; }

	public Ticker Ticker { get; set; }

	public TimeSpan RealyDataFlushInterval { get; set; }

	public Action<IEnumerable<HandleResult<TElement, TProcessingContext>>> RealyDataFlushed { get; set; }

	public event Action FlushBegin;

	public event Action FlushEnd;

	public ChartController(IReadOnlyDictionary<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[]> handlers, TimeSpan realyDataFlushInterval)
	{
		if (handlers == null)
		{
			throw new ArgumentNullException("handlers");
		}
		Handlers = handlers;
		RealyDataFlushInterval = realyDataFlushInterval;
		Ticker = new Ticker(RealyDataFlushInterval, new AsyncAction
		{
			Action = FlushRealyDataAsync
		});
	}

	private async Task FlushRealyDataAsync()
	{
		if (Handlers == null)
		{
			return;
		}
		ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[] handlers = Handlers[DataSourceTypes.Realy];
		if (handlers.Length != 0)
		{
			FlushBegin?.Invoke();
			Task<HandleResult<TElement, TProcessingContext>>[] tasks = handlers.Select((ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>> d) => d.Handler()).ToArray();
			await Task.WhenAll(tasks);
			IEnumerable<HandleResult<TElement, TProcessingContext>> res = tasks.Select((Task<HandleResult<TElement, TProcessingContext>> x) => x.Result);
			RealyDataFlushed?.Invoke(res);
			FlushEnd?.Invoke();
		}
	}

	public void Start()
	{
		if (Ticker == null)
		{
			throw new InvalidOperationException("当前定时器示例为空，无法启动");
		}
		Ticker.Begin();
	}

	public void Dispose()
	{
		Ticker?.Dispose();
		Ticker = null;
		if (Handlers != null)
		{
			foreach (ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>> item in Handlers.SelectMany((KeyValuePair<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[]> x) => x.Value))
			{
				item.Close();
			}
		}
		Handlers = null;
	}
}
