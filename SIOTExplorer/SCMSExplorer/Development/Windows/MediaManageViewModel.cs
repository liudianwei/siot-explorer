using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Win32;
using SCMSExplorer.Pages;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.ProgressBar;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class MediaManageViewModel : AutoScreen
{
	public MediaInfo CurrentMedia
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentMedia");
			}
		}
	}

	public ObservableCollection<MediaInfo> MediaList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("MediaList");
			}
		}
	}

	public MediaManageViewModel()
	{
		RefreshMediaList();
	}

	public static List<MediaInfo> GetMediaList()
	{
		List<MediaInfo> list = new List<MediaInfo>();
		string fileName = DevelopmentViewModel.CurrentDesignerViewModel.FileName;
		string path = ShellViewModel.ProjectPath + "/Medias";
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		string text = AppDomain.CurrentDomain.BaseDirectory + "./Medias/" + fileName;
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		foreach (FileInfo item2 in FileHelper.GetFile(path, ".*"))
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item2.FullName);
			string fileName2 = Path.GetFileName(item2.FullName);
			string text2 = ShellViewModel.ProjectPath + "/Medias/" + fileName2;
			try
			{
				string text3 = text + "/" + fileNameWithoutExtension + ".png";
				Bitmap bitmap = null;
				if (!File.Exists(text3))
				{
					bitmap = WindowsThumbnailProvider.GetThumbnail(text2);
					try
					{
						SYCConvert.SaveBitmapIntoFile(bitmap, text3);
					}
					catch (Exception exception)
					{
						if (!File.Exists(text2))
						{
							SYCLog.Error($"视频【{text2}】获取缩略图出错！", exception);
							continue;
						}
					}
				}
				string uri = "pack://siteoforigin:,,,/Medias/" + fileName + "/" + fileNameWithoutExtension + ".png";
				MediaInfo item = new MediaInfo
				{
					MediaName = fileNameWithoutExtension,
					FileName = fileName2,
					Uri = uri,
					Bitmap = bitmap
				};
				list.Add(item);
			}
			catch
			{
				SYCLog.InfoFormatted("<{0}>文件不属于视频类型，已取消此文件加载", fileNameWithoutExtension);
			}
		}
		return list;
	}

	public void RefreshMediaList()
	{
		List<MediaInfo> mediaList = GetMediaList();
		DevelopmentViewModel.CurrentDesignerViewModel.MediaList = mediaList;
		MediaList = new ObservableCollection<MediaInfo>(mediaList);
	}

	public void AddMedia()
	{
		string fileName = DevelopmentViewModel.CurrentDesignerViewModel.FileName;
		string path = AppDomain.CurrentDomain.BaseDirectory + "/Medias/" + fileName;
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
		SYCProgressBar.Show(() =>
		{
			string[] fileNames = openFileDialog.FileNames;
			foreach (string text in fileNames)
			{
				string fileName2 = Path.GetFileNameWithoutExtension(text);
				if (MediaList.SingleOrDefault((MediaInfo l) => l.MediaName == fileName2) != null)
				{
					SYCMessageBox.Show($"项目已经存在<{fileName2}>视频，已取消此视频导入！");
				}
				else
				{
					string fileName3 = Path.GetFileName(text);
					string text2 = ShellViewModel.ProjectPath + "/Medias/" + fileName3;
					try
					{
						File.Copy(text, text2, overwrite: true);
					}
					catch (Exception exception)
					{
						if (!File.Exists(text2))
						{
							SYCLog.Error($"复制{text}视频到{text2}失败，已取消此文件导入", exception);
							SYCMessageBox.Show($"导入<{fileName2}>文件失败，已取消此文件导入");
						}
					}
				}
			}
			return true;
		}, "导入视频中...");
		RefreshMediaList();
	}

	public void DeleteMedia()
	{
		if (CurrentMedia == null)
		{
			return;
		}
		int num = 0;
		num = DevelopmentViewModel.CurrentDesignerViewModel.GetFrameworkElementMediaRef(CurrentMedia.MediaName);
		if (num > 0)
		{
			SYCMessageBox.Show($"<{CurrentMedia.MediaName}>视频资源在界面上使用了<{num}>次，请先清除该视频的引用！");
			return;
		}
		MediaInfo mediaInfo = MediaList.SingleOrDefault((MediaInfo l) => l.MediaName == CurrentMedia.MediaName);
		if (mediaInfo != null)
		{
			string text = ShellViewModel.ProjectPath + "/Medias/" + mediaInfo.FileName;
			try
			{
				File.Delete(text);
			}
			catch (Exception exception)
			{
				SYCLog.Error($"删除视频【{text}】出错！", exception);
			}
			if (mediaInfo.Bitmap != null)
			{
				mediaInfo.Bitmap.Dispose();
				mediaInfo.Bitmap = null;
			}
			mediaInfo.Uri = null;
			MediaList.Remove(mediaInfo);
		}
		RefreshMediaList();
	}

	public void Confirm()
	{
		RequestClose(true);
	}
}
