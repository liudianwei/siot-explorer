using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class RightLegendConverter : LegendConverter
{
	public RightLegendConverter()
	{
		TargetPosition = LegendPositions.Right;
	}
}
