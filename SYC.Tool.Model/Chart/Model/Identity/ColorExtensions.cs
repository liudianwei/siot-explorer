using System.Windows.Media;
using Chart.Model.Helpers;

namespace Chart.Model.Identity;

public static class ColorExtensions
{
	public static string AsCSharpColor(this Color color)
	{
		return ColorHelper.ColorToString(color, ColorHelper.CSharpColorPattern);
	}

	public static string AsHtmlColor(this Color color)
	{
		return ColorHelper.ColorToString(color, ColorHelper.HtmlColorPattern);
	}
}
