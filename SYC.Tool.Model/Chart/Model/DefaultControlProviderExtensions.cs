using System;
using System.Collections.Generic;

namespace Chart.Model;

public static class DefaultControlProviderExtensions
{
	public static void AddObject(this DefaultControlProvider provider, string name, object value)
	{
		provider.Add(name, new DefaultPropertyProvider(value));
	}

	public static void AddObjects<T>(this DefaultControlProvider provider, IEnumerable<T> values, Func<T, string> nameGetter)
	{
		foreach (T item in values)
		{
			string name = nameGetter(item);
			provider.Add(name, new DefaultPropertyProvider(item));
		}
	}
}
