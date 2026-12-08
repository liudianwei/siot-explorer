using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Win32;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class ImageManageViewModel : AutoScreen
{
	public ImageInfo CurrentImage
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

	public ObservableCollection<ImageInfo> ImageList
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

	public ImageManageViewModel()
	{
		RefreshImageList();
	}

	public void RefreshImageList()
	{
		ImageList = new ObservableCollection<ImageInfo>(DevelopmentViewModel.CurrentDesignerViewModel.ImageList);
	}

	public void AddImage()
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + "/Images";
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "选择文件";
		openFileDialog.Filter = "所有文件|*.*";
		openFileDialog.FileName = string.Empty;
		openFileDialog.Multiselect = true;
		openFileDialog.FilterIndex = 1;
		openFileDialog.RestoreDirectory = true;
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		string[] fileNames = openFileDialog.FileNames;
		List<string> list = new List<string>();
		string[] array = fileNames;
		foreach (string text in array)
		{
			string fileName = Path.GetFileNameWithoutExtension(text);
			if (ImageList.SingleOrDefault((ImageInfo l) => l.ImageName == fileName) != null)
			{
				SYCMessageBox.Show($"项目已经存在<{fileName}>图片，已取消此图片导入！");
				continue;
			}
			if (list.SingleOrDefault((string l) => l == fileName) != null)
			{
				SYCMessageBox.Show($"项目已经存在<{fileName}>图片，已取消此图片导入！");
				continue;
			}
			string fileName2 = Path.GetFileName(text);
			string text2 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + fileName2;
			try
			{
				File.Copy(text, text2, overwrite: true);
			}
			catch (Exception exception)
			{
				if (!File.Exists(text2))
				{
					SYCLog.Error($"复制{text}图片到{text2}失败，已取消此文件导入", exception);
					SYCMessageBox.Show($"导入<{fileName}>文件失败，已取消此文件导入");
					continue;
				}
			}
			try
			{
				Bitmap bitmap = new Bitmap(text2);
				string uri = "pack://siteoforigin:,,,/Images/" + fileName2;
				ImageInfo item = new ImageInfo
				{
					ImageName = fileName,
					FileName = fileName2,
					Uri = uri,
					Bitmap = bitmap
				};
				DevelopmentViewModel.CurrentDesignerViewModel.ImageList.Add(item);
				list.Add(fileName);
			}
			catch
			{
				SYCLog.InfoFormatted("导入的<{0}>文件不属于图片类型，已取消此文件导入", fileName);
				SYCMessageBox.Show($"导入的<{fileName}>文件不属于图片类型，已取消此文件导入！");
			}
		}
		RefreshImageList();
	}

	public void DeleteImage()
	{
		if (CurrentImage == null)
		{
			return;
		}
		int num = 0;
		num = DevelopmentViewModel.CurrentDesignerViewModel.GetFrameworkElementImageRef(CurrentImage.ImageName);
		if (num > 0)
		{
			SYCMessageBox.Show($"<{CurrentImage.ImageName}>图片资源在界面上使用了<{num}>次，请先清除该图片的引用！");
			return;
		}
		ImageInfo imageInfo = DevelopmentViewModel.CurrentDesignerViewModel.ImageList.SingleOrDefault((ImageInfo l) => l.ImageName == CurrentImage.ImageName);
		if (imageInfo != null)
		{
			if (imageInfo.Bitmap != null)
			{
				imageInfo.Bitmap.Dispose();
				imageInfo.Bitmap = null;
			}
			imageInfo.Uri = null;
			DevelopmentViewModel.CurrentDesignerViewModel.ImageList.Remove(imageInfo);
		}
		RefreshImageList();
	}

	public void Confirm()
	{
		RequestClose(true);
	}
}
