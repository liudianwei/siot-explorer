using System.Linq;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Converters;

public class XAxisSettingConverter : DescribableValueConverter<XAxisSettings>
{
	protected override DescribableValue<XAxisSettings> GetDescribableValue(XAxisSettings value)
	{
		return KnowFilterSettings.KnowXAxisSettings.FirstOrDefault((DescribableValue<XAxisSettings> m) => m.Value == value);
	}
}
