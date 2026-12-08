using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SYC.LogToFile;
using Stylet;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace SCMSExplorer.Pages.Puppages;

public class QRCodeViewModel : AutoScreen
{
	private string _nSN;

	public ImageSource QRCodeSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("QRCodeSource");
			}
		}
	}

	public QRCodeViewModel(string nSN)
	{
		_nSN = nSN;
	}

	protected override void OnViewLoaded()
	{
		base.OnViewLoaded();
		if (!string.IsNullOrEmpty(_nSN))
		{
			QRCodeSource = CreateQRCode(_nSN, 250, 250);
		}
	}

	private ImageSource CreateQRCode(string content, int width, int height)
	{
		try
		{
			EncodingOptions options = new QrCodeEncodingOptions
			{
				DisableECI = true,
				CharacterSet = "UTF-8",
				Width = width,
				Height = height,
				Margin = 0
			};
			IntPtr hbitmap = new BarcodeWriter
			{
				Format = BarcodeFormat.QR_CODE,
				Options = options
			}.Write(content).GetHbitmap();
			BitmapSource result = Imaging.CreateBitmapSourceFromHBitmap(hbitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
			DeleteObject(hbitmap);
			return result;
		}
		catch (Exception arg)
		{
			SYCLog.Error($"CreateQRCode error: {arg}");
			return null;
		}
	}

	[DllImport("gdi32.dll", SetLastError = true)]
	private static extern bool DeleteObject(IntPtr hObject);
}
