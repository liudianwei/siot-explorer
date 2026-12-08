using System.Linq;
using Chart.Model;
using Chart.Model.Converters;
using Chart.Model.Datas.Filters;
using SCMSExplorerData.ControlEntities;

namespace SCMSExplorerData.Converters;

public class NumericalComparerTypeConverter : DescribableValueConverter<NumericalComparerTypes>
{
	protected override DescribableValue<NumericalComparerTypes> GetDescribableValue(NumericalComparerTypes value)
	{
		return KnowTypes.KnowNumericalComparerTypes.FirstOrDefault((DescribableValue<NumericalComparerTypes> t) => t.Value == value);
	}
}
