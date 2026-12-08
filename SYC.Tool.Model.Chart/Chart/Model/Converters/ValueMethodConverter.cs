using System.Linq;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Converters;

public class ValueMethodConverter : DescribableValueConverter<ValueMethods>
{
	protected override DescribableValue<ValueMethods> GetDescribableValue(ValueMethods value)
	{
		return KnowFilterSettings.KnowStatisticValueMethods.FirstOrDefault((DescribableValue<ValueMethods> m) => m.Value == value);
	}
}
