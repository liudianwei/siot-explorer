using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class MaterialSelectViewModel : AutoScreen
{
	private readonly string TDFillMaterialPath = AppDomain.CurrentDomain.BaseDirectory + "TDFillMaterial";

	public ImagesClass CurrentImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentImage");
			}
		}
	}

	public ObservableCollection<ImagesClass> ImageList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ImageList");
			}
		}
	}

	public MaterialSelectViewModel()
	{
		ImageList = new ObservableCollection<ImagesClass>();
		InitImageList();
	}

	public void InitImageList()
	{
		try
		{
			if (!Directory.Exists(TDFillMaterialPath))
			{
				SYCMessageBox.Show("找不到" + TDFillMaterialPath + "文件夹，窗口将要关闭！");
				SYCLog.Error("InitImageList()找不到" + TDFillMaterialPath + "文件夹,窗口关闭");
				MainWindow.Close();
				return;
			}
			FileInfo[] files = new DirectoryInfo(TDFillMaterialPath).GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage.UriSource = new Uri(fileInfo.FullName, UriKind.RelativeOrAbsolute);
				bitmapImage.EndInit();
				string[] array = fileInfo.Name.Split('.');
				ImageList.Add(new ImagesClass
				{
					ImageName = array[0],
					ImageFullName = fileInfo.Name,
					Uri = bitmapImage
				});
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("InitImageList()初始化图片集合出错", exception);
		}
	}

	public void Confirm()
	{
		RequestClose(true);
	}
}
