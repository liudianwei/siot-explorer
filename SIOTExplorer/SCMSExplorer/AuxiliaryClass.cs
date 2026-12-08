using System;
using System.Windows.Media.Imaging;
using SYC.LogToFile;

namespace SCMSExplorer;

public class AuxiliaryClass
{
	public static BitmapImage GetBitmapImage(string argName, string argCatalog = null)
	{
		try
		{
			string empty = string.Empty;
			empty = ((!string.IsNullOrEmpty(argCatalog)) ? ("pack://application:,,,/Image/" + argCatalog + "/" + argName) : ("pack://application:,,,/Image/" + argName));
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.UriSource = new Uri(empty);
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		catch (Exception exception)
		{
			SYCLog.Error($"构造{argName}图片BitmapImage失败", exception);
			return null;
		}
	}
}
