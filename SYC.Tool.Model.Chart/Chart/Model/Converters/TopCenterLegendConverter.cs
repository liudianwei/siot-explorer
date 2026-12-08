using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class TopCenterLegendConverter : LegendConverter
{
	public TopCenterLegendConverter()
	{
		TargetPosition = LegendPositions.TopCenter;
	}
}
