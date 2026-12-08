using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class LeftBottomLegendConverter : LegendConverter
{
	public LeftBottomLegendConverter()
	{
		TargetPosition = LegendPositions.LeftBottom;
	}
}
