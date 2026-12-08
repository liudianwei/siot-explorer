using System.Linq;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Converters;

public class TimeTypeConverter : DescribableValueConverter<TimeTypes>
{
	protected override DescribableValue<TimeTypes> GetDescribableValue(TimeTypes value)
	{
		return KnowFilterSettings.KnowTimeTypes.FirstOrDefault((DescribableValue<TimeTypes> m) => m.Value == value);
	}
}
