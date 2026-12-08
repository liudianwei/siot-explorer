using System.Linq;
using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class AuxiliaryTypeConverter : DescribableValueConverter<AuxiliaryLineTypes>
{
	protected override DescribableValue<AuxiliaryLineTypes> GetDescribableValue(AuxiliaryLineTypes value)
	{
		return KnowConstCollections.KnowAuxiliaryLineTypes.FirstOrDefault((DescribableValue<AuxiliaryLineTypes> x) => x.Value == value);
	}
}
