using System.Collections.Generic;
using System.Linq;
using Chart.Model;

namespace ProductFlow.Converters;

public static class KnowProductFlowDirections
{
	public static readonly IReadOnlyCollection<DescribableValue<ProductFlowDirections>> HorizonProductFlowDirections = new DescribableValue<ProductFlowDirections>[2]
	{
		new DescribableValue<ProductFlowDirections>("往右", ProductFlowDirections.Left),
		new DescribableValue<ProductFlowDirections>("往左", ProductFlowDirections.Right)
	};

	public static readonly IReadOnlyCollection<DescribableValue<ProductFlowDirections>> VerticalProductFlowDirections = new DescribableValue<ProductFlowDirections>[2]
	{
		new DescribableValue<ProductFlowDirections>("往上", ProductFlowDirections.Bottom),
		new DescribableValue<ProductFlowDirections>("往下", ProductFlowDirections.Top)
	};

	public static IReadOnlyCollection<DescribableValue<ProductFlowDirections>> AllProductFlowDirections => HorizonProductFlowDirections.Concat(VerticalProductFlowDirections).ToArray();
}
