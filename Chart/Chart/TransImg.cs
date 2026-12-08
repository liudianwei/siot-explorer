using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Chart;

public class TransImg : Image
{
	protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
	{
		BitmapSource source = (BitmapSource)Source;
		int x = (int)(hitTestParameters.HitPoint.X / ActualWidth * (double)source.PixelWidth);
		int y = (int)(hitTestParameters.HitPoint.Y / ActualHeight * (double)source.PixelHeight);
		byte[] pixel = new byte[4];
		try
		{
			source.CopyPixels(new Int32Rect(x, y, 1, 1), pixel, 4, 0);
		}
		catch (Exception)
		{
			return null;
		}
		if (pixel[3] < 10)
		{
			return null;
		}
		return new PointHitTestResult(this, hitTestParameters.HitPoint);
	}
}
