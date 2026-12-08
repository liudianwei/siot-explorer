using System.Collections.Generic;

namespace Chart.Model.Datas.Filters;

public static class DataRowFilterHelper
{
	public static IReadOnlyDictionary<NumericalComparerTypes, INumericalComparer> KnowDataRowFilters { get; } = new Dictionary<NumericalComparerTypes, INumericalComparer>
	{
		[NumericalComparerTypes.Empty] = new EmptyDataRowFilter(),
		[NumericalComparerTypes.NotEmpty] = new NotEmptyDataRowFilter(),
		[NumericalComparerTypes.Equal] = new EqualDataRowFilter(),
		[NumericalComparerTypes.NotEqual] = new NotEqualDataRowFilter(),
		[NumericalComparerTypes.LessOrEqualThen] = new LessOrEqualThenDataRowFilter(),
		[NumericalComparerTypes.LessThen] = new LessThenDataRowFilter(),
		[NumericalComparerTypes.MoreOrEqualThen] = new MoreOrEqualThenDataRowFilter(),
		[NumericalComparerTypes.MoreThen] = new MoreThenDataRowFilter(),
		[NumericalComparerTypes.Section] = new SectionDataRowFilter()
	};
}
