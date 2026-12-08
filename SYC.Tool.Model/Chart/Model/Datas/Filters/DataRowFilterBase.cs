using System.Collections.Generic;
using System.Linq;

namespace Chart.Model.Datas.Filters;

public abstract class DataRowFilterBase : IDataRowFilter
{
	public virtual string Group { get; set; }

	public virtual IReadOnlyList<int> GetFilteIndexes(IDataRowFilterContext ctx)
	{
		List<int> removeIndexs = new List<int>();
		for (int i = 0; i < ctx.Row.Count; i++)
		{
			if (!IndexDataIsWant(ctx, i))
			{
				removeIndexs.Add(i);
			}
		}
		return removeIndexs;
	}

	public virtual void Filter(IDataRowFilterContext ctx)
	{
		IReadOnlyList<int> removeIndexs = GetFilteIndexes(ctx);
		RemoveFromIndexs(ctx.Row, removeIndexs);
	}

	protected abstract bool IndexDataIsWant(IDataRowFilterContext ctx, int index);

	protected void RemoveFromIndexs<T>(IList<T> lst, IEnumerable<int> indexs)
	{
		int[] desc = indexs.OrderByDescending((int x) => x).ToArray();
		for (int i = 0; i < desc.Length; i++)
		{
			lst.RemoveAt(i);
		}
	}
}
