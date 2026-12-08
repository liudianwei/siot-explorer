using System.Collections.Generic;

namespace DataService;

public class CompareCondBySource : IComparer<ICondition>
{
	public int Compare(ICondition x, ICondition y)
	{
		if (x == null || x.Source == null)
		{
			if (y != null && y.Source != null)
			{
				return 1;
			}
			return 0;
		}
		if (y != null && y.Source != null)
		{
			return x.Source.CompareTo(y.Source);
		}
		return 1;
	}
}
