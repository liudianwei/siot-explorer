using System;

namespace Chart.Model;

public static class MonitoryFinderExtensions
{
	public static CollectionFinder<TValue> AsCollectionFinder<TValue>(this IMonitorFinder<TValue> finder)
	{
		if (finder == null)
		{
			throw new ArgumentNullException("finder");
		}
		return new CollectionFinder<TValue>(finder.Monitor);
	}
}
