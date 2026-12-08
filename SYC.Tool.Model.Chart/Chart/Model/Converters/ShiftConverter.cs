using System.Collections.Generic;
using System.Linq;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Converters;

public class ShiftConverter : DescribableValueConverter<ShiftsTypes>
{
	public IList<DescribableValue<ShiftsTypes>> ShiftsTypesProvider { get; }

	public ShiftConverter(IList<DescribableValue<ShiftsTypes>> shiftsTypesProvider)
	{
		ShiftsTypesProvider = shiftsTypesProvider;
	}

	protected override DescribableValue<ShiftsTypes> GetDescribableValue(ShiftsTypes value)
	{
		if (ShiftsTypesProvider == null)
		{
			return null;
		}
		return ShiftsTypesProvider.First((DescribableValue<ShiftsTypes> x) => x.Value == value);
	}
}
