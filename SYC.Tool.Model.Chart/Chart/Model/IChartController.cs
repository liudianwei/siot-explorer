using System;
using System.Collections.Generic;
using System.ComponentModel;
using Chart.Model.Datas;
using Chart.Model.Identity.Filter;

namespace Chart.Model;

public interface IChartController<TElement, TProcessingContext> : IDisposable where TElement : INotifyPropertyChanged where TProcessingContext : ProcessingContext
{
	IReadOnlyDictionary<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[]> Handlers { get; }

	TimeSpan RealyDataFlushInterval { get; }

	Ticker Ticker { get; }

	Action<IEnumerable<HandleResult<TElement, TProcessingContext>>> RealyDataFlushed { get; set; }

	event Action FlushBegin;

	event Action FlushEnd;

	void Start();
}
