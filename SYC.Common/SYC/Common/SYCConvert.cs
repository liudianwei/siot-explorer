using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SYC.Common;

public static class SYCConvert
{
	public static BitmapImage BitmapToBitmapImage(Bitmap bitmap)
	{
		using MemoryStream stream = new MemoryStream();
		bitmap.Save(stream, ImageFormat.Png);
		stream.Position = 0L;
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.StreamSource = stream;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		return bitmapImage;
	}

	public static Bitmap BitmapImageToBitmap(BitmapImage bitmapImage)
	{
		using MemoryStream outStream = new MemoryStream();
		BmpBitmapEncoder bmpBitmapEncoder = new BmpBitmapEncoder();
		bmpBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapImage));
		bmpBitmapEncoder.Save(outStream);
		return new Bitmap(new Bitmap(outStream));
	}

	public static BitmapImage ConvertRenderTargetBitmapToBitmapImage(RenderTargetBitmap wbm)
	{
		BitmapImage bmp = new BitmapImage();
		using MemoryStream stream = new MemoryStream();
		BmpBitmapEncoder bmpBitmapEncoder = new BmpBitmapEncoder();
		bmpBitmapEncoder.Frames.Add(BitmapFrame.Create(wbm));
		bmpBitmapEncoder.Save(stream);
		bmp.BeginInit();
		bmp.CacheOption = BitmapCacheOption.OnLoad;
		bmp.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
		bmp.StreamSource = new MemoryStream(stream.ToArray());
		bmp.EndInit();
		bmp.Freeze();
		return bmp;
	}

	public static BitmapImage RenderTargetBitmapToBitmapImage(RenderTargetBitmap rtb)
	{
		BitmapImage bitmapImage = new BitmapImage();
		PngBitmapEncoder bitmapEncoder = new PngBitmapEncoder();
		bitmapEncoder.Frames.Add(BitmapFrame.Create(rtb));
		using MemoryStream stream = new MemoryStream();
		bitmapEncoder.Save(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.StreamSource = stream;
		bitmapImage.EndInit();
		return bitmapImage;
	}

	public static Bitmap ImageSourceToBitmap(ImageSource imageSource)
	{
		BitmapSource m = (BitmapSource)imageSource;
		Bitmap bmp = new Bitmap(m.PixelWidth, m.PixelHeight, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
		BitmapData data = bmp.LockBits(new Rectangle(System.Drawing.Point.Empty, bmp.Size), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
		m.CopyPixels(Int32Rect.Empty, data.Scan0, data.Height * data.Stride, data.Stride);
		bmp.UnlockBits(data);
		return bmp;
	}

	public static byte[] BitmapImageToByteArray(BitmapImage bmp)
	{
		byte[] bytearray = null;
		try
		{
			Stream smarket = bmp.StreamSource;
			if (smarket != null && smarket.Length > 0)
			{
				smarket.Position = 0L;
				using BinaryReader br = new BinaryReader(smarket);
				bytearray = br.ReadBytes((int)smarket.Length);
			}
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		return bytearray;
	}

	public static BitmapImage ByteArrayToBitmapImage(byte[] array)
	{
		using MemoryStream ms = new MemoryStream(array);
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.StreamSource = ms;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		return bitmapImage;
	}

	public static Bitmap ConvertByteArrayToBitmap(byte[] bytes)
	{
		Bitmap img = null;
		try
		{
			if (bytes != null && bytes.Length != 0)
			{
				img = new Bitmap(new MemoryStream(bytes));
			}
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		return img;
	}

	public static byte[] BitmapToByteArray(Bitmap bitmap, ImageFormat argImageFormat)
	{
		byte[] bytearray = null;
		try
		{
			using MemoryStream ms = new MemoryStream();
			bitmap.Save(ms, argImageFormat);
			bytearray = ms.GetBuffer();
			ms.Close();
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		return bytearray;
	}

	public static byte[] StreamToBytes(Stream stream)
	{
		stream.Flush();
		stream.Seek(0L, SeekOrigin.Begin);
		byte[] bytes = new byte[stream.Length];
		stream.Read(bytes, 0, bytes.Length);
		stream.Seek(0L, SeekOrigin.Begin);
		return bytes;
	}

	public static Stream BytesToStream(byte[] bytes)
	{
		MemoryStream memoryStream = new MemoryStream(bytes);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	public static Stream StringToStream(string str)
	{
		MemoryStream memoryStream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(memoryStream);
		streamWriter.Write(str);
		streamWriter.Flush();
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	public static string StreamToString(Stream stream)
	{
		stream.Flush();
		stream.Seek(0L, SeekOrigin.Begin);
		return new StreamReader(stream).ReadToEnd();
	}

	public static string BytesToString(byte[] bytes)
	{
		return Encoding.UTF8.GetString(bytes);
	}

	public static byte[] StringToBytes(string str)
	{
		return Encoding.UTF8.GetBytes(str);
	}

	public static void SaveBitmapImageIntoFile(BitmapImage bitmapImage, string filePath)
	{
		BitmapEncoder encoder = new PngBitmapEncoder();
		encoder.Frames.Add(BitmapFrame.Create(bitmapImage));
		using FileStream fileStream = new FileStream(filePath, FileMode.Create);
		encoder.Save(fileStream);
	}

	public static void SaveBitmapIntoFile(Bitmap bitmap, string filePath)
	{
		using MemoryStream stream = new MemoryStream();
		bitmap.Save(stream, ImageFormat.Png);
		stream.Position = 0L;
		BitmapEncoder encoder = new PngBitmapEncoder();
		encoder.Frames.Add(BitmapFrame.Create(stream));
		using FileStream fileStream = new FileStream(filePath, FileMode.Create);
		encoder.Save(fileStream);
	}
}
