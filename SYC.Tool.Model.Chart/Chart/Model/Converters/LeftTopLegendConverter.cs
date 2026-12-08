using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class LeftTopLegendConverter : LegendConverter
{
	public LeftTopLegendConverter()
	{
		TargetPosition = LegendPositions.LeftTop;
	}
}
