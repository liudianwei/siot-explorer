using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Controls;
using System.Windows.Markup;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class SelectPopupViewUCViewModel : Screen
{
	public class RP
	{
		public string Width { get; set; }

		public string Height { get; set; }
	}

	private Canvas CurrentCanvas;

	private IEventAggregator EventAggregator;

	private string Mark;

	private string FilePath;

	public List<ViewInfo> ViewListSum
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ViewListSum");
			}
		}
	}

	public string TagKeyword
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagKeyword");
			}
		}
	}

	public List<ViewInfo> ViewList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ViewList");
			}
		}
	}

	public ViewInfo CurrentView
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentView");
			}
		}
	}

	public SelectPopupViewUCViewModel(IEventAggregator argEventAggregator, string argMark, string argFilePath)
	{
		EventAggregator = argEventAggregator;
		Mark = argMark;
		FilePath = argFilePath;
		LoadViewList();
	}

	public void PublishSelectPopupResultEvent(bool argResult)
	{
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new SelectPopupResultEvent
			{
				Mark = Mark,
				Result = argResult
			});
		}
	}

	public void LoadViewList()
	{
		List<ViewInfo> list = new List<ViewInfo>();
		string[] array = FilePath.Split('\\');
		string text = "";
		for (int i = 0; i < array.Length - 1; i++)
		{
			text = text + array[i] + "//";
		}
		FileInfo[] files = new DirectoryInfo(text).GetFiles();
		if (files.Length != 0)
		{
			FileInfo[] array2 = files;
			foreach (FileInfo fileInfo in array2)
			{
				if (fileInfo.Extension == ".view")
				{
					RP widthHeight = GetWidthHeight(text + fileInfo.Name);
					list.Add(new ViewInfo
					{
						ViewName = fileInfo.Name,
						ViewWidth = widthHeight.Width,
						ViewHeight = widthHeight.Height
					});
				}
			}
		}
		ViewListSum = list;
		ViewList = list;
	}

	public RP GetWidthHeight(string argPath)
	{
		RP rP = new RP();
		ZipHelper zipHelper = new ZipHelper();
		zipHelper.Load(argPath);
		string path = AppDomain.CurrentDomain.BaseDirectory + "/Images";
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using (Stream stream = zipHelper.GetData("image"))
		{
			if (stream != null)
			{
				foreach (ImageItem item in (List<ImageItem>)binaryFormatter.Deserialize(stream))
				{
					string path2 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + item.FileName;
					try
					{
						File.WriteAllBytes(path2, item.DataByte);
					}
					catch (Exception exception)
					{
						if (!File.Exists(path2))
						{
							SYCLog.Error($"复制{item.FileName}图片到Images目录出错", exception);
						}
					}
				}
			}
		}
		using (Stream stream2 = zipHelper.GetData("imagelist"))
		{
			if (stream2 != null)
			{
				foreach (string item2 in (List<string>)binaryFormatter.Deserialize(stream2))
				{
					using Stream stream3 = zipHelper.GetData(item2);
					if (stream3 == null)
					{
						continue;
					}
					ImageItem imageItem = (ImageItem)binaryFormatter.Deserialize(stream3);
					string path3 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + imageItem.FileName;
					try
					{
						File.WriteAllBytes(path3, imageItem.DataByte);
					}
					catch (Exception exception2)
					{
						if (!File.Exists(path3))
						{
							SYCLog.Error($"复制{imageItem.FileName}图片到Images目录出错", exception2);
						}
					}
				}
			}
		}
		new BinaryFormatter();
		using (Stream stream4 = zipHelper.GetData("view"))
		{
			if (stream4 != null)
			{
				CurrentCanvas = XamlReader.Load(stream4) as Canvas;
				rP.Width = CurrentCanvas.Width.ToString();
				rP.Height = CurrentCanvas.Height.ToString();
			}
		}
		return rP;
	}

	public void RefreshTag()
	{
		List<ViewInfo> viewList = new List<ViewInfo>();
		if (!string.IsNullOrEmpty(TagKeyword))
		{
			viewList = ViewListSum.Where((ViewInfo l) => l.ViewName.Contains(TagKeyword)).ToList();
		}
		ViewList = viewList;
	}

	public void DisplayTag()
	{
		ViewList = ViewListSum;
	}

	public void datagrid_SelectionChanged(object sender, SelectedCellsChangedEventArgs e)
	{
		PublishSelectPopupResultEvent(argResult: true);
	}

	public void Save()
	{
		if (CurrentView == null)
		{
			SYCMessageBox.Show("请选择弹出窗口显示监控画面！");
		}
		else
		{
			PublishSelectPopupResultEvent(argResult: true);
		}
	}

	public void Close()
	{
		PublishSelectPopupResultEvent(argResult: false);
	}

	public void DataGridPageName_Ascending()
	{
		IOrderedEnumerable<ViewInfo> collection = from u in ViewList.ToList()
			orderby u.ViewName
			select u;
		ViewList = new List<ViewInfo>(collection);
	}

	public void DataGridPageName_Descending()
	{
		IOrderedEnumerable<ViewInfo> collection = from u in ViewList.ToList()
			orderby u.ViewName descending
			select u;
		ViewList = new List<ViewInfo>(collection);
	}

	public void DataGridPageWidth_Ascending()
	{
		IOrderedEnumerable<ViewInfo> collection = from u in ViewList.ToList()
			orderby u.ViewWidth
			select u;
		ViewList = new List<ViewInfo>(collection);
	}

	public void DataGridPageWidth_Descending()
	{
		IOrderedEnumerable<ViewInfo> collection = from u in ViewList.ToList()
			orderby u.ViewWidth descending
			select u;
		ViewList = new List<ViewInfo>(collection);
	}

	public void DataGridPageHigh_Ascending()
	{
		IOrderedEnumerable<ViewInfo> collection = from u in ViewList.ToList()
			orderby u.ViewHeight
			select u;
		ViewList = new List<ViewInfo>(collection);
	}

	public void DataGridPageHigh_Descending()
	{
		IOrderedEnumerable<ViewInfo> collection = from u in ViewList.ToList()
			orderby u.ViewHeight descending
			select u;
		ViewList = new List<ViewInfo>(collection);
	}
}
