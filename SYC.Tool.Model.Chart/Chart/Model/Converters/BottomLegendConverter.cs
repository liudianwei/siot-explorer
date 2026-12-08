using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class BottomLegendConverter : LegendConverter
{
	public BottomLegendConverter()
	{
		TargetPosition = LegendPositions.Bottom;
	}
}
