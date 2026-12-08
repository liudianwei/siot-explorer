using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class RightCenterLegendConverter : LegendConverter
{
	public RightCenterLegendConverter()
	{
		TargetPosition = LegendPositions.RightCenter;
	}
}
