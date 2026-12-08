using System.Windows;

namespace SYCCustomControl;

public class MatrixGridTextGrey : MatrixGridText
{
	static MatrixGridTextGrey()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MatrixGridTextGrey), new FrameworkPropertyMetadata(typeof(MatrixGridTextGrey)));
	}
}
