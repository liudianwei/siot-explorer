using Chart.Model;
using Chart.Model.Datas.Filters;

namespace SCMSExplorerData.ControlEntities;

public static class KnowTypes
{
	public static DescribableValue<NumericalComparerTypes>[] KnowNumericalComparerTypes { get; } = new DescribableValue<NumericalComparerTypes>[9]
	{
		new DescribableValue<NumericalComparerTypes>("==", NumericalComparerTypes.Equal),
		new DescribableValue<NumericalComparerTypes>("!=", NumericalComparerTypes.NotEqual),
		new DescribableValue<NumericalComparerTypes>(">", NumericalComparerTypes.MoreThen),
		new DescribableValue<NumericalComparerTypes>("<", NumericalComparerTypes.LessThen),
		new DescribableValue<NumericalComparerTypes>(">=", NumericalComparerTypes.MoreOrEqualThen),
		new DescribableValue<NumericalComparerTypes>("<=", NumericalComparerTypes.LessOrEqualThen),
		new DescribableValue<NumericalComparerTypes>("区间", NumericalComparerTypes.Section),
		new DescribableValue<NumericalComparerTypes>("不为空", NumericalComparerTypes.NotEmpty),
		new DescribableValue<NumericalComparerTypes>("为空", NumericalComparerTypes.Empty)
	};
}
