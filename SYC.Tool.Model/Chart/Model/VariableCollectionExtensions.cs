using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Chart.Model;

public static class VariableCollectionExtensions
{
	public static void Sort<TValue, TComparer>(this ObservableCollection<TValue> colleciton, Func<TValue, TComparer> sorter) where TComparer : IComparable
	{
		colleciton.Sort(colleciton.OrderBy(sorter).ToArray());
	}

	public static void SortByDescending<TValue, TComparer>(this ObservableCollection<TValue> colleciton, Func<TValue, TComparer> sorter) where TComparer : IComparable
	{
		colleciton.Sort(colleciton.OrderByDescending(sorter).ToArray());
	}

	private static void Sort<TValue>(this ObservableCollection<TValue> colleciton, TValue[] target)
	{
		for (int i = 0; i < target.Length; i++)
		{
			colleciton.Move(colleciton.IndexOf(target[i]), i);
		}
	}
}
