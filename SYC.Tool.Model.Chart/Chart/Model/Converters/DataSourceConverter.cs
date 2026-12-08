using System.Linq;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Converters;

public class DataSourceConverter : DescribableValueConverter<DataSourceTypes>
{
	protected override DescribableValue<DataSourceTypes> GetDescribableValue(DataSourceTypes value)
	{
		return KnowFilterSettings.KnowDataSourceTypes.FirstOrDefault((DescribableValue<DataSourceTypes> t) => t.Value == value);
	}
}
