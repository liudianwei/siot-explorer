using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class LeftCenterLegendConverter : LegendConverter
{
	public LeftCenterLegendConverter()
	{
		TargetPosition = LegendPositions.LeftCenter;
	}
}
