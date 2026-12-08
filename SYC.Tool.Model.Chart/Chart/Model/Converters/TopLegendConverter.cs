using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class TopLegendConverter : LegendConverter
{
	public TopLegendConverter()
	{
		TargetPosition = LegendPositions.Top;
	}
}
