using System.Linq;
using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class DataTypeDescConverter : DescribableValueConverter<DataTypes>
{
	protected override DescribableValue<DataTypes> GetDescribableValue(DataTypes value)
	{
		return KnowConstCollections.KnowDataTypes.FirstOrDefault((DescribableValue<DataTypes> x) => x.Value == value);
	}
}
