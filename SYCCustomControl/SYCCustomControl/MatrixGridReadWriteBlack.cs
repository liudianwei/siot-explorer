using System.Windows;

namespace SYCCustomControl;

public class MatrixGridReadWriteBlack : MatrixGridReadWrite
{
	static MatrixGridReadWriteBlack()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MatrixGridReadWriteBlack), new FrameworkPropertyMetadata(typeof(MatrixGridReadWriteBlack)));
	}
}
