using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class LeftTitlePositionConverter : TitlePositionConverter
{
	public LeftTitlePositionConverter()
	{
		TargetPosition = TitlePosition.Left;
	}
}
