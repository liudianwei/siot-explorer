using System.Windows.Media;

namespace SYC.PopUpControls.Models;

internal class ColorRange
{
	private Color _color1;

	private Color _color2;

	private readonly int[] _subColorArr = new int[4];

	public Color Color1
	{
		get
		{
			return _color1;
		}
		set
		{
			_color1 = value;
			Update();
		}
	}

	public Color Color2
	{
		get
		{
			return _color2;
		}
		set
		{
			_color2 = value;
			Update();
		}
	}

	private void Update()
	{
		_subColorArr[0] = Color1.A - Color2.A;
		_subColorArr[1] = Color1.R - Color2.R;
		_subColorArr[2] = Color1.G - Color2.G;
		_subColorArr[3] = Color1.B - Color2.B;
	}

	public Color GetColor(double range)
	{
		if (range < 0.0 || range > 1.0)
		{
			return default;
		}
		return Color.FromArgb((byte)((double)(int)_color1.A - (double)_subColorArr[0] * range), (byte)((double)(int)_color1.R - (double)_subColorArr[1] * range), (byte)((double)(int)_color1.G - (double)_subColorArr[2] * range), (byte)((double)(int)_color1.B - (double)_subColorArr[3] * range));
	}
}
