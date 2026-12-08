using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class RightTitlePositionConverter : TitlePositionConverter
{
	public RightTitlePositionConverter()
	{
		TargetPosition = TitlePosition.Right;
	}
}
