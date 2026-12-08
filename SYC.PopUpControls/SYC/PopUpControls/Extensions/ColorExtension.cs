using System.Collections.Generic;
using System.Windows.Media;

namespace SYC.PopUpControls.Extensions;

internal static class ColorExtension
{
	public static int ToInt32(this Color color)
	{
		return (color.R << 16) | (color.G << 8) | color.B;
	}

	public static int ToInt32Reverse(this Color color)
	{
		return color.R | (color.G << 8) | (color.B << 18);
	}

	internal static List<byte> ToList(this Color color)
	{
		return new List<byte> { color.R, color.G, color.B };
	}
}
