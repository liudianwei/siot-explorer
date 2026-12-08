using System.Linq;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Converters;

public class TimeSettingConverter : DescribableValueConverter<TimeSettings>
{
	protected override DescribableValue<TimeSettings> GetDescribableValue(TimeSettings value)
	{
		return KnowFilterSettings.KnowTimeSettings.FirstOrDefault((DescribableValue<TimeSettings> m) => m.Value == value);
	}
}
