using System.Linq;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Converters;

public class FilterTypeConverter : DescribableValueConverter<FilterTypes>
{
	protected override DescribableValue<FilterTypes> GetDescribableValue(FilterTypes value)
	{
		return KnowFilterSettings.KnowFilterTypes.FirstOrDefault((DescribableValue<FilterTypes> m) => m.Value == value);
	}
}
