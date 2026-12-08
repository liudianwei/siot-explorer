using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Prism.Commands;
using SCMSDataBase;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class TabModuleViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private ListBox ColorAreaTypeListBox;

	private ListBox StrokeTypeListBox;

	private ListBox ColorTypeListBox;

	private TabModuleButton DemoControl;

	private DataGrid dataGrid;

	private Dictionary<Guid, ObservableCollection<TabModuleDataItem>> ChildMenuParaDictionary;

	public List<SCMSChildMenu> ChildMenuList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("ChildMenuList");
			}
		}
	}

	public ObservableCollection<TabModuleDataItem> ModuleParaList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ModuleParaList");
			}
		}
	}

	public string TabModuleButtonID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TabModuleButtonID");
			}
		}
	}

	public string ElementName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ElementName");
			}
		}
	}

	public ObservableCollection<ColorAreaType> ColorAreaTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ColorAreaTypeList");
			}
		}
	}

	public ObservableCollection<StrokeType> StrokeTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("StrokeTypeList");
			}
		}
	}

	public ObservableCollection<ColorType> ColorTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ColorTypeList");
			}
		}
	}

	public int AllColorAreaType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllColorAreaType");
			}
		}
	}

	public int AllStrokeType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllStrokeType");
			}
		}
	}

	public double AllCornerRadius
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("AllCornerRadius");
			}
		}
	}

	public double AllBorderThickness
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("AllBorderThickness");
			}
		}
	}

	public int AllColorType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllColorType");
			}
		}
	}

	public Brush AllForeground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllForeground");
			}
		}
	}

	public Brush AllBackground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllBackground");
			}
		}
	}

	public Brush AllBorder
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllBorder");
			}
		}
	}

	public ObservableCollection<string> ModelTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ModelTypeList");
			}
		}
	}

	public string ModelTypeItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("ModelTypeItem");
			}
		}
	}

	public string KeyWord
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("KeyWord");
			}
		}
	}

	public ObservableCollection<TabModuleMenuClass> DataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("DataItems");
			}
		}
	}

	public TabModuleMenuClass ChildMenu
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("ChildMenu");
			}
		}
	}

	public ICommand ReturnCommand => new DelegateCommand(() =>
	{
		ModelTypeSelectionChanged();
	});

	public TabModuleViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, TabModuleButton argCornerButton)
	{
		ChildMenuList = new List<SCMSChildMenu>();
		ChildMenuParaDictionary = new Dictionary<Guid, ObservableCollection<TabModuleDataItem>>();
		ModuleParaList = new ObservableCollection<TabModuleDataItem>();
		AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF999999"));
		ModelTypeList = new ObservableCollection<string> { "不限", "标准模块", "监控页面" };
		ModelTypeItem = "不限";
		DataItems = new ObservableCollection<TabModuleMenuClass>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		ElementName = argElementName;
		Init();
		InitColorAreaTypeList();
		InitStrokeTypeList();
		InitColorTypeList();
		LoadChoseChildMenu();
		InitDemo(argCornerButton);
		InitModuleParaList();
	}

	public void Init()
	{
		using ScmsDbContext scmsDbContext = new ScmsDbContext();
		ChildMenuList = (from l in scmsDbContext.SCMSChildMenu
			where l.SCMSIsActivate
			orderby l.SCMSChildMenuName
			select l).ToList();
		CombinationDataItems(ChildMenuList);
	}

	public void InitModuleParaList()
	{
		using ScmsDbContext scmsDbContext = new ScmsDbContext();
		foreach (TabModuleMenuClass child in DataItems)
		{
			List<TabModuleDataItem> list = (from cm in scmsDbContext.SCMSChildMenu
				join m in scmsDbContext.SCMSModel on cm.SCMSModelID equals m.SCMSModelID
				join p in scmsDbContext.SCMSModulePara on m.SCMSModelID equals p.SCMSModelID
				where cm.SCMSChildMenuID == child.SCMSChildMenuID
				select new TabModuleDataItem
				{
					SCMSModelID = m.SCMSModelID,
					SCMSChildMenuID = cm.SCMSChildMenuID,
					SCMSChildMenuName = cm.SCMSChildMenuName,
					ModuleParaId = p.ModuleParaId,
					ParaName = p.ParaName,
					ParaType = p.ParaType
				}).ToList();
			if (list == null || list.Count <= 0)
			{
				continue;
			}
			foreach (TabModuleDataItem item in list)
			{
				DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
				if (currentDesignerViewModel != null)
				{
					TabModuleButtonParaItem tabModuleButtonParaItem = (from tmb in currentDesignerViewModel.TabModuleButtonList
						join tmbp in currentDesignerViewModel.TabModuleButtonParaList on tmb.TabModuleButtonID equals tmbp.TabModuleButtonID
						where tmbp.ParaId == item.ModuleParaId.ToString() && tmb.TabModuleButtonID == TabModuleButtonID
						select tmbp).SingleOrDefault();
					if (tabModuleButtonParaItem != null)
					{
						item.ID = tabModuleButtonParaItem.ID;
						item.ParaEume = tabModuleButtonParaItem.ParaValue;
					}
				}
			}
			ChildMenuParaDictionary[child.SCMSChildMenuID] = new ObservableCollection<TabModuleDataItem>(list);
		}
	}

	public bool LoadChoseChildMenu()
	{
		bool result = false;
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			TabModuleButtonItem item = currentDesignerViewModel.TabModuleButtonList.SingleOrDefault((TabModuleButtonItem l) => l.ElementName == ElementName);
			if (item != null)
			{
				result = true;
				TabModuleButtonID = item.TabModuleButtonID;
				ChildMenu = DataItems.SingleOrDefault((TabModuleMenuClass l) => l.SCMSChildMenuID.ToString() == item.SCMSChildMenuID);
				if (ChildMenu == null)
				{
					ChildMenu = DataItems.SingleOrDefault((TabModuleMenuClass l) => l.SCMSChildMenuKey == item.SCMSChildMenuKey);
				}
				ChildMenu.IsChecked = true;
			}
		}
		return result;
	}

	public void DataItems_SelectionChanged(object sender, EventArgs e)
	{
		if (ChildMenu == null)
		{
			return;
		}
		if (ChildMenuParaDictionary.ContainsKey(ChildMenu.SCMSChildMenuID))
		{
			ModuleParaList = ChildMenuParaDictionary[ChildMenu.SCMSChildMenuID];
		}
		else
		{
			ModuleParaList = new ObservableCollection<TabModuleDataItem>();
		}
		foreach (TabModuleMenuClass dataItem in DataItems)
		{
			if (dataItem.SCMSChildMenuID == ChildMenu.SCMSChildMenuID)
			{
				dataItem.IsChecked = true;
				ChildMenu.IsChecked = true;
			}
			else
			{
				dataItem.IsChecked = false;
			}
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
		if (ChildMenu != null)
		{
			dataGrid.ScrollIntoView(ChildMenu);
		}
	}

	public void ModelTypeSelectionChanged()
	{
		if (DataItems == null)
		{
			return;
		}
		List<SCMSChildMenu> list = new List<SCMSChildMenu>();
		if (ModelTypeItem == "不限")
		{
			list = (string.IsNullOrEmpty(KeyWord) ? ChildMenuList : ChildMenuList.Where((SCMSChildMenu l) => l.SCMSChildMenuName.Contains(KeyWord.Trim())).ToList());
			CombinationDataItems(list);
			return;
		}
		string stringType;
		if (ModelTypeItem == "标准模块")
		{
			stringType = "model";
		}
		else
		{
			stringType = "view";
		}
		list = (string.IsNullOrEmpty(KeyWord) ? ChildMenuList.Where((SCMSChildMenu l) => l.SCMSMenuType == stringType).ToList() : ChildMenuList.Where((SCMSChildMenu l) => l.SCMSMenuType == stringType && l.SCMSChildMenuName.Contains(KeyWord.Trim())).ToList());
		CombinationDataItems(list);
	}

	public void CombinationDataItems(List<SCMSChildMenu> argList)
	{
		Guid guid = Guid.Empty;
		if (ChildMenu != null)
		{
			guid = ChildMenu.SCMSChildMenuID;
		}
		DataItems.Clear();
		int num = 1;
		foreach (SCMSChildMenu item in argList)
		{
			string stringModelType;
			if (item.SCMSMenuType == "model")
			{
				stringModelType = "标准模块";
			}
			else
			{
				stringModelType = "监控页面";
			}
			if (!DataItems.Any((TabModuleMenuClass it) => it.ModelType == stringModelType && it.SCMSChildMenuName == item.SCMSChildMenuName))
			{
				TabModuleMenuClass tabModuleMenuClass = new TabModuleMenuClass
				{
					No = num++,
					SCMSChildMenuID = item.SCMSChildMenuID,
					SCMSChildMenuKey = item.SCMSChildMenuKey,
					SCMSChildMenuName = item.SCMSChildMenuName,
					SCMSMainMenuID = item.SCMSMainMenuID,
					SCMSMenuType = item.SCMSMenuType,
					SCMSModelID = item.SCMSModelID,
					ModelType = stringModelType,
					IsChecked = false
				};
				if (item.SCMSChildMenuID == guid)
				{
					tabModuleMenuClass.IsChecked = true;
					DataItems.Add(tabModuleMenuClass);
					ChildMenu = tabModuleMenuClass;
				}
				else
				{
					DataItems.Add(tabModuleMenuClass);
				}
			}
		}
	}

	public void SelectCommand()
	{
		ModelTypeSelectionChanged();
	}

	private void InitDemo(TabModuleButton argCornerButton)
	{
		if (argCornerButton != null)
		{
			if (argCornerButton.Foreground != null)
			{
				AllForeground = argCornerButton.Foreground;
			}
			if (argCornerButton.Background != null)
			{
				AllBackground = argCornerButton.Background;
			}
			if (argCornerButton.BorderBrush != null)
			{
				AllBorder = argCornerButton.BorderBrush;
			}
			AllCornerRadius = argCornerButton.CornerRadius.TopLeft;
			AllBorderThickness = argCornerButton.BorderThickness.Left;
		}
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as TabModuleButton;
		RefreshDemoControl();
	}

	public void RefreshDemoControl()
	{
		if (DemoControl == null)
		{
			return;
		}
		try
		{
			DemoControl.CornerRadius = new CornerRadius(AllCornerRadius);
			DemoControl.BorderThickness = new Thickness(AllBorderThickness);
			if (AllColorAreaType == 1)
			{
				AllBackground = AllBorder;
				AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
			}
			else if (AllColorAreaType == 2)
			{
				AllForeground = AllBorder;
				AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
				if (AllColorType == 9)
				{
					AllForeground = AllBorder;
					AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00AAAAAA"));
				}
			}
			if (AllForeground != null)
			{
				DemoControl.Foreground = AllForeground;
			}
			if (AllBackground != null)
			{
				DemoControl.Background = AllBackground;
			}
			if (AllBorder != null)
			{
				DemoControl.BorderBrush = AllBorder;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("设置示例控件样式失败", exception);
		}
	}

	public void InitColorAreaTypeList()
	{
		ColorAreaTypeList = new ObservableCollection<ColorAreaType>();
		ColorAreaTypeList.Add(new ColorAreaType
		{
			NO = 1,
			ColorAreaText = "背景"
		});
		ColorAreaTypeList.Add(new ColorAreaType
		{
			NO = 2,
			ColorAreaText = "边线"
		});
	}

	public void ColorAreaTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorAreaTypeListBox = sender as ListBox;
		RefreshColorAreaTypeList();
	}

	public void SetColorAreaType(int argColorAreaType)
	{
		if (ColorAreaTypeList != null)
		{
			ColorAreaType colorAreaType = ColorAreaTypeList.SingleOrDefault((ColorAreaType l) => l.NO == argColorAreaType);
			if (colorAreaType != null)
			{
				AllColorAreaType = colorAreaType.NO;
			}
		}
		RefreshColorAreaTypeList();
	}

	public void RefreshColorAreaTypeList()
	{
		try
		{
			if (ColorAreaTypeList == null)
			{
				return;
			}
			foreach (ColorAreaType colorAreaType in ColorAreaTypeList)
			{
				if (colorAreaType.NO == AllColorAreaType)
				{
					colorAreaType.IsSelected = true;
				}
				else
				{
					colorAreaType.IsSelected = false;
				}
			}
			if (ColorAreaTypeListBox != null)
			{
				ColorAreaTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新普通按钮颜色范围选中列表失败", exception);
		}
	}

	public void ColorAreaTypeChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorAreaType dataContext })
		{
			AllColorAreaType = dataContext.NO;
			RefreshDemoControl();
		}
	}

	public void InitStrokeTypeList()
	{
		StrokeTypeList = new ObservableCollection<StrokeType>();
		StrokeTypeList.Add(new StrokeType
		{
			NO = 1,
			StrokeText = "直角",
			CornerRadius = 0.0,
			BorderThickness = 2.0
		});
		StrokeTypeList.Add(new StrokeType
		{
			NO = 2,
			StrokeText = "圆角",
			CornerRadius = 4.0,
			BorderThickness = 2.0
		});
		StrokeTypeList.Add(new StrokeType
		{
			NO = 3,
			StrokeText = "胶囊",
			CornerRadius = 10.0,
			BorderThickness = 2.0
		});
	}

	public void StrokeTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		StrokeTypeListBox = sender as ListBox;
		RefreshStrokeTypeList();
	}

	public void RefreshStrokeTypeList()
	{
		try
		{
			if (StrokeTypeList == null)
			{
				return;
			}
			foreach (StrokeType strokeType in StrokeTypeList)
			{
				if (strokeType.NO == AllStrokeType)
				{
					strokeType.IsSelected = true;
				}
				else
				{
					strokeType.IsSelected = false;
				}
			}
			if (StrokeTypeListBox != null)
			{
				StrokeTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新普通按钮边框选中列表失败", exception);
		}
	}

	public void SetStrokeType(double argCornerRadius, double argBorderThickness)
	{
		if (StrokeTypeList != null)
		{
			StrokeType strokeType = StrokeTypeList.SingleOrDefault((StrokeType l) => l.CornerRadius == argCornerRadius);
			if (strokeType != null)
			{
				AllStrokeType = strokeType.NO;
				AllCornerRadius = strokeType.CornerRadius;
				AllBorderThickness = strokeType.BorderThickness;
			}
		}
		RefreshStrokeTypeList();
	}

	public void StrokeTypeChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: StrokeType dataContext })
		{
			AllStrokeType = dataContext.NO;
			AllCornerRadius = dataContext.CornerRadius;
			AllBorderThickness = dataContext.BorderThickness;
			RefreshDemoControl();
		}
	}

	public void InitColorTypeList()
	{
		ColorTypeList = new ObservableCollection<ColorType>();
		ColorTypeList.Add(new ColorType
		{
			NO = 1,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4270E4"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 2,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4BBF0B"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 3,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FFFFA12E"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 4,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4ABFCD"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 5,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FFE5004F"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 6,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF3E3E3E"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 7,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF7E92A2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 8,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF999999"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 9,
			Foreground = "#FFFFFF",
			Background = "#00AAAAAA",
			Border = "#00FFFFFF",
			PathVisibility = Visibility.Visible
		});
	}

	public void SetColor(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorType dataContext })
		{
			AllColorType = dataContext.NO;
			AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dataContext.Border));
			RefreshDemoControl();
		}
	}

	public void ColorTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorTypeListBox = sender as ListBox;
		RefreshColorTypeList();
	}

	public void SetColorType(string argForeground, string argBackground, string argBorder)
	{
		if (ColorTypeList != null)
		{
			ColorType colorType = ColorTypeList.SingleOrDefault((ColorType l) => l.Border == argBorder);
			if (colorType != null)
			{
				AllColorType = colorType.NO;
				AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorType.Border));
			}
		}
		RefreshColorTypeList();
	}

	public void RefreshColorTypeList()
	{
		try
		{
			if (ColorTypeList == null)
			{
				return;
			}
			foreach (ColorType colorType in ColorTypeList)
			{
				if (colorType.NO == AllColorType)
				{
					colorType.IsSelected = true;
				}
				else
				{
					colorType.IsSelected = false;
				}
			}
			if (ColorTypeListBox != null)
			{
				ColorTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新普通按钮颜色选中列表失败", exception);
		}
	}

	public void Confirm()
	{
		if (ChildMenu == null)
		{
			SYCMessageBox.Show("请选择跳转的模块！");
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			TabModuleButtonItem tabModuleButtonItem = currentDesignerViewModel.TabModuleButtonList.SingleOrDefault((TabModuleButtonItem l) => l.ElementName == ElementName);
			if (tabModuleButtonItem == null)
			{
				TabModuleButtonID = Guid.NewGuid().ToString();
				tabModuleButtonItem = new TabModuleButtonItem
				{
					TabModuleButtonID = TabModuleButtonID,
					ElementName = ElementName,
					SCMSChildMenuID = ChildMenu.SCMSChildMenuID.ToString(),
					SCMSChildMenuKey = ChildMenu.SCMSChildMenuKey,
					SCMSChildMenuName = ChildMenu.SCMSChildMenuName,
					SCMSModelID = ChildMenu.SCMSModelID.ToString()
				};
				currentDesignerViewModel.TabModuleButtonList.Add(tabModuleButtonItem);
			}
			else
			{
				tabModuleButtonItem.SCMSChildMenuID = ChildMenu.SCMSChildMenuID.ToString();
				tabModuleButtonItem.SCMSChildMenuKey = ChildMenu.SCMSChildMenuKey;
				tabModuleButtonItem.SCMSChildMenuName = ChildMenu.SCMSChildMenuName;
				tabModuleButtonItem.SCMSModelID = ChildMenu.SCMSModelID.ToString();
			}
			List<string> list = ModuleParaList.Select((TabModuleDataItem l) => l.ID).ToList();
			List<string> list2 = (from l in currentDesignerViewModel.TabModuleButtonParaList
				where l.TabModuleButtonID == TabModuleButtonID
				select l.ID).ToList();
			List<string> list3 = list2;
			if (list != null && list2 != null)
			{
				list3 = list2.Except(list).ToList();
			}
			foreach (string item in list3)
			{
				TabModuleButtonParaItem tabModuleButtonParaItem = currentDesignerViewModel.TabModuleButtonParaList.SingleOrDefault((TabModuleButtonParaItem l) => l.ID == item);
				if (tabModuleButtonParaItem != null)
				{
					currentDesignerViewModel.TabModuleButtonParaList.Remove(tabModuleButtonParaItem);
				}
			}
			foreach (TabModuleDataItem item2 in ModuleParaList)
			{
				TabModuleButtonParaItem tabModuleButtonParaItem2 = currentDesignerViewModel.TabModuleButtonParaList.SingleOrDefault((TabModuleButtonParaItem l) => l.ID == item2.ID);
				if (tabModuleButtonParaItem2 == null)
				{
					tabModuleButtonParaItem2 = new TabModuleButtonParaItem
					{
						ID = Guid.NewGuid().ToString(),
						TabModuleButtonID = TabModuleButtonID,
						ParaId = item2.ModuleParaId.ToString(),
						ParaName = item2.ParaName,
						ParaValue = item2.ParaEume
					};
					currentDesignerViewModel.TabModuleButtonParaList.Add(tabModuleButtonParaItem2);
				}
				else
				{
					tabModuleButtonParaItem2.ParaId = item2.ModuleParaId.ToString();
					tabModuleButtonParaItem2.ParaName = item2.ParaName;
					tabModuleButtonParaItem2.ParaValue = item2.ParaEume;
				}
			}
		}
		RequestClose(true);
	}
}
