using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class CenterLegendConverter : LegendConverter
{
	public CenterLegendConverter()
	{
		TargetPosition = LegendPositions.Center;
	}
}
