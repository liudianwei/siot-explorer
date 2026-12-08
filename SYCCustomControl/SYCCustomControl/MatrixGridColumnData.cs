using System.Windows;

namespace SYCCustomControl;

public class MatrixGridColumnData : BasePropertyChanged
{
	public int Column { get; set; }

	public double Width { get; set; } = 1.0;

	public GridUnitType WidthGridUnitType { get; set; } = GridUnitType.Star;
}
