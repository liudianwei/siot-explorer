using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class BottomCenterLegendConverter : LegendConverter
{
	public BottomCenterLegendConverter()
	{
		TargetPosition = LegendPositions.BottomCenter;
	}
}
