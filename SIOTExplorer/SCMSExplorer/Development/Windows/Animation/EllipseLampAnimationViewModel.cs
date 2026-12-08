using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class EllipseLampAnimationViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class StatusTriggerItem
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public Brush ConfigureColor { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));

		public List<string> ComboBoxList { get; set; }

		public List<string> TwinkleComboBoxList { get; set; } = new List<string> { "有", "无" };

		public string ID { get; set; }

		public string ElementName { get; set; }

		public int ColorType { get; set; }

		public string Color { get; set; }

		public string ComboBoxSelectItem { get; set; }

		public bool IsTwinkle { get; set; }

		public string Compare { get; set; }

		public string TagID { get; set; }

		public string TagName { get; set; }

		public string TagDataType { get; set; }
	}

	private new Window MainWindow;

	private DataGrid TextDataGrid;

	private ListBox ColorTypeListBox;

	private EllipseLamp DemoControl;

	private StatusTriggerItem m_currentTrigger;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark = "StatusAnimation";

	private int flag;

	public SelectVariableUCViewModel CurrentSelectVariableUCViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentSelectVariableUCViewModel");
			}
		}
	}

	public string CurrentElementName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentElementName");
			}
		}
	}

	public StatusTriggerItem CurrentTrigger
	{
		get
		{
			return m_currentTrigger;
		}
		set
		{
			if (m_currentTrigger != value)
			{
				m_currentTrigger = value;
				OnPropertyChanged("CurrentTrigger");
				ClearTriggerListSelected();
				RefreshTextDataGrid();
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

	public ObservableCollection<StatusTriggerItem> TriggerList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TriggerList");
			}
		}
	}

	public string DefaultStatusAnimationItemColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DefaultStatusAnimationItemColor");
			}
		}
	}

	public StatusAnimationItem DefaultStatusAnimationItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DefaultStatusAnimationItem");
			}
		}
	}

	public int DemoColorType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("DemoColorType");
			}
		}
	}

	public string DemoFillColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DemoFillColor");
			}
		}
	}

	private TDLight TDLightItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TDLightItem");
			}
		}
	}

	public string Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public EllipseLampAnimationViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, int int_flag, TDLight tdlightitem)
	{
		SYCLog.Info($"【{argElementName}】圆形状态灯控件进行动画配置");
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		flag = int_flag;
		TDLightItem = tdlightitem;
		InitColorTypeList();
		LoadTriggerList();
		Mark = "StatusAnimation" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, new List<string>());
	}

	~EllipseLampAnimationViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	protected override void OnClose()
	{
		base.OnClose();
		SYCLog.Info($"【{CurrentElementName}】圆形状态灯控件退出动画配置");
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage == null || !(argMessage.Mark == Mark))
		{
			return;
		}
		if (CurrentTrigger != null)
		{
			if (CurrentTrigger.TagName != argMessage.TagName)
			{
				CurrentTrigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#a1f85a"));
			}
			CurrentTrigger.TagID = argMessage.TagID;
			CurrentTrigger.TagDataType = argMessage.TagDataType;
			CurrentTrigger.TagName = argMessage.TagName;
			CurrentTrigger.ComboBoxList = ConditionHelper.GetConditionList(argMessage.TagDataType);
			RefreshTextDataGrid();
		}
		else
		{
			SYCMessageBox.Show("请选择修改变量点的配置项！");
		}
	}

	public void TextDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		TextDataGrid = sender as DataGrid;
		TextDataGrid.SelectedIndex = 0;
	}

	public void DataGrid_SelectionChanged()
	{
		if (CurrentTrigger != null)
		{
			DemoColorType = CurrentTrigger.ColorType;
			DemoFillColor = CurrentTrigger.Color;
			RefreshColorTypeList();
			RefreshDemoControl();
		}
	}

	public void DataGridCommitEdit()
	{
		if (TextDataGrid != null)
		{
			TextDataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshTextDataGrid()
	{
		if (TextDataGrid != null)
		{
			DataGridCommitEdit();
			TextDataGrid.Items.Refresh();
		}
	}

	public void LoadTriggerList()
	{
		TriggerList = new ObservableCollection<StatusTriggerItem>();
		if (flag == 1)
		{
			Title = "圆形状态灯";
			DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
			if (currentDesignerViewModel == null)
			{
				return;
			}
			List<StatusAnimationItem> list = currentDesignerViewModel.StatusAnimationList.Where((StatusAnimationItem l) => l.ElementName == CurrentElementName && !l.IsDefault).ToList();
			if (list != null && list.Count > 0)
			{
				int num = TriggerList.Count;
				foreach (StatusAnimationItem item2 in list.OrderBy((StatusAnimationItem l) => l.NO))
				{
					num++;
					List<string> conditionList = ConditionHelper.GetConditionList(item2.TagDataType);
					StatusTriggerItem statusTriggerItem = new StatusTriggerItem
					{
						NO = num,
						ComboBoxList = conditionList,
						ComboBoxSelectItem = item2.Condition,
						ID = item2.ID,
						ElementName = item2.ElementName,
						ColorType = item2.ColorType,
						Color = item2.Color,
						Compare = item2.Compare,
						IsTwinkle = item2.IsTwinkle,
						TagID = item2.TagID,
						TagName = item2.TagName,
						TagDataType = item2.TagDataType
					};
					if (statusTriggerItem.NO == 1)
					{
						statusTriggerItem.Up = false;
					}
					else if (statusTriggerItem.NO == list.Count)
					{
						statusTriggerItem.Down = false;
					}
					TriggerList.Add(statusTriggerItem);
				}
			}
			else
			{
				LoadDefaultTriggerList();
			}
			RefreshTriggerList();
			DefaultStatusAnimationItem = currentDesignerViewModel.StatusAnimationList.SingleOrDefault((StatusAnimationItem l) => l.ElementName == CurrentElementName && l.IsDefault);
			if (DefaultStatusAnimationItem != null)
			{
				DefaultStatusAnimationItemColor = DefaultStatusAnimationItem.Color;
			}
			else if (ColorTypeList.Count > 0)
			{
				DefaultStatusAnimationItemColor = ColorTypeList[3].Fill;
				DefaultStatusAnimationItem = new StatusAnimationItem
				{
					IsDefault = true,
					ID = Guid.NewGuid().ToString(),
					ElementName = CurrentElementName,
					Color = DefaultStatusAnimationItemColor,
					ColorType = 4
				};
			}
			else
			{
				SYCLog.Warn("方块状态灯无法构造默认项");
			}
		}
		else
		{
			if (flag != 2)
			{
				return;
			}
			Title = "状态灯";
			if (TDLightItem == null)
			{
				LoadDefaultTriggerList();
				DefaultStatusAnimationItemColor = ColorTypeList[3].Fill;
				DefaultStatusAnimationItem = new StatusAnimationItem
				{
					IsDefault = true,
					ID = Guid.NewGuid().ToString(),
					ElementName = CurrentElementName,
					Color = DefaultStatusAnimationItemColor,
					ColorType = 4
				};
				return;
			}
			int num2 = 0;
			foreach (StatusAnimationItem variablel in TDLightItem.VariablelList)
			{
				num2++;
				List<string> conditionList2 = ConditionHelper.GetConditionList(variablel.TagDataType);
				StatusTriggerItem item = new StatusTriggerItem
				{
					NO = num2,
					ComboBoxList = conditionList2,
					ComboBoxSelectItem = variablel.Condition,
					ID = variablel.ID,
					ElementName = variablel.ElementName,
					ColorType = variablel.ColorType,
					Color = variablel.Color,
					Compare = variablel.Compare,
					IsTwinkle = variablel.IsTwinkle,
					TagID = variablel.TagID,
					TagName = variablel.TagName,
					TagDataType = variablel.TagDataType
				};
				TriggerList.Add(item);
			}
			if (TriggerList.Count > 0)
			{
				TriggerList[0].Up = false;
				TriggerList[TriggerList.Count - 1].Down = false;
			}
			DefaultStatusAnimationItem = TDLightItem.DefaultColorItem;
			DefaultStatusAnimationItemColor = TDLightItem.DefaultColorItem.Color;
		}
	}

	public void LoadDefaultTriggerList()
	{
		if (TriggerList != null)
		{
			StatusTriggerItem item = new StatusTriggerItem
			{
				NO = TriggerList.Count + 1,
				ComboBoxList = ConditionHelper.GetConditionList(),
				ComboBoxSelectItem = "==",
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName,
				ColorType = 1,
				Color = "#4DC21F",
				Compare = "1",
				TagName = "配置变量"
			};
			TriggerList.Add(item);
			item = new StatusTriggerItem
			{
				NO = TriggerList.Count + 1,
				ComboBoxList = ConditionHelper.GetConditionList(),
				ComboBoxSelectItem = "==",
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName,
				ColorType = 4,
				Color = "#FFD200",
				Compare = "0",
				TagName = "配置变量"
			};
			TriggerList.Add(item);
			item = new StatusTriggerItem
			{
				NO = TriggerList.Count + 1,
				ComboBoxList = ConditionHelper.GetConditionList(),
				ComboBoxSelectItem = "==",
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName,
				ColorType = 3,
				Color = "#F33C3C",
				Compare = "1",
				TagName = "配置变量"
			};
			TriggerList.Add(item);
		}
	}

	public int GetTriggerListMaxNO()
	{
		if (TriggerList == null)
		{
			return 0;
		}
		if (TriggerList.Count == 0)
		{
			return 0;
		}
		return TriggerList.Max((StatusTriggerItem l) => l.NO);
	}

	public void AddDefaultTriggerItem()
	{
		if (TriggerList != null)
		{
			int triggerListMaxNO = GetTriggerListMaxNO();
			List<string> conditionList = ConditionHelper.GetConditionList();
			StatusTriggerItem statusTriggerItem = new StatusTriggerItem
			{
				NO = triggerListMaxNO + 1,
				ComboBoxList = conditionList,
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName
			};
			if (conditionList != null && conditionList.Count > 0)
			{
				statusTriggerItem.ComboBoxSelectItem = conditionList.FirstOrDefault();
			}
			TriggerList.Add(statusTriggerItem);
		}
	}

	public void DataGridAdd()
	{
		AddDefaultTriggerItem();
		RefreshTriggerList();
		int selectedIndex = -1;
		if (TriggerList != null)
		{
			int count = TriggerList.Count;
			if (count > 1)
			{
				selectedIndex = count - 1;
			}
		}
		TextDataGrid.SelectedIndex = selectedIndex;
	}

	public void RefreshTriggerList()
	{
		if (TriggerList == null || TriggerList.Count <= 0)
		{
			return;
		}
		int num = TriggerList.Min((StatusTriggerItem l) => l.NO);
		int num2 = TriggerList.Max((StatusTriggerItem l) => l.NO);
		foreach (StatusTriggerItem item in TriggerList.OrderBy((StatusTriggerItem l) => l.NO))
		{
			if (item.NO == num)
			{
				item.Up = false;
			}
			else
			{
				item.Up = true;
			}
			if (item.NO == num2)
			{
				item.Down = false;
			}
			else
			{
				item.Down = true;
			}
		}
		List<StatusTriggerItem> list = TriggerList.OrderBy((StatusTriggerItem l) => l.NO).ToList();
		TriggerList = new ObservableCollection<StatusTriggerItem>(list);
	}

	public void SetItemUp(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: StatusTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<StatusTriggerItem> enumerable = TriggerList.Where((StatusTriggerItem l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((StatusTriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == index);
			StatusTriggerItem statusTriggerItem2 = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == exchangeIndex);
			if (statusTriggerItem != null && statusTriggerItem2 != null)
			{
				statusTriggerItem.NO = exchangeIndex;
				statusTriggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemDown(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: StatusTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<StatusTriggerItem> enumerable = TriggerList.Where((StatusTriggerItem l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((StatusTriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == index);
			StatusTriggerItem statusTriggerItem2 = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == exchangeIndex);
			if (statusTriggerItem != null && statusTriggerItem2 != null)
			{
				statusTriggerItem.NO = exchangeIndex;
				statusTriggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemTop(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: StatusTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == index);
		if (statusTriggerItem != null)
		{
			IEnumerable<StatusTriggerItem> enumerable = TriggerList.Where((StatusTriggerItem l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (StatusTriggerItem item in enumerable)
				{
					item.NO++;
				}
			}
			statusTriggerItem.NO = 1;
		}
		RefreshTriggerList();
	}

	public void SetItemBottom(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: StatusTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList != null)
		{
			int num = TriggerList.Max((StatusTriggerItem l) => l.NO);
			StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.NO == index);
			if (statusTriggerItem != null)
			{
				statusTriggerItem.NO = num + 1;
			}
			RefreshTriggerList();
		}
	}

	public void Delete()
	{
		if (CurrentTrigger == null || SYCMessageBox.Show($"确定删除<{CurrentTrigger.TagName}{CurrentTrigger.ComboBoxSelectItem}{CurrentTrigger.Compare}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
		{
			return;
		}
		StatusTriggerItem statusTriggerItem = TriggerList.SingleOrDefault((StatusTriggerItem l) => l.ID == CurrentTrigger.ID);
		if (statusTriggerItem != null)
		{
			TriggerList.Remove(statusTriggerItem);
			RefreshTriggerList();
		}
		int num = 1;
		foreach (StatusTriggerItem trigger in TriggerList)
		{
			trigger.NO = num;
			num++;
		}
		RefreshTextDataGrid();
		if (TriggerList.Count == 0)
		{
			AddDefaultTriggerItem();
			TextDataGrid.SelectedIndex = 0;
		}
	}

	public void SelectDefaultColorStyle()
	{
		if (DefaultStatusAnimationItem != null)
		{
			CurrentTrigger = null;
			DemoColorType = DefaultStatusAnimationItem.ColorType;
			DemoFillColor = DefaultStatusAnimationItem.Color;
			RefreshColorTypeList();
			RefreshDemoControl();
		}
	}

	public void InitColorTypeList()
	{
		ColorTypeList = new ObservableCollection<ColorType>();
		ColorTypeList.Add(new ColorType
		{
			NO = 1,
			Fill = "#4DC21F"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 2,
			Fill = "#FFD200"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 3,
			Fill = "#F33C3C"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 4,
			Fill = "#808080"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 5,
			Fill = "#3480EB"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 6,
			Fill = "#844CB0"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 7,
			Fill = "#FF8144"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 8,
			Fill = "#F0F0F0"
		});
	}

	public void SetColor(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorType dataContext })
		{
			DemoColorType = dataContext.NO;
			DemoFillColor = dataContext.Fill;
			RefreshDemoControl();
			SetSelectItemStyle();
		}
	}

	public void ColorTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorTypeListBox = sender as ListBox;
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
				if (colorType.NO == DemoColorType)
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
			SYCLog.Error("刷新动态文本颜色选中列表失败", exception);
		}
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as EllipseLamp;
		RefreshDemoControl();
	}

	public void RefreshDemoControl()
	{
		if (DemoControl != null && !string.IsNullOrEmpty(DemoFillColor))
		{
			try
			{
				DemoControl.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(DemoFillColor));
			}
			catch (Exception exception)
			{
				SYCLog.Error("设置示例控件样式失败", exception);
			}
		}
	}

	public void SetSelectItemStyle()
	{
		if (CurrentTrigger != null)
		{
			CurrentTrigger.ColorType = DemoColorType;
			CurrentTrigger.Color = DemoFillColor;
			RefreshTextDataGrid();
		}
		else if (DefaultStatusAnimationItem != null)
		{
			DefaultStatusAnimationItem.ColorType = DemoColorType;
			DefaultStatusAnimationItem.Color = DemoFillColor;
			DefaultStatusAnimationItemColor = DemoFillColor;
		}
	}

	public void TagName_TextChanged()
	{
	}

	public void Confirm()
	{
		DataGridCommitEdit();
		if (TriggerList != null && TriggerList.Count > 0)
		{
			object argResult = null;
			string argInfoMessage = null;
			foreach (StatusTriggerItem trigger in TriggerList)
			{
				if (flag == 2 && (string.IsNullOrEmpty(trigger.TagName) || string.IsNullOrEmpty(trigger.ComboBoxSelectItem) || string.IsNullOrEmpty(trigger.Compare) || string.IsNullOrEmpty(trigger.Color)))
				{
					SYCMessageBox.Show("第" + trigger.NO + "行配置任一项不能为空，请重新输入！");
					return;
				}
				if (!string.IsNullOrEmpty(trigger.TagID) || !string.IsNullOrEmpty(trigger.Compare))
				{
					if (string.IsNullOrEmpty(trigger.TagID))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">不存在（注意区分大小写），请重新输入！");
						return;
					}
					if (string.IsNullOrEmpty(trigger.Compare))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">数值不能为空，请重新输入！");
						return;
					}
					if (string.IsNullOrEmpty(trigger.Color))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行未选择颜色！");
						return;
					}
					if (!ProtocolDataType.DataConvert(trigger.TagDataType, trigger.Compare, out argResult, out argInfoMessage))
					{
						argInfoMessage = ((argInfoMessage != null) ? $"【序号】<{trigger.NO}>的行比较值与变量类型不匹配！{argInfoMessage}" : $"【序号】<{trigger.NO}>的行比较值与变量类型不匹配！");
						SYCMessageBox.Show(argInfoMessage);
						return;
					}
					if (argResult != null)
					{
						trigger.Compare = argResult.ToString();
					}
				}
			}
		}
		if (flag == 1)
		{
			DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
			if (currentDesignerViewModel != null)
			{
				if (TriggerList != null)
				{
					List<string> list = TriggerList.Select((StatusTriggerItem l) => l.ID).ToList();
					List<string> list2 = (from l in currentDesignerViewModel.StatusAnimationList
						where l.ElementName == CurrentElementName && !l.IsDefault
						select l.ID).ToList();
					List<string> list3 = list2;
					if (list != null && list2 != null)
					{
						list3 = list2.Except(list).ToList();
					}
					foreach (string item in list3)
					{
						StatusAnimationItem statusAnimationItem = currentDesignerViewModel.StatusAnimationList.SingleOrDefault((StatusAnimationItem l) => l.ID == item);
						if (statusAnimationItem != null)
						{
							currentDesignerViewModel.StatusAnimationList.Remove(statusAnimationItem);
						}
					}
					foreach (StatusTriggerItem item2 in TriggerList)
					{
						if (!string.IsNullOrEmpty(item2.Color) && !string.IsNullOrEmpty(item2.ComboBoxSelectItem) && !string.IsNullOrEmpty(item2.Compare) && !string.IsNullOrEmpty(item2.TagID))
						{
							StatusAnimationItem statusAnimationItem2 = currentDesignerViewModel.StatusAnimationList.SingleOrDefault((StatusAnimationItem l) => l.ID == item2.ID);
							if (statusAnimationItem2 == null)
							{
								statusAnimationItem2 = new StatusAnimationItem
								{
									ID = item2.ID,
									NO = item2.NO,
									ElementName = item2.ElementName,
									ColorType = item2.ColorType,
									Color = item2.Color,
									Condition = item2.ComboBoxSelectItem,
									Compare = item2.Compare,
									IsTwinkle = item2.IsTwinkle,
									TagID = item2.TagID,
									TagDataType = item2.TagDataType,
									TagName = item2.TagName
								};
								currentDesignerViewModel.StatusAnimationList.Add(statusAnimationItem2);
							}
							else
							{
								statusAnimationItem2.NO = item2.NO;
								statusAnimationItem2.ColorType = item2.ColorType;
								statusAnimationItem2.Color = item2.Color;
								statusAnimationItem2.Condition = item2.ComboBoxSelectItem;
								statusAnimationItem2.Compare = item2.Compare;
								statusAnimationItem2.IsTwinkle = item2.IsTwinkle;
								statusAnimationItem2.TagID = item2.TagID;
								statusAnimationItem2.TagDataType = item2.TagDataType;
								statusAnimationItem2.TagName = item2.TagName;
							}
						}
					}
				}
				StatusAnimationItem statusAnimationItem3 = currentDesignerViewModel.StatusAnimationList.SingleOrDefault((StatusAnimationItem l) => l.ElementName == CurrentElementName && l.IsDefault);
				if (statusAnimationItem3 != null)
				{
					statusAnimationItem3.ColorType = DefaultStatusAnimationItem.ColorType;
					statusAnimationItem3.Color = DefaultStatusAnimationItemColor;
				}
				else
				{
					DefaultStatusAnimationItem.Color = DefaultStatusAnimationItemColor;
					currentDesignerViewModel.StatusAnimationList.Add(DefaultStatusAnimationItem);
				}
			}
			RequestClose(true);
		}
		else if (flag == 2)
		{
			RequestClose(true);
		}
	}

	public void ClearTriggerListSelected()
	{
		if (TriggerList == null)
		{
			return;
		}
		foreach (StatusTriggerItem trigger in TriggerList)
		{
			trigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
		}
	}
}
