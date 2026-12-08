using System;
using System.Windows.Media;

namespace SYC.PopUpControls;

public class BrushChangedEventArgs : EventArgs
{
	public Brush Brush { get; }

	public BrushChangedEventArgs(Brush brush)
	{
		Brush = brush;
	}
}
