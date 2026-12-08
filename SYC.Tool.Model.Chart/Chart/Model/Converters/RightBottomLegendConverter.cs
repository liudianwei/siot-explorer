using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class RightBottomLegendConverter : LegendConverter
{
	public RightBottomLegendConverter()
	{
		TargetPosition = LegendPositions.RightBottom;
	}
}
