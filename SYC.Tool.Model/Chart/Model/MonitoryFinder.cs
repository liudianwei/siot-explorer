using System;
using System.Linq.Expressions;

namespace Chart.Model;

public class MonitoryFinder<TValue> : IMonitorFinder<TValue>
{
	public IChangeMonitor Monitor { get; }

	public MonitoryFinder(IChangeMonitor monitor)
	{
		Monitor = monitor;
	}

	public MonitoryFinder<TNext> Find<TNext>(Expression<Func<TValue, TNext>> propertyMap)
	{
		if (Monitor == null)
		{
			return new MonitoryFinder<TNext>(null);
		}
		object val = Monitor.CurrentValue;
		if (val is TValue)
		{
			_ = (TValue)val;
			MemberExpression exp = (MemberExpression)propertyMap.Body;
			return new MonitoryFinder<TNext>(Monitor.Properties[exp.Member.Name]);
		}
		return new MonitoryFinder<TNext>(null);
	}
}
