using System.Linq;
using Chart.Model.Datas.Filters;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Converters;

public class NumericalComparerTypeConverter : DescribableValueConverter<NumericalComparerTypes>
{
	protected override DescribableValue<NumericalComparerTypes> GetDescribableValue(NumericalComparerTypes value)
	{
		return KnowFilterSettings.KnowNumericalComparerTypes.FirstOrDefault((DescribableValue<NumericalComparerTypes> x) => x.Value == value);
	}
}
