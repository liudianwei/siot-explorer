using Chart.Model.Identity;

namespace Chart.Model.Converters;

public class CenterTitlePositionConverter : TitlePositionConverter
{
	public CenterTitlePositionConverter()
	{
		TargetPosition = TitlePosition.Center;
	}
}
