using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class HorizontallyLegendConverter : LegendConverter
{
	public HorizontallyLegendConverter()
	{
		TargetPosition = LegendPositions.Horizontally;
	}
}
