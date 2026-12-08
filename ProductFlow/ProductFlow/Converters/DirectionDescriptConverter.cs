using System.Linq;
using Chart.Model;
using Chart.Model.Converters;

namespace ProductFlow.Converters;

public class DirectionDescriptConverter : DescribableValueConverter<ProductFlowDirections>
{
	protected override DescribableValue<ProductFlowDirections> GetDescribableValue(ProductFlowDirections value)
	{
		return KnowProductFlowDirections.AllProductFlowDirections.FirstOrDefault((DescribableValue<ProductFlowDirections> x) => x.Value == value);
	}
}
