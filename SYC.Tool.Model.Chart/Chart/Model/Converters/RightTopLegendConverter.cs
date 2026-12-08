using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class RightTopLegendConverter : LegendConverter
{
	public RightTopLegendConverter()
	{
		TargetPosition = LegendPositions.RightTop;
	}
}
