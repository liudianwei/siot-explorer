using System.Windows.Media;

namespace SYC.Tool.Model.Chart.Converters;

public class LinearBrushEntityBrushConverter : GradientBrushEntityBrushConverter
{
	protected override GradientBrush CreateBrush()
	{
		return new LinearGradientBrush();
	}
}
