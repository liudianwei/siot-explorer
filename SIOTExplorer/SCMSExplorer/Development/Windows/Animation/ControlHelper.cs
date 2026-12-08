using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SCMSExplorer.Development.Windows.Animation;

public static class ControlHelper
{
	public static readonly string ViewFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ViewImages");

	public static void EnsureFolderCreate(params string[] pathBlocks)
	{
		for (int i = 1; i < pathBlocks.Length + 1; i++)
		{
			string path = Path.Combine(pathBlocks.Take(i).ToArray());
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
		}
	}

	public static void DrawControlInFile(FrameworkElement control, params string[] fileBlocks)
	{
		using FileStream targetStream = File.Open(Path.Combine(fileBlocks), FileMode.Create);
		DrawControl(control, targetStream);
	}

	public static void DrawControl(FrameworkElement control, Stream targetStream)
	{
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)control.ActualWidth, (int)control.ActualHeight, 96.0, 96.0, PixelFormats.Default);
		renderTargetBitmap.Render(control);
		BmpBitmapEncoder bmpBitmapEncoder = new BmpBitmapEncoder();
		bmpBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		bmpBitmapEncoder.Save(targetStream);
	}
}
