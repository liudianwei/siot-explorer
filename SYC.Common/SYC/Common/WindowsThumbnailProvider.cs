using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace SYC.Common;

public class WindowsThumbnailProvider
{
	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe")]
	internal interface IShellItem
	{
		void BindToHandler(IntPtr pbc, [MarshalAs(UnmanagedType.LPStruct)] Guid bhid, [MarshalAs(UnmanagedType.LPStruct)] Guid riid, out IntPtr ppv);

		void GetParent(out IShellItem ppsi);

		void GetDisplayName(SIGDN sigdnName, out IntPtr ppszName);

		void GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);

		void Compare(IShellItem psi, uint hint, out int piOrder);
	}

	internal enum SIGDN : uint
	{
		NORMALDISPLAY = 0u,
		PARENTRELATIVEPARSING = 2147581953u,
		PARENTRELATIVEFORADDRESSBAR = 2147598337u,
		DESKTOPABSOLUTEPARSING = 2147647488u,
		PARENTRELATIVEEDITING = 2147684353u,
		DESKTOPABSOLUTEEDITING = 2147794944u,
		FILESYSPATH = 2147844096u,
		URL = 2147909632u
	}

	internal enum HResult
	{
		Ok = 0,
		False = 1,
		InvalidArguments = -2147024809,
		OutOfMemory = -2147024882,
		NoInterface = -2147467262,
		Fail = -2147467259,
		ElementNotFound = -2147023728,
		TypeElementNotFound = -2147319765,
		NoObject = -2147221019,
		Win32ErrorCanceled = 1223,
		Canceled = -2147023673,
		ResourceInUse = -2147024726,
		AccessDenied = -2147287035
	}

	[ComImport]
	[Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	internal interface IShellItemImageFactory
	{
		[PreserveSig]
		HResult GetImage([In][MarshalAs(UnmanagedType.Struct)] NativeSize size, [In] ThumbnailOptions flags, out IntPtr phbm);
	}

	internal struct NativeSize
	{
		private int width;

		private int height;

		public int Width
		{
			set
			{
				width = value;
			}
		}

		public int Height
		{
			set
			{
				height = value;
			}
		}
	}

	public struct RGBQUAD
	{
		public byte rgbBlue;

		public byte rgbGreen;

		public byte rgbRed;

		public byte rgbReserved;
	}

	private const string IShellItem2Guid = "7E9FB0D3-919F-4307-AB2E-9B1860310C93";

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern int SHCreateItemFromParsingName([MarshalAs(UnmanagedType.LPWStr)] string path, IntPtr pbc, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IShellItem shellItem);

	[DllImport("gdi32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool DeleteObject(IntPtr hObject);

	public static Bitmap GetThumbnail(string fileName, int width = 1920, int height = 1080, ThumbnailOptions options = ThumbnailOptions.None)
	{
		IntPtr hBitmap = GetHBitmap(Path.GetFullPath(fileName), width, height, options);
		try
		{
			return GetBitmapFromHBitmap(hBitmap);
		}
		finally
		{
			DeleteObject(hBitmap);
		}
	}

	public static Bitmap GetBitmapFromHBitmap(IntPtr nativeHBitmap)
	{
		Bitmap bmp = Image.FromHbitmap(nativeHBitmap);
		if (Image.GetPixelFormatSize(bmp.PixelFormat) < 32)
		{
			return bmp;
		}
		return CreateAlphaBitmap(bmp, PixelFormat.Format32bppArgb);
	}

	public static Bitmap CreateAlphaBitmap(Bitmap srcBitmap, PixelFormat targetPixelFormat)
	{
		Bitmap result = new Bitmap(srcBitmap.Width, srcBitmap.Height, targetPixelFormat);
		Rectangle bmpBounds = new Rectangle(0, 0, srcBitmap.Width, srcBitmap.Height);
		BitmapData srcData = srcBitmap.LockBits(bmpBounds, ImageLockMode.ReadOnly, srcBitmap.PixelFormat);
		bool isAlplaBitmap = false;
		try
		{
			for (int y = 0; y <= srcData.Height - 1; y++)
			{
				for (int x = 0; x <= srcData.Width - 1; x++)
				{
					Color pixelColor = Color.FromArgb(Marshal.ReadInt32(srcData.Scan0, srcData.Stride * y + 4 * x));
					if ((pixelColor.A > 0) & (pixelColor.A < byte.MaxValue))
					{
						isAlplaBitmap = true;
					}
					result.SetPixel(x, y, pixelColor);
				}
			}
		}
		finally
		{
			srcBitmap.UnlockBits(srcData);
		}
		if (isAlplaBitmap)
		{
			return result;
		}
		return srcBitmap;
	}

	private static IntPtr GetHBitmap(string fileName, int width, int height, ThumbnailOptions options)
	{
		Guid shellItem2Guid = new Guid("7E9FB0D3-919F-4307-AB2E-9B1860310C93");
		int retCode = SHCreateItemFromParsingName(fileName, IntPtr.Zero, ref shellItem2Guid, out var nativeShellItem);
		if (retCode != 0)
		{
			throw Marshal.GetExceptionForHR(retCode);
		}
		NativeSize nativeSize = new NativeSize
		{
			Width = width,
			Height = height
		};
		HResult hr = ((IShellItemImageFactory)nativeShellItem).GetImage(nativeSize, options, out var hBitmap);
		Marshal.ReleaseComObject(nativeShellItem);
		if (hr == HResult.Ok)
		{
			return hBitmap;
		}
		throw Marshal.GetExceptionForHR((int)hr);
	}
}
