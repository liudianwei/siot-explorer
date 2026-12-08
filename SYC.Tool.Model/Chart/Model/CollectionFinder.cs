using System;
using System.Collections.Generic;

namespace Chart.Model;

public class CollectionFinder<TValue> : IMonitorFinder<TValue>
{
	public IChangeMonitor Monitor { get; }

	public IEnumerable<TValue> Collection { get; }

	public CollectionFinder(IChangeMonitor monitor)
	{
		Monitor = monitor;
	}

	public IEnumerable<IChangedToken> MakeChanged<TNext>(Predicate<TNext> condition)
	{
		if (Monitor == null)
		{
			yield break;
		}
		object value = Monitor.CurrentValue;
		if (value == null || !(value is IEnumerable<TNext>))
		{
			yield break;
		}
		IEnumerable<TNext> coll = value as IEnumerable<TNext>;
		int index = 0;
		foreach (TNext item in coll)
		{
			if (condition(item))
			{
				yield return new ChangedToken(Monitor.Path, Monitor.SoucePath, item, new PropertyChangedContext
				{
					ChangeMonitor = Monitor,
					SourceMonitor = Monitor,
					PropertyName = $"+[{index}]"
				});
			}
			index++;
		}
	}
}
