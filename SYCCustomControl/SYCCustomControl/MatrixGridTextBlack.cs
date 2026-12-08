using System.Windows;

namespace SYCCustomControl;

public class MatrixGridTextBlack : MatrixGridText
{
	static MatrixGridTextBlack()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MatrixGridTextBlack), new FrameworkPropertyMetadata(typeof(MatrixGridTextBlack)));
	}
}
