using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.PopUpControls;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class FlowPipeAnimationViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class TriggerItem
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public string ID { get; set; }

		public List<string> ComboBoxList { get; set; }

		public string ComboBoxSelectItem { get; set; }

		public string Compare { get; set; }

		public string Color { get; set; }
	}

	public class SpeedTriggerItem
	{
		public string Speed { get; set; }

		public string Direction { get; set; }

		public string Desc { get; set; }
	}

	private new Window MainWindow;

	private DataGrid DataGrid;

	private FlowPipe DemoControl;

	private TriggerItem m_currentTrigger;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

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

	public string LineTagName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("LineTagName");
			}
		}
	}

	public string LineTagDataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("LineTagDataType");
			}
		}
	}

	public TriggerItem CurrentTrigger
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
			}
		}
	}

	public ObservableCollection<TriggerItem> TriggerList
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

	public Visibility LineVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("LineVisibility");
			}
		}
	}

	public string DefaultColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DefaultColor");
			}
		}
	}

	public FlowSpeed DemoFlowSpeed
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("DemoFlowSpeed");
			}
		}
	}

	public Brush DemoFill
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DemoFill");
			}
		}
	}

	public string SpeedTagName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SpeedTagName");
			}
		}
	}

	public string SpeedTagDataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SpeedTagDataType");
			}
		}
	}

	public ObservableCollection<SpeedTriggerItem> SpeedTriggerList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SpeedTriggerList");
			}
		}
	}

	public FlowPipeAnimationViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		DefaultColor = "#5387E9";
		SYCLog.Info($"【{argElementName}】管道流动控件进行动画配置");
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		LoadTriggerList();
		DemoFill = new LinearGradientBrush
		{
			StartPoint = new Point(0.0, 0.5),
			EndPoint = new Point(1.0, 0.5),
			GradientStops = new GradientStopCollection
			{
				new GradientStop((Color)ColorConverter.ConvertFromString("#858A93"), 0.0),
				new GradientStop((Color)ColorConverter.ConvertFromString("#DEE2E8"), 0.5),
				new GradientStop((Color)ColorConverter.ConvertFromString("#858A93"), 1.0)
			},
			RelativeTransform = new RotateTransform(90.0, 0.5, 0.5)
		};
		SpeedTriggerList = new ObservableCollection<SpeedTriggerItem>
		{
			new SpeedTriggerItem
			{
				Speed = "1、2、3",
				Direction = "正向",
				Desc = "1慢速、2中速、3快速"
			},
			new SpeedTriggerItem
			{
				Speed = "0",
				Direction = "\\",
				Desc = "0（静止不流动）"
			},
			new SpeedTriggerItem
			{
				Speed = "-1、-2、-3",
				Direction = "反向",
				Desc = "-1慢速、-2中速、-3快速"
			},
			new SpeedTriggerItem
			{
				Speed = "True",
				Direction = "正向",
				Desc = "2"
			},
			new SpeedTriggerItem
			{
				Speed = "False",
				Direction = "\\",
				Desc = "0（静止不流动）"
			}
		};
	}

	~FlowPipeAnimationViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	protected override void OnClose()
	{
		base.OnClose();
		SYCLog.Info($"【{CurrentElementName}】管道流动控件退出动画配置");
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
	}

	public void LineTagName_TextChanged()
	{
	}

	public void SelectLineTagNameAddress()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(new List<string>());
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			LineTagName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			LineTagDataType = commonVariableChoseViewModel.SelectedItems[0].VariableDataType;
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
	}

	public void DataGridCommitEdit()
	{
		if (DataGrid != null)
		{
			DataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshDataGrid()
	{
		if (DataGrid != null)
		{
			DataGridCommitEdit();
			DataGrid.Items.Refresh();
		}
	}

	public void LoadTriggerList()
	{
		TriggerList = new ObservableCollection<TriggerItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		FlowPipeAnimationItem flowPipeAnimationItem = currentDesignerViewModel.FlowPipeAnimationList.FirstOrDefault((FlowPipeAnimationItem l) => l.ElementName == CurrentElementName);
		if (flowPipeAnimationItem != null)
		{
			LineTagName = flowPipeAnimationItem.LineTagName;
			LineTagDataType = flowPipeAnimationItem.LineTagDataType;
			SpeedTagName = flowPipeAnimationItem.SpeedTagName;
			SpeedTagDataType = flowPipeAnimationItem.SpeedTagDataType;
			List<FlowPipeLineAnimationItem> list = flowPipeAnimationItem.FlowPipeLineAnimationList.Where((FlowPipeLineAnimationItem l) => !l.IsDefault).ToList();
			if (list != null && list.Count > 0)
			{
				int num = TriggerList.Count;
				foreach (FlowPipeLineAnimationItem item in list.OrderBy((FlowPipeLineAnimationItem l) => l.NO))
				{
					num++;
					List<string> conditionList = ConditionHelper.GetConditionList();
					TriggerItem triggerItem = new TriggerItem
					{
						NO = num,
						ID = item.ID,
						ComboBoxList = conditionList,
						ComboBoxSelectItem = item.Condition,
						Color = item.Color,
						Compare = item.Compare
					};
					if (triggerItem.NO == 1)
					{
						triggerItem.Up = false;
					}
					else if (triggerItem.NO == list.Count)
					{
						triggerItem.Down = false;
					}
					TriggerList.Add(triggerItem);
				}
			}
		}
		RefreshTriggerList();
	}

	public void LoadDefaultTriggerList()
	{
		if (TriggerList != null)
		{
			TriggerItem item = new TriggerItem
			{
				NO = TriggerList.Count + 1,
				ID = Guid.NewGuid().ToString(),
				ComboBoxList = ConditionHelper.GetConditionList(),
				ComboBoxSelectItem = "==",
				Compare = "",
				Color = "#5387E9"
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
		return TriggerList.Max((TriggerItem l) => l.NO);
	}

	public void AddDefaultTriggerItem()
	{
		if (TriggerList != null)
		{
			int triggerListMaxNO = GetTriggerListMaxNO();
			List<string> conditionList = ConditionHelper.GetConditionList();
			TriggerItem triggerItem = new TriggerItem
			{
				NO = triggerListMaxNO + 1,
				ID = Guid.NewGuid().ToString(),
				ComboBoxList = conditionList,
				Compare = "",
				Color = "#5387E9"
			};
			if (conditionList != null && conditionList.Count > 0)
			{
				triggerItem.ComboBoxSelectItem = conditionList.FirstOrDefault();
			}
			TriggerList.Add(triggerItem);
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
		DataGrid.SelectedIndex = selectedIndex;
	}

	public void RefreshTriggerList()
	{
		if (TriggerList == null || TriggerList.Count <= 0)
		{
			return;
		}
		int num = TriggerList.Min((TriggerItem l) => l.NO);
		int num2 = TriggerList.Max((TriggerItem l) => l.NO);
		foreach (TriggerItem item in TriggerList.OrderBy((TriggerItem l) => l.NO))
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
		List<TriggerItem> list = TriggerList.OrderBy((TriggerItem l) => l.NO).ToList();
		TriggerList = new ObservableCollection<TriggerItem>(list);
	}

	public void SetItemUp(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: TriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<TriggerItem> enumerable = TriggerList.Where((TriggerItem l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((TriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			TriggerItem triggerItem = TriggerList.SingleOrDefault((TriggerItem l) => l.NO == index);
			TriggerItem triggerItem2 = TriggerList.SingleOrDefault((TriggerItem l) => l.NO == exchangeIndex);
			if (triggerItem != null && triggerItem2 != null)
			{
				triggerItem.NO = exchangeIndex;
				triggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemDown(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: TriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<TriggerItem> enumerable = TriggerList.Where((TriggerItem l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((TriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			TriggerItem triggerItem = TriggerList.SingleOrDefault((TriggerItem l) => l.NO == index);
			TriggerItem triggerItem2 = TriggerList.SingleOrDefault((TriggerItem l) => l.NO == exchangeIndex);
			if (triggerItem != null && triggerItem2 != null)
			{
				triggerItem.NO = exchangeIndex;
				triggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemTop(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: TriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		TriggerItem triggerItem = TriggerList.SingleOrDefault((TriggerItem l) => l.NO == index);
		if (triggerItem != null)
		{
			IEnumerable<TriggerItem> enumerable = TriggerList.Where((TriggerItem l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (TriggerItem item in enumerable)
				{
					item.NO++;
				}
			}
			triggerItem.NO = 1;
		}
		RefreshTriggerList();
	}

	public void SetItemBottom(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: TriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList != null)
		{
			int num = TriggerList.Max((TriggerItem l) => l.NO);
			TriggerItem triggerItem = TriggerList.SingleOrDefault((TriggerItem l) => l.NO == index);
			if (triggerItem != null)
			{
				triggerItem.NO = num + 1;
			}
			RefreshTriggerList();
		}
	}

	public void DataGridDelete()
	{
		if (CurrentTrigger == null || SYCMessageBox.Show($"确定删除<{CurrentTrigger.ComboBoxSelectItem}{CurrentTrigger.Compare}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
		{
			return;
		}
		TriggerItem triggerItem = TriggerList.SingleOrDefault((TriggerItem l) => l.ID == CurrentTrigger.ID);
		if (triggerItem != null)
		{
			TriggerList.Remove(triggerItem);
			RefreshTriggerList();
		}
		int num = 1;
		foreach (TriggerItem trigger in TriggerList)
		{
			trigger.NO = num;
			num++;
		}
		RefreshTextDataGrid();
		if (TriggerList.Count == 0)
		{
			DataGrid.SelectedIndex = 0;
		}
	}

	public void RefreshTextDataGrid()
	{
		if (DataGrid != null)
		{
			DataGridCommitEdit();
			DataGrid.Items.Refresh();
		}
	}

	public void SelectColor()
	{
		if (CurrentTrigger == null)
		{
			return;
		}
		Color color = Colors.White;
		try
		{
			if (!string.IsNullOrEmpty(CurrentTrigger.Color))
			{
				color = (Color)ColorConverter.ConvertFromString(CurrentTrigger.Color);
			}
		}
		catch
		{
		}
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(color), (SolidColorBrush b) =>
		{
			CurrentTrigger.Color = b.Color.ToString();
			RefreshTextDataGrid();
		});
	}

	public void SelectDefaultColorStyle()
	{
		CurrentTrigger = null;
		ColorPicker.GetSolidColorBrush(new SolidColorBrush((Color)ColorConverter.ConvertFromString(DefaultColor)), (SolidColorBrush b) =>
		{
			DefaultColor = b.Color.ToString();
		});
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as FlowPipe;
	}

	public void SpeedTagName_TextChanged()
	{
		if (string.IsNullOrEmpty(SpeedTagName))
		{
			return;
		}
		int num = 0;
		double result = 0.0;
		bool result2 = false;
		if (double.TryParse(SpeedTagName, out result))
		{
			num = (int)Math.Truncate(result);
			if (num > 3)
			{
				num = 3;
			}
			else if (num < -3)
			{
				num = -3;
			}
			DemoFlowSpeed = (FlowSpeed)num;
		}
		else if (bool.TryParse(SpeedTagName, out result2))
		{
			if (result2)
			{
				DemoFlowSpeed = FlowSpeed.ForwardLevel2;
			}
			else
			{
				DemoFlowSpeed = FlowSpeed.Level0;
			}
		}
		else
		{
			DemoFlowSpeed = FlowSpeed.ForwardLevel2;
		}
	}

	public void SelectSpeedTagNameAddress()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			SpeedTagName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			SpeedTagDataType = commonVariableChoseViewModel.SelectedItems[0].VariableDataType;
		}
	}

	public void Confirm()
	{
		RequestClose(true);
	}
}
