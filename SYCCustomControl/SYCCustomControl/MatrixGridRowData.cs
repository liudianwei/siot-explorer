using System.Windows;

namespace SYCCustomControl;

public class MatrixGridRowData : BasePropertyChanged
{
	public int Row { get; set; }

	public double Height { get; set; } = 1.0;

	public GridUnitType HeightGridUnitType { get; set; } = GridUnitType.Star;
}
