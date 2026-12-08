using System.Collections.Generic;

namespace DataService;

public class CompareHistoryData : IComparer<HistoryData>
{
	public int Compare(HistoryData x, HistoryData y)
	{
		int c1 = x.TimeStamp.CompareTo(y.TimeStamp);
		if (c1 != 0)
		{
			return c1;
		}
		return x.ID.CompareTo(y.ID);
	}
}
