using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class LeftLegendConverter : LegendConverter
{
	public LeftLegendConverter()
	{
		TargetPosition = LegendPositions.Left;
	}
}
