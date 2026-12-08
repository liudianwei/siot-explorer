using System.Collections.Generic;

namespace Chart.Model.Datas.Filters;

public interface IDataRowFilter
{
	string Group { get; set; }

	IReadOnlyList<int> GetFilteIndexes(IDataRowFilterContext ctx);

	void Filter(IDataRowFilterContext ctx);
}
