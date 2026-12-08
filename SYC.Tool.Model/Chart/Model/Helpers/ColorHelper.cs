using System;
using System.Windows.Media;

namespace Chart.Model.Helpers;

public static class ColorHelper
{
	public static readonly string HtmlColorPattern = "RGBA";

	public static readonly string HtmlColorPatternWithoutA = "RGB";

	public static readonly string CSharpColorPattern = "ARGB";

	public static string ColorToString(Color color, string pattern)
	{
		if (string.IsNullOrEmpty(pattern))
		{
			return string.Empty;
		}
		char[] patterns = pattern.ToUpper().ToCharArray();
		string[] blocks = new string[patterns.Length];
		for (int i = 0; i < blocks.Length; i++)
		{
			char c = patterns[i];
			byte targetByte = color.A;
			switch (c)
			{
			case 'R':
				targetByte = color.R;
				break;
			case 'G':
				targetByte = color.G;
				break;
			case 'B':
				targetByte = color.B;
				break;
			default:
				throw new NotSupportedException(c.ToString());
			case 'A':
				break;
			}
			blocks[i] = targetByte.ToString("x2");
		}
		return "#" + string.Join(string.Empty, blocks);
	}
}
