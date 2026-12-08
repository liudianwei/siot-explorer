using System.Windows.Media;

namespace Chart.Model.Identity;

public class BrushBox
{
	public Brush Brush { get; }

	public BrushBox(Brush brush)
	{
		Brush = brush;
	}
}
