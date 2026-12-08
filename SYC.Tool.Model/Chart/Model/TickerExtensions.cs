using System;
using System.Threading.Tasks;

namespace Chart.Model;

public static class TickerExtensions
{
	public static void Add(this Ticker ticker, Action action)
	{
		if (ticker == null)
		{
			throw new ArgumentNullException("ticker");
		}
		ticker.Add(new AsyncAction
		{
			Action = () =>
			{
				action();
				return Task.FromResult(0);
			}
		});
	}

	public static void AddAsync(this Ticker ticker, Func<Task> func)
	{
		if (ticker == null)
		{
			throw new ArgumentNullException("ticker");
		}
		ticker.Add(new AsyncAction
		{
			Action = func
		});
	}
}
