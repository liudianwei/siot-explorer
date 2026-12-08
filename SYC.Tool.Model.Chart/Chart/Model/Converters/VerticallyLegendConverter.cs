using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class VerticallyLegendConverter : LegendConverter
{
	public VerticallyLegendConverter()
	{
		TargetPosition = LegendPositions.Vertically;
	}
}
