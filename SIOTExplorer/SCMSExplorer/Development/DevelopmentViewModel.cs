using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using SCMSExplorer.Development.Windows;
using SCMSExplorer.Pages;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development;

public class DevelopmentViewModel : Screen
{
	private Window MainWindow;

	public string DevelopmentFolder;

	private ObservableCollection<TabItem> m_tabItemList = new ObservableCollection<TabItem>();

	private int m_tabItemSelectedIndex = -1;

	private string CurrentTabItemHeader;

	public static DesignerViewModel CurrentDesignerViewModel;

	public static DesignerViewModel SourceDesignerViewModel;

	private string m_DisplayZoomLevel;

	private bool CanCombine;

	private bool CanSplit;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private Dictionary<string, BitmapImage> bitmapImages = new Dictionary<string, BitmapImage>();

	public Border border;

	public ObservableCollection<TabItem> TabItemList
	{
		get
		{
			return m_tabItemList;
		}
		set
		{
			if (m_tabItemList != value)
			{
				m_tabItemList = value;
			}
			OnPropertyChanged("TabItemList");
		}
	}

	public int TabItemSelectedIndex
	{
		get
		{
			return m_tabItemSelectedIndex;
		}
		set
		{
			if (m_tabItemSelectedIndex != value)
			{
				m_tabItemSelectedIndex = value;
				OnPropertyChanged("TabItemSelectedIndex");
				RefreshCurrentDesignerViewModel();
			}
		}
	}

	public ToolBoxViewModel ToolBoxViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ToolBoxViewModel");
			}
		}
	}

	public static EditorViewModel EditorViewModel { get; set; }

	public bool FocusCursor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("FocusCursor");
			}
		}
	}

	public double ZoomLevel
	{
		get
		{
			return (CurrentDesignerViewModel?.ViewZoomLevel ?? 1.0) * 100.0;
		}
		set
		{
			if (ZoomLevel == value)
			{
				return;
			}
			if (CurrentDesignerViewModel != null)
			{
				double num;
				if (value < 10.0)
				{
					num = 10.0;
				}
				else
				{
					num = ((value > 200.0) ? 200.0 : value);
				}
				if (ZoomLevel != num)
				{
					CurrentDesignerViewModel.ViewZoomLevel = num / 100.0;
					CurrentDesignerViewModel.UpdateDisplayZoomView(FocusCursor);
				}
			}
			OnPropertyChanged("ZoomLevel");
		}
	}

	public string DisplayZoomLevel
	{
		get
		{
			return m_DisplayZoomLevel;
		}
		set
		{
			if (!string.Equals(m_DisplayZoomLevel, value, StringComparison.Ordinal))
			{
				if (double.TryParse(value.TrimEnd('%'), out var result))
				{
					ZoomLevel = result;
				}
				SetAndNotify(ref m_DisplayZoomLevel, value, "DisplayZoomLevel");
				OnPropertyChanged("DisplayZoomLevel");
			}
		}
	}

	public string[] DisplayZoomLevels => new string[10] { "10%", "25%", "33%", "50%", "65%", "80%", "100%", "125%", "150%", "200%" };

	public ImageSource TopImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TopImageSource");
			}
		}
	}

	public bool CanSetTop
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetTop");
			}
		}
	}

	public ImageSource BottomImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("BottomImageSource");
			}
		}
	}

	public bool CanSetBottom
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetBottom");
			}
		}
	}

	public ImageSource LeftAlignmentImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("LeftAlignmentImageSource");
			}
		}
	}

	public bool CanSetLeftAlignment
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetLeftAlignment");
			}
		}
	}

	public ImageSource VerticalAlignmentCenterImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("VerticalAlignmentCenterImageSource");
			}
		}
	}

	public bool CanSetVerticalAlignmentCenter
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetVerticalAlignmentCenter");
			}
		}
	}

	public ImageSource RightAlignmentImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("RightAlignmentImageSource");
			}
		}
	}

	public bool CanSetRightAlignment
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetRightAlignment");
			}
		}
	}

	public ImageSource TopAlignmentImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TopAlignmentImageSource");
			}
		}
	}

	public bool CanSetTopAlignment
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetTopAlignment");
			}
		}
	}

	public ImageSource HorizontalAlignmentCenterImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HorizontalAlignmentCenterImageSource");
			}
		}
	}

	public bool CanSetHorizontalAlignmentCenter
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetHorizontalAlignmentCenter");
			}
		}
	}

	public ImageSource BottomAlignmentImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("BottomAlignmentImageSource");
			}
		}
	}

	public bool CanSetBottomAlignment
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetBottomAlignment");
			}
		}
	}

	public ImageSource HorizontalAlignmentDistributionImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HorizontalAlignmentDistributionImageSource");
			}
		}
	}

	public bool CanSetHorizontalAlignmentDistribution
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetHorizontalAlignmentDistribution");
			}
		}
	}

	public ImageSource VerticalAlignmentDistributionImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("VerticalAlignmentDistributionImageSource");
			}
		}
	}

	public bool CanSetVerticalAlignmentDistribution
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetVerticalAlignmentDistribution");
			}
		}
	}

	public ImageSource LeftRightAlignmentImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("LeftRightAlignmentImageSource");
			}
		}
	}

	public bool CanSetLeftRightAlignment
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetLeftRightAlignment");
			}
		}
	}

	public ImageSource TopBottomAlignmentImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TopBottomAlignmentImageSource");
			}
		}
	}

	public bool CanSetTopBottomAlignment
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanSetTopBottomAlignment");
			}
		}
	}

	public void UpdateDisplayZoomLevel()
	{
		DisplayZoomLevel = $"{ZoomLevel}%";
		if (ZoomLevel == 100.0)
		{
			CurrentDesignerViewModel?.UpdateDisplayZoomView(FocusCursor);
		}
	}

	public DevelopmentViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argDevelopmentFolder)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		ToolBoxViewModel = new ToolBoxViewModel(EventAggregator);
		EditorViewModel = new EditorViewModel(WindowManager, ViewManager, EventAggregator);
		DevelopmentFolder = argDevelopmentFolder;
	}

	public void ToolBoxContentControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender is ContentControl contentControl)
		{
			ToolBoxView toolBoxView = new ToolBoxView();
			ViewManager.BindViewToModel(toolBoxView, ToolBoxViewModel);
			contentControl.Content = toolBoxView;
		}
	}

	public void EditorContentControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender is ContentControl contentControl)
		{
			EditorView editorView = new EditorView();
			ViewManager.BindViewToModel(editorView, EditorViewModel);
			contentControl.Content = editorView;
		}
	}

	public void CloseTabItem(object sender, RoutedEventArgs e)
	{
		string text = (sender as Button).Tag.ToString();
		DesignerViewModel designerViewModel = null;
		foreach (TabItem tabItem in TabItemList)
		{
			if (tabItem.Header.ToString() == text)
			{
				designerViewModel = (tabItem.Content as DesignerView).DataContext as DesignerViewModel;
				designerViewModel.OnCanCombine -= dv_CanCombine;
				designerViewModel.OnCanSplit -= dv_CanSplit;
				designerViewModel.OnSelectAmount -= dv_SelectAmount;
				break;
			}
		}
		if (designerViewModel != null)
		{
			Remove(designerViewModel);
		}
		else
		{
			SYCMessageBox.Show($"未知错误，<{text}>界面关闭失败！");
		}
	}

	public void AddTabItem(TabItem argTabItem)
	{
		TabItemList.Add(argTabItem);
		TabItemSelectedIndex = TabItemList.Count - 1;
	}

	public void RemoveTabItem(string argHeader)
	{
		foreach (TabItem tabItem in TabItemList)
		{
			if (tabItem.Header.ToString() == argHeader)
			{
				TabItemList.Remove(tabItem);
				break;
			}
		}
	}

	public bool SetTabItemActivate(string argHeader)
	{
		int num = 0;
		bool result = false;
		foreach (TabItem tabItem in TabItemList)
		{
			if (tabItem.Header.ToString() == argHeader)
			{
				TabItemSelectedIndex = num;
				result = true;
				break;
			}
			num++;
		}
		return result;
	}

	public bool HasTabItem(string argHeader)
	{
		bool result = false;
		foreach (TabItem tabItem in TabItemList)
		{
			if (tabItem.Header.ToString() == argHeader)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void RefreshCurrentDesignerViewModel()
	{
		if (TabItemList == null)
		{
			CurrentDesignerViewModel = null;
			return;
		}
		int count = TabItemList.Count;
		if (count > 0 && count > TabItemSelectedIndex && TabItemSelectedIndex >= 0)
		{
			if (CurrentDesignerViewModel != null)
			{
				CurrentDesignerViewModel.ClearContentControlList();
			}
			TabItem tabItem = TabItemList[TabItemSelectedIndex];
			CurrentTabItemHeader = tabItem.Header.ToString();
			CurrentDesignerViewModel = (tabItem.Content as DesignerView).DataContext as DesignerViewModel;
			CurrentDesignerViewModel.InitCanCombineSplit();
			EditorViewModel.HideEditor();
		}
		else
		{
			CurrentDesignerViewModel = null;
		}
		UpdateDisplayZoomLevel();
		UpdateAlignment(0);
	}

	public void AddView(string argSaveFilePath, string argSourceFilePath = null, bool argHasModified = true)
	{
		TabItem tabItem = new TabItem();
		string argFileName = (string)(tabItem.Header = Path.GetFileNameWithoutExtension(argSaveFilePath));
		DesignerViewModel designerViewModel = ((!string.IsNullOrEmpty(argSourceFilePath)) ? new DesignerViewModel(WindowManager, ViewManager, EventAggregator, argFileName, argSourceFilePath, argSaveFilePath, argHasModified) : new DesignerViewModel(WindowManager, ViewManager, EventAggregator, argFileName, argSaveFilePath, argHasModified));
		DesignerView designerView = new DesignerView();
		designerViewModel.OnCanCombine += dv_CanCombine;
		designerViewModel.OnCanSplit += dv_CanSplit;
		designerViewModel.OnSelectAmount += dv_SelectAmount;
		ViewManager.BindViewToModel(designerView, designerViewModel);
		tabItem.Content = designerView;
		AddTabItem(tabItem);
		ViewManageViewModel.RefreshViews();
	}

	public void AddView(string argSaveFilePath, int argHeight, int argWidth, Brush argBrush, bool argHasModified = true)
	{
		TabItem tabItem = new TabItem();
		string argFileName = (string)(tabItem.Header = Path.GetFileNameWithoutExtension(argSaveFilePath));
		if (!string.IsNullOrEmpty(argSaveFilePath))
		{
			DesignerViewModel designerViewModel = new DesignerViewModel(WindowManager, ViewManager, EventAggregator, argFileName, argSaveFilePath, argHeight, argWidth, argBrush, argHasModified);
			DesignerView designerView = new DesignerView();
			designerViewModel.OnCanCombine += dv_CanCombine;
			designerViewModel.OnCanSplit += dv_CanSplit;
			designerViewModel.OnSelectAmount += dv_SelectAmount;
			ViewManager.BindViewToModel(designerView, designerViewModel);
			tabItem.Content = designerView;
			AddTabItem(tabItem);
			ViewManageViewModel.RefreshViews();
		}
	}

	public void Remove(DesignerViewModel argDesignerViewModel)
	{
		if (argDesignerViewModel == null)
		{
			return;
		}
		string fileName = argDesignerViewModel.FileName;
		if (argDesignerViewModel.ModifiedState)
		{
			switch (SYCMessageBox.Show($"<{fileName}>界面内容已修改,是否保存？", "提示", MessageBoxButton.YesNoCancel, MessageBoxImage.Asterisk))
			{
			case MessageBoxResult.Yes:
				if (!argDesignerViewModel.SaveView())
				{
					SYCMessageBox.Show($"<{fileName}>界面保存失败！");
					return;
				}
				break;
			case MessageBoxResult.Cancel:
				return;
			}
		}
		RemoveTabItem(fileName);
		ViewManageViewModel.RefreshViews(argRefreshFolderMark: true);
	}

	public bool SaveAllFailStop()
	{
		bool result = true;
		foreach (TabItem tabItem in TabItemList)
		{
			if (!((tabItem.Content as DesignerView).DataContext as DesignerViewModel).SaveView())
			{
				SYCMessageBox.Show($"<{tabItem.Header.ToString()}>界面保存失败！");
				result = false;
				break;
			}
		}
		return result;
	}

	public void NewView()
	{
		ViewViewModel viewViewModel = new ViewViewModel(DevelopmentFolder, 1);
		if (WindowManager.ShowDialog(viewViewModel) ?? true)
		{
			int height = viewViewModel.GetHeight();
			int width = viewViewModel.GetWidth();
			string argSaveFilePath = DevelopmentFolder + viewViewModel.CurrentViewName + ".view";
			AddView(argSaveFilePath, height, width, viewViewModel.BackgroundColor);
			ViewManageViewModel.ViewList.Add(new View
			{
				Name = viewViewModel.CurrentViewName
			});
			ViewManageViewModel.RefreshViews();
		}
	}

	public void OpenView()
	{
		string text = FileHelper.OpenFileDialog("view|*.view");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
		string text2 = DevelopmentFolder + fileNameWithoutExtension + ".view";
		if (text == text2)
		{
			if (!SetTabItemActivate(fileNameWithoutExtension))
			{
				AddView(text2, null, argHasModified: false);
				string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(text2);
				ViewManageViewModel.ViewList.Add(new View
				{
					Name = fileNameWithoutExtension2,
					UpdateTime = FileHelper.GetFileUpdateTime(text2)
				});
				ViewManageViewModel.RefreshViews();
			}
		}
		else if (!File.Exists(text2))
		{
			AddView(text2, text);
			string fileNameWithoutExtension3 = Path.GetFileNameWithoutExtension(text2);
			ViewManageViewModel.ViewList.Add(new View
			{
				Name = fileNameWithoutExtension3,
				UpdateTime = FileHelper.GetFileUpdateTime(text2)
			});
			ViewManageViewModel.RefreshViews();
		}
		else
		{
			SYCMessageBox.Show($"操作无效，工程目录<{DevelopmentFolder}>已存在<{fileNameWithoutExtension}>的界面！", "提示", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void CloseView()
	{
		if (CurrentDesignerViewModel == null)
		{
			return;
		}
		if (CurrentDesignerViewModel.ModifiedState)
		{
			switch (SYCMessageBox.Show($"界面内容已修改,是否保存？", "提示", MessageBoxButton.YesNoCancel, MessageBoxImage.Asterisk))
			{
			case MessageBoxResult.Yes:
				CurrentDesignerViewModel.SaveView();
				break;
			case MessageBoxResult.Cancel:
				return;
			}
		}
		Remove(CurrentDesignerViewModel);
	}

	public void CloseAll()
	{
		foreach (TabItem tabItem in TabItemList)
		{
			if (!((tabItem.Content as DesignerView).DataContext as DesignerViewModel).ModifiedState)
			{
				continue;
			}
			switch (SYCMessageBox.Show($"存在界面内容已修改,是否全部保存？", "提示", MessageBoxButton.YesNoCancel, MessageBoxImage.Asterisk))
			{
			case MessageBoxResult.Yes:
				if (SaveAllFailStop())
				{
					continue;
				}
				return;
			case MessageBoxResult.Cancel:
				return;
			}
			break;
		}
		TabItemList.Clear();
		ViewManageViewModel.RefreshViews(argRefreshFolderMark: true);
	}

	public void SaveView()
	{
		if (CurrentDesignerViewModel != null)
		{
			if (CurrentDesignerViewModel.SaveView())
			{
				SYCMessageBox.Show($"<{CurrentTabItemHeader}>界面保存成功！");
			}
			else
			{
				SYCMessageBox.Show($"<{CurrentTabItemHeader}>界面保存失败！");
			}
		}
	}

	public void SaveAs()
	{
		if (CurrentDesignerViewModel == null)
		{
			return;
		}
		string text = FileHelper.SaveFileDialog("view|*.view");
		if (!string.IsNullOrEmpty(text))
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
			if (string.IsNullOrEmpty(fileNameWithoutExtension))
			{
				SYCMessageBox.Show("界面名称不能为空");
			}
			else if (!Regex.IsMatch(fileNameWithoutExtension, "^(?!_)(?!.*?_$)[a-zA-Z0-9_\\u4e00-\\u9fa5]{1,50}$"))
			{
				SYCMessageBox.Show("抱歉，界面名称只能含有1-50个汉字、数字、字母、下划线，且不能以下划线开头和结尾!");
			}
			else if (CurrentDesignerViewModel.SaveAs(text))
			{
				SYCMessageBox.Show($"另存<{text}>界面成功！");
			}
			else
			{
				SYCMessageBox.Show($"另存<{text}>界面失败！");
			}
		}
	}

	public void SaveAll()
	{
		bool flag = true;
		foreach (TabItem tabItem in TabItemList)
		{
			if (!((tabItem.Content as DesignerView).DataContext as DesignerViewModel).SaveView())
			{
				SYCMessageBox.Show($"<{tabItem.Header.ToString()}>界面保存失败！");
				flag = false;
			}
		}
		if (flag)
		{
			SYCMessageBox.Show($"保存全部界面成功！");
		}
	}

	public void Copy()
	{
		if (CurrentDesignerViewModel != null)
		{
			if (CurrentDesignerViewModel.ContentControlList != null && CurrentDesignerViewModel.ContentControlList.Count == 0)
			{
				SYCMessageBox.Show("操作无效，未选择复制的控件！");
			}
			else
			{
				CurrentDesignerViewModel.Copy();
			}
		}
	}

	public void Paste()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.Paste();
		}
	}

	public void Cut()
	{
		if (CurrentDesignerViewModel != null)
		{
			if (CurrentDesignerViewModel.ContentControlList != null && CurrentDesignerViewModel.ContentControlList.Count == 0)
			{
				SYCMessageBox.Show("操作无效，未选择剪切的控件！");
			}
			else if (SYCMessageBox.Show("是否确定剪切控件，以及删除控件相关配置信息？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.No)
			{
				CurrentDesignerViewModel.Cut();
			}
		}
	}

	public void Redo()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.Redo();
		}
	}

	public void Undo()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.Undo();
		}
	}

	public void SetTop()
	{
		if (CurrentDesignerViewModel != null)
		{
			if (CurrentDesignerViewModel.ContentControlList != null && CurrentDesignerViewModel.ContentControlList.Count == 0)
			{
				SYCMessageBox.Show("操作无效，未选择置顶的控件！");
			}
			else
			{
				CurrentDesignerViewModel.SetTop();
			}
		}
	}

	public void SetBottom()
	{
		if (CurrentDesignerViewModel != null)
		{
			if (CurrentDesignerViewModel.ContentControlList != null && CurrentDesignerViewModel.ContentControlList.Count == 0)
			{
				SYCMessageBox.Show("操作无效，未选择置底的控件！", "提示");
			}
			else
			{
				CurrentDesignerViewModel.SetBottom();
			}
		}
	}

	public void SetLeftAlignment()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetLeftAlignment();
		}
	}

	public void SetRightAlignment()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetRightAlignment();
		}
	}

	public void SetLeftRightAlignment()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetLeftRightAlignment();
		}
	}

	public void SetTopAlignment()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetTopAlignment();
		}
	}

	public void SetBottomAlignment()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetBottomAlignment();
		}
	}

	public void SetTopBottomAlignment()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetTopBottomAlignment();
		}
	}

	public void SetHorizontalAlignmentCenter()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetHorizontalAlignmentCenter();
		}
	}

	public void SetVerticalAlignmentCenter()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetVerticalAlignmentCenter();
		}
	}

	public void SetHorizontalAlignmentDistribution()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetHorizontalAlignmentDistribution();
		}
	}

	public void SetVerticalAlignmentDistribution()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetVerticalAlignmentDistribution();
		}
	}

	public void SetTagReplace()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetTagReplace();
		}
	}

	private void dv_CanCombine(object sender, CanDoEventArgs e)
	{
		CanCombine = e.CanDo;
	}

	private void dv_CanSplit(object sender, CanDoEventArgs e)
	{
		CanSplit = e.CanDo;
	}

	public BitmapImage GetBitmapImage(string argName, string argCatalog = "ToolMenu")
	{
		if (bitmapImages.ContainsKey(argName))
		{
			return bitmapImages[argName];
		}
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
			bitmapImages[argName] = bitmapImage;
			return bitmapImage;
		}
		catch (Exception exception)
		{
			SYCLog.Error($"构造{argName}图片BitmapImage失败", exception);
			return null;
		}
	}

	private void UpdateSetTop(bool argValue)
	{
		CanSetTop = argValue;
		if (CanSetTop)
		{
			TopImageSource = GetBitmapImage("TopFloor.png");
		}
		else
		{
			TopImageSource = GetBitmapImage("UnTopFloor.png");
		}
	}

	private void UpdateSetBottom(bool argValue)
	{
		CanSetBottom = argValue;
		if (CanSetBottom)
		{
			BottomImageSource = GetBitmapImage("Bottom.png");
		}
		else
		{
			BottomImageSource = GetBitmapImage("UnBottom.png");
		}
	}

	private void UpdateSetLeftAlignment(bool argValue)
	{
		CanSetLeftAlignment = argValue;
		if (CanSetLeftAlignment)
		{
			LeftAlignmentImageSource = GetBitmapImage("LeftAlignment.png");
		}
		else
		{
			LeftAlignmentImageSource = GetBitmapImage("UnLeftAlignment.png");
		}
	}

	private void UpdateSetVerticalAlignmentCenter(bool argValue)
	{
		CanSetVerticalAlignmentCenter = argValue;
		if (CanSetVerticalAlignmentCenter)
		{
			VerticalAlignmentCenterImageSource = GetBitmapImage("Horizontally.png");
		}
		else
		{
			VerticalAlignmentCenterImageSource = GetBitmapImage("UnHorizontally.png");
		}
	}

	private void UpdateSetRightAlignment(bool argValue)
	{
		CanSetRightAlignment = argValue;
		if (CanSetRightAlignment)
		{
			RightAlignmentImageSource = GetBitmapImage("RightAlignment.png");
		}
		else
		{
			RightAlignmentImageSource = GetBitmapImage("UnRightAlignment.png");
		}
	}

	private void UpdateSetTopAlignment(bool argValue)
	{
		CanSetTopAlignment = argValue;
		if (CanSetTopAlignment)
		{
			TopAlignmentImageSource = GetBitmapImage("AlignTop.png");
		}
		else
		{
			TopAlignmentImageSource = GetBitmapImage("UnAlignTop.png");
		}
	}

	private void UpdateSetHorizontalAlignmentCenter(bool argValue)
	{
		CanSetHorizontalAlignmentCenter = argValue;
		if (CanSetHorizontalAlignmentCenter)
		{
			HorizontalAlignmentCenterImageSource = GetBitmapImage("VerticalCenter.png");
		}
		else
		{
			HorizontalAlignmentCenterImageSource = GetBitmapImage("UnVerticalCenter.png");
		}
	}

	private void UpdateSetBottomAlignment(bool argValue)
	{
		CanSetBottomAlignment = argValue;
		if (CanSetBottomAlignment)
		{
			BottomAlignmentImageSource = GetBitmapImage("AlignBottom.png");
		}
		else
		{
			BottomAlignmentImageSource = GetBitmapImage("UnAlignBottom.png");
		}
	}

	private void UpdateSetHorizontalAlignmentDistribution(bool argValue)
	{
		CanSetHorizontalAlignmentDistribution = argValue;
		if (CanSetHorizontalAlignmentDistribution)
		{
			HorizontalAlignmentDistributionImageSource = GetBitmapImage("HorizontalDistribution.png");
		}
		else
		{
			HorizontalAlignmentDistributionImageSource = GetBitmapImage("UnHorizontalDistribution.png");
		}
	}

	private void UpdateSetVerticalAlignmentDistribution(bool argValue)
	{
		CanSetVerticalAlignmentDistribution = argValue;
		if (CanSetVerticalAlignmentDistribution)
		{
			VerticalAlignmentDistributionImageSource = GetBitmapImage("VerticalDistribution.png");
		}
		else
		{
			VerticalAlignmentDistributionImageSource = GetBitmapImage("UnVerticalDistribution.png");
		}
	}

	private void UpdateSetLeftRightAlignment(bool argValue)
	{
		CanSetLeftRightAlignment = argValue;
		if (CanSetLeftRightAlignment)
		{
			LeftRightAlignmentImageSource = GetBitmapImage("Justified.png");
		}
		else
		{
			LeftRightAlignmentImageSource = GetBitmapImage("UnJustified.png");
		}
	}

	private void UpdateSetTopBottomAlignment(bool argValue)
	{
		CanSetTopBottomAlignment = argValue;
		if (CanSetTopBottomAlignment)
		{
			TopBottomAlignmentImageSource = GetBitmapImage("UpAndDownAlignment.png");
		}
		else
		{
			TopBottomAlignmentImageSource = GetBitmapImage("UnUpAndDownAlignment.png");
		}
	}

	private void UpdateAlignment(int argAmount)
	{
		switch (argAmount)
		{
		case 0:
			UpdateSetTop(argValue: false);
			UpdateSetBottom(argValue: false);
			UpdateSetLeftAlignment(argValue: false);
			UpdateSetVerticalAlignmentCenter(argValue: false);
			UpdateSetRightAlignment(argValue: false);
			UpdateSetTopAlignment(argValue: false);
			UpdateSetHorizontalAlignmentCenter(argValue: false);
			UpdateSetBottomAlignment(argValue: false);
			UpdateSetHorizontalAlignmentDistribution(argValue: false);
			UpdateSetVerticalAlignmentDistribution(argValue: false);
			UpdateSetLeftRightAlignment(argValue: false);
			UpdateSetTopBottomAlignment(argValue: false);
			break;
		case 1:
			UpdateSetTop(argValue: true);
			UpdateSetBottom(argValue: true);
			UpdateSetLeftAlignment(argValue: false);
			UpdateSetVerticalAlignmentCenter(argValue: false);
			UpdateSetRightAlignment(argValue: false);
			UpdateSetTopAlignment(argValue: false);
			UpdateSetHorizontalAlignmentCenter(argValue: false);
			UpdateSetBottomAlignment(argValue: false);
			UpdateSetHorizontalAlignmentDistribution(argValue: false);
			UpdateSetVerticalAlignmentDistribution(argValue: false);
			UpdateSetLeftRightAlignment(argValue: false);
			UpdateSetTopBottomAlignment(argValue: false);
			break;
		case 2:
			UpdateSetTop(argValue: true);
			UpdateSetBottom(argValue: true);
			UpdateSetLeftAlignment(argValue: true);
			UpdateSetVerticalAlignmentCenter(argValue: true);
			UpdateSetRightAlignment(argValue: true);
			UpdateSetTopAlignment(argValue: true);
			UpdateSetHorizontalAlignmentCenter(argValue: true);
			UpdateSetBottomAlignment(argValue: true);
			UpdateSetHorizontalAlignmentDistribution(argValue: false);
			UpdateSetVerticalAlignmentDistribution(argValue: false);
			UpdateSetLeftRightAlignment(argValue: true);
			UpdateSetTopBottomAlignment(argValue: true);
			break;
		default:
			UpdateSetTop(argValue: true);
			UpdateSetBottom(argValue: true);
			UpdateSetLeftAlignment(argValue: true);
			UpdateSetVerticalAlignmentCenter(argValue: true);
			UpdateSetRightAlignment(argValue: true);
			UpdateSetTopAlignment(argValue: true);
			UpdateSetHorizontalAlignmentCenter(argValue: true);
			UpdateSetBottomAlignment(argValue: true);
			UpdateSetHorizontalAlignmentDistribution(argValue: true);
			UpdateSetVerticalAlignmentDistribution(argValue: true);
			UpdateSetLeftRightAlignment(argValue: true);
			UpdateSetTopBottomAlignment(argValue: true);
			break;
		}
	}

	private void dv_SelectAmount(object sender, SelectAmountEventArgs e)
	{
		int selectAmount = e.SelectAmount;
		UpdateAlignment(selectAmount);
	}

	public void SetCombine()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetCombine();
		}
	}

	public void SetSplit()
	{
		if (CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.SetSplit();
		}
	}

	public void Close()
	{
		RequestClose();
	}

	public void Closing(object sender, CancelEventArgs e)
	{
		e.Cancel = false;
		foreach (TabItem tabItem in TabItemList)
		{
			DesignerViewModel designerViewModel = (tabItem.Content as DesignerView).DataContext as DesignerViewModel;
			if (designerViewModel.HasCutElement)
			{
				foreach (ContentControl item in designerViewModel.GetContentControlListPasteFromClipboard())
				{
					string contentControlName = designerViewModel.GetContentControlName(item);
					if (!string.IsNullOrEmpty(contentControlName))
					{
						designerViewModel.DeleteFrameworkElementName(contentControlName);
					}
				}
				designerViewModel.HasCutElement = false;
				designerViewModel.ModifiedState = true;
			}
			if (!designerViewModel.ModifiedState)
			{
				continue;
			}
			switch (SYCMessageBox.Show($"界面内容已修改,是否保存？", "提示", MessageBoxButton.YesNoCancel, MessageBoxImage.Asterisk))
			{
			case MessageBoxResult.Yes:
				if (SaveAllFailStop())
				{
					continue;
				}
				e.Cancel = true;
				return;
			case MessageBoxResult.No:
				break;
			default:
				e.Cancel = true;
				return;
			}
			break;
		}
		TabItemList.Clear();
		ViewManageViewModel.RefreshViews(argRefreshFolderMark: true);
		ShellViewModel.DevelopmentViewModel = null;
	}

	public void Window_Loaded(object sender, RoutedEventArgs e)
	{
		MainWindow = sender as Window;
	}

	public void Border_Loaded(object sender, RoutedEventArgs e)
	{
		border = sender as Border;
	}

	public void MinWindow()
	{
		if (MainWindow != null)
		{
			MainWindow.WindowState = WindowState.Minimized;
		}
	}

	public void MaxWindow()
	{
		if (MainWindow != null)
		{
			if (MainWindow.WindowState == WindowState.Maximized)
			{
				DropShadowEffect dropShadowEffect = new DropShadowEffect();
				dropShadowEffect.ShadowDepth = 0.0;
				dropShadowEffect.Color = (Color)ColorConverter.ConvertFromString("#262c2b");
				dropShadowEffect.BlurRadius = 20.0;
				dropShadowEffect.Opacity = 0.6;
				border.Effect = dropShadowEffect;
				border.Margin = new Thickness(20.0);
				MainWindow.WindowState = WindowState.Normal;
			}
			else
			{
				border.Effect = null;
				border.Margin = new Thickness(0.0);
				MainWindow.WindowState = WindowState.Maximized;
			}
		}
	}

	public void CloseWindow()
	{
		Close();
	}

	public void Window_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed && MainWindow != null)
		{
			MainWindow.DragMove();
		}
	}

	public void SetTopmost()
	{
		if (View is Window window)
		{
			if (MainWindow.WindowState == WindowState.Minimized)
			{
				border.Effect = null;
				border.Margin = new Thickness(0.0);
				window.WindowState = WindowState.Maximized;
			}
			WindowHelper.SetForegroundWindow(WindowHelper.GetWindowHandle(window));
		}
	}

	public void MainGrid_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (EditorViewModel != null && EditorViewModel.HasFocus)
		{
			return;
		}
		if ((e.Key == Key.Add || e.Key == Key.Subtract || e.Key == Key.NumPad0) && Keyboard.Modifiers == ModifierKeys.Control)
		{
			int num = 0;
			IOrderedEnumerable<int> source = from p in DisplayZoomLevels
				select int.Parse(p.TrimEnd('%')) into p
				orderby p
				select p;
			switch (e.Key)
			{
			case Key.Add:
			{
				IEnumerable<int> source3 = source.Where((int p) => (double)p > ZoomLevel);
				num = ((source3.Count() > 0) ? source3.First() : source.Last());
				break;
			}
			case Key.Subtract:
			{
				IEnumerable<int> source2 = source.Where((int p) => (double)p < ZoomLevel);
				num = ((source2.Count() > 0) ? source2.Last() : source.First());
				break;
			}
			case Key.NumPad0:
				num = 100;
				break;
			}
			ZoomLevel = num;
			UpdateDisplayZoomLevel();
			e.Handled = true;
		}
		else if ((e.Key == Key.Delete || e.Key == Key.Left || e.Key == Key.Up || e.Key == Key.Right || e.Key == Key.Down || e.Key == Key.C || e.Key == Key.V || e.Key == Key.X || e.Key == Key.Z || e.Key == Key.Y || e.Key == Key.A || e.Key == Key.S || e.Key == Key.G || e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl || e.Key == Key.LeftShift || e.Key == Key.RightShift) && CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.MainCanvas_PreviewKeyDown(sender, e);
		}
	}

	public void MainGrid_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		if ((e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl) && CurrentDesignerViewModel != null)
		{
			CurrentDesignerViewModel.MainCanvas_PreviewKeyUp(sender, e);
			e.Handled = true;
		}
	}

	public void MainGrid_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if ((EditorViewModel != null && EditorViewModel.HasFocus) || Keyboard.Modifiers != ModifierKeys.Control)
		{
			return;
		}
		Point position = Mouse.GetPosition(CurrentDesignerViewModel.CurrentCanvas);
		if (position.X < 0.0 || position.Y < 0.0 || position.X > CurrentDesignerViewModel.CurrentCanvas.Width || position.Y > CurrentDesignerViewModel.CurrentCanvas.Height)
		{
			e.Handled = true;
			return;
		}
		FocusCursor = true;
		if (e.Delta > 0)
		{
			ZoomLevel += 10.0;
		}
		if (e.Delta < 0)
		{
			ZoomLevel -= 10.0;
		}
		UpdateDisplayZoomLevel();
		FocusCursor = false;
		e.Handled = true;
	}
}
