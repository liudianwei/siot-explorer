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

public class TankAnimationViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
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

	public class TextStyleInfo
	{
		public int Type { get; set; }

		public string Name { get; set; }
	}

	public class FillDirectionInfo
	{
		public int Type { get; set; }

		public string Name { get; set; }
	}

	private DataGrid DataGrid;

	private Tank DemoControl;

	private int m_textStyle;

	private int m_fillDirection;

	private TankOrientation m_tankOrientation;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string oldDecimalCount;

	private double oldFontSize;

	private int addCount;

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

	public string FillTagName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FillTagName");
			}
		}
	}

	public string FillTagDataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FillTagDataType");
			}
		}
	}

	public string DecimalCount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DecimalCount");
			}
		}
	}

	public string Desc
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Desc");
			}
		}
	}

	public string Unit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Unit");
			}
		}
	}

	public double CornerRadius
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("CornerRadius");
			}
		}
	}

	public Brush Fill
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Fill");
			}
		}
	}

	public double TankWall
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("TankWall");
			}
		}
	}

	public Brush TankWallFill
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TankWallFill");
			}
		}
	}

	public string FontColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FontColor");
			}
		}
	}

	public double FontSize
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("FontSize");
			}
		}
	}

	public bool IsPercentage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsPercentage");
			}
		}
	}

	public List<TextStyleInfo> TextStyleList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TextStyleList");
			}
		}
	}

	public int TextStyle
	{
		get
		{
			return m_textStyle;
		}
		set
		{
			if (m_textStyle != value)
			{
				if (value == 2)
				{
					Unit = "%";
				}
				else if (m_textStyle == 2)
				{
					Unit = "";
				}
				m_textStyle = value;
				OnPropertyChanged("TextStyle");
				RefreshTextStyle();
			}
		}
	}

	public string TagNameMin
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagNameMin");
			}
		}
	}

	public string TagDataTypeMin
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagDataTypeMin");
			}
		}
	}

	public string TagNameMax
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagNameMax");
			}
		}
	}

	public string TagDataTypeMax
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagDataTypeMax");
			}
		}
	}

	public List<FillDirectionInfo> FillDirectionList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("FillDirectionList");
			}
		}
	}

	public int FillDirection
	{
		get
		{
			return m_fillDirection;
		}
		set
		{
			if (m_fillDirection != value)
			{
				m_fillDirection = value;
				OnPropertyChanged("FillDirection");
				RefreshFillDirection();
			}
		}
	}

	public TriggerItem CurrentTrigger
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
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

	public AuxiliaryLine2 CurrentAuxiliaryLine
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentAuxiliaryLine");
			}
		}
	}

	public ObservableCollection<AuxiliaryLine2> AuxiliaryLines
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AuxiliaryLines");
			}
		}
	}

	public double TankLiquidHeight
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("TankLiquidHeight");
			}
		}
	}

	public double TankLiquidMin
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("TankLiquidMin");
			}
		}
	}

	public double TankLiquidMax
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("TankLiquidMax");
			}
		}
	}

	public string TankText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TankText");
			}
		}
	}

	public TankOrientation TankOrientation
	{
		get
		{
			return m_tankOrientation;
		}
		set
		{
			if (m_tankOrientation != value)
			{
				m_tankOrientation = value;
				OnPropertyChanged("TankOrientation");
				RefreshTankOrientation();
			}
		}
	}

	public Transform DirectionRenderTransform
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DirectionRenderTransform");
			}
		}
	}

	public TankAnimationViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		FillTagName = "30";
		DecimalCount = "0";
		Unit = "%";
		FontColor = "#393939";
		FontSize = 20.0;
		IsPercentage = true;
		m_textStyle = 2;
		TagNameMin = "0";
		TagNameMax = "100";
		m_fillDirection = 2;
		DefaultColor = "#16DAEA";
		AuxiliaryLines = new ObservableCollection<AuxiliaryLine2>();
		TankLiquidHeight = 30.0;
		TankLiquidMax = 100.0;
		TankText = "30%";
		m_tankOrientation = TankOrientation.Up;
		DirectionRenderTransform = new RotateTransform(0.0);
		oldDecimalCount = "0";
		oldFontSize = 20.0;
		SYCLog.Info($"【{argElementName}】矩形填充控件进行动画配置");
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		RefreshTextStyleList();
		RefreshFillDirectionList();
		RefreshTankOrientation();
		Load();
		RefreshTextStyle();
	}

	~TankAnimationViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	protected override void OnClose()
	{
		base.OnClose();
		SYCLog.Info($"【{CurrentElementName}】矩形填充控件退出动画配置");
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
	}

	public void FillTagName_TextChanged()
	{
	}

	public void SelectFillTagNameAddress()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			FillTagName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			FillTagDataType = commonVariableChoseViewModel.SelectedItems[0].VariableDataType;
		}
		RefreshTriggerComboBoxList();
	}

	public void DecimalCount_GotFocus()
	{
		oldDecimalCount = DecimalCount;
	}

	public void DecimalCount_LostFocus()
	{
		int result = 0;
		if (!int.TryParse(DecimalCount, out result))
		{
			SYCMessageBox.Show("小数位数必须为正整数，请重新输入！");
			DecimalCount = oldDecimalCount;
		}
		else if (result < 0)
		{
			SYCMessageBox.Show("小数位数必须为正整数，请重新输入！");
			DecimalCount = oldDecimalCount;
		}
		RefreshTankText();
	}

	public void FontSize_GotFocus()
	{
		oldFontSize = FontSize;
	}

	public void FontSize_LostFocus()
	{
		if (FontSize < 0.0)
		{
			SYCMessageBox.Show("字号必须为正整数，请重新输入！");
			FontSize = oldFontSize;
		}
	}

	public void Unit_LostFocus()
	{
		RefreshTankText();
	}

	public void SelectFontColor()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush((Color)ColorConverter.ConvertFromString(FontColor)), (SolidColorBrush b) =>
		{
			FontColor = b.Color.ToString();
		});
	}

	private void RefreshTextStyleList()
	{
		List<TextStyleInfo> list = new List<TextStyleInfo>();
		list.Add(new TextStyleInfo
		{
			Type = 1,
			Name = "原始值"
		});
		list.Add(new TextStyleInfo
		{
			Type = 2,
			Name = "百分比"
		});
		list.Add(new TextStyleInfo
		{
			Type = 3,
			Name = "不显示"
		});
		TextStyleList = list;
	}

	private void RefreshTextStyle()
	{
		switch (TextStyle)
		{
		case 1:
			IsPercentage = false;
			break;
		case 2:
			IsPercentage = true;
			break;
		case 3:
			IsPercentage = false;
			DecimalCount = "0";
			break;
		}
		RefreshTankText();
	}

	public void TagNameMin_TextChanged()
	{
	}

	public void SelectTagNameMinAddress()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			TagNameMin = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			TagDataTypeMin = commonVariableChoseViewModel.SelectedItems[0].VariableDataType;
		}
	}

	public void TagNameMax_TextChanged()
	{
	}

	public void SelectTagNameMaxAddress()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			TagNameMax = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			TagDataTypeMax = commonVariableChoseViewModel.SelectedItems[0].VariableDataType;
		}
	}

	private void RefreshFillDirectionList()
	{
		List<FillDirectionInfo> list = new List<FillDirectionInfo>();
		list.Add(new FillDirectionInfo
		{
			Type = 0,
			Name = "往左"
		});
		list.Add(new FillDirectionInfo
		{
			Type = 2,
			Name = "往上"
		});
		list.Add(new FillDirectionInfo
		{
			Type = 4,
			Name = "往右"
		});
		list.Add(new FillDirectionInfo
		{
			Type = 8,
			Name = "往下"
		});
		FillDirectionList = list;
	}

	private void RefreshTankOrientation()
	{
		switch (TankOrientation)
		{
		case TankOrientation.Left:
			if (DirectionRenderTransform is RotateTransform rotateTransform4)
			{
				rotateTransform4.Angle = -90.0;
				FillDirection = 0;
			}
			break;
		case TankOrientation.Up:
			if (DirectionRenderTransform is RotateTransform rotateTransform2)
			{
				rotateTransform2.Angle = 0.0;
				FillDirection = 2;
			}
			break;
		case TankOrientation.Right:
			if (DirectionRenderTransform is RotateTransform rotateTransform3)
			{
				rotateTransform3.Angle = 90.0;
				FillDirection = 4;
			}
			break;
		case TankOrientation.Down:
			if (DirectionRenderTransform is RotateTransform rotateTransform)
			{
				rotateTransform.Angle = 180.0;
				FillDirection = 8;
			}
			break;
		}
	}

	private void RefreshFillDirection()
	{
		switch (FillDirection)
		{
		case 0:
			if (DirectionRenderTransform is RotateTransform rotateTransform4)
			{
				rotateTransform4.Angle = -90.0;
				TankOrientation = TankOrientation.Left;
			}
			break;
		case 2:
			if (DirectionRenderTransform is RotateTransform rotateTransform2)
			{
				rotateTransform2.Angle = 0.0;
				TankOrientation = TankOrientation.Up;
			}
			break;
		case 4:
			if (DirectionRenderTransform is RotateTransform rotateTransform3)
			{
				rotateTransform3.Angle = 90.0;
				TankOrientation = TankOrientation.Right;
			}
			break;
		case 8:
			if (DirectionRenderTransform is RotateTransform rotateTransform)
			{
				rotateTransform.Angle = 180.0;
				TankOrientation = TankOrientation.Down;
			}
			break;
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

	public void Load()
	{
		TriggerList = new ObservableCollection<TriggerItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		TankAnimationItem tankAnimationItem = currentDesignerViewModel.TankAnimationList.FirstOrDefault((TankAnimationItem l) => l.ElementName == CurrentElementName);
		if (tankAnimationItem != null)
		{
			FillTagName = tankAnimationItem.FillTagName;
			FillTagDataType = tankAnimationItem.FillTagDataType;
			DecimalCount = tankAnimationItem.DecimalCount;
			Desc = tankAnimationItem.Desc;
			Unit = tankAnimationItem.Unit;
			FontColor = tankAnimationItem.FontColor;
			FontSize = tankAnimationItem.FontSize;
			m_textStyle = tankAnimationItem.TextStyle;
			TagNameMin = tankAnimationItem.TagNameMin;
			TagDataTypeMin = tankAnimationItem.TagDataTypeMin;
			TagNameMax = tankAnimationItem.TagNameMax;
			TagDataTypeMax = tankAnimationItem.TagDataTypeMax;
			List<TankFillAnimationItem> list = tankAnimationItem.TankFillAnimationList.Where((TankFillAnimationItem l) => !l.IsDefault).ToList();
			if (list != null && list.Count > 0)
			{
				int num = TriggerList.Count;
				foreach (TankFillAnimationItem item2 in list.OrderBy((TankFillAnimationItem l) => l.NO))
				{
					num++;
					List<string> conditionList = ConditionHelper.GetConditionList(FillTagDataType);
					TriggerItem triggerItem = new TriggerItem
					{
						NO = num,
						ID = item2.ID,
						ComboBoxList = conditionList,
						ComboBoxSelectItem = item2.Condition,
						Color = item2.Color,
						Compare = item2.Compare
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
			TankFillAnimationItem tankFillAnimationItem = tankAnimationItem.TankFillAnimationList.SingleOrDefault((TankFillAnimationItem l) => l.IsDefault);
			if (tankFillAnimationItem != null)
			{
				DefaultColor = tankFillAnimationItem.Color;
			}
			List<TankAuxiliaryLineItem> list2 = tankAnimationItem.TankAuxiliaryLineList.ToList();
			if (list2 != null && list2.Count > 0)
			{
				int num2 = AuxiliaryLines.Count;
				foreach (TankAuxiliaryLineItem item3 in list2.OrderBy((TankAuxiliaryLineItem l) => l.NO))
				{
					num2++;
					AuxiliaryLine2 item = new AuxiliaryLine2
					{
						NO = num2,
						ID = item3.ID,
						TagName = item3.TagName,
						TagDataType = item3.TagDataType,
						Color = item3.Color
					};
					AuxiliaryLines.Add(item);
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
				ComboBoxList = ConditionHelper.GetConditionList(FillTagDataType),
				ComboBoxSelectItem = "==",
				Compare = "",
				Color = "#16DAEA"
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
			List<string> conditionList = ConditionHelper.GetConditionList(FillTagDataType);
			TriggerItem triggerItem = new TriggerItem
			{
				NO = triggerListMaxNO + 1,
				ID = Guid.NewGuid().ToString(),
				ComboBoxList = conditionList,
				Compare = "",
				Color = "#16DAEA"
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
		Color color = (Color)ColorConverter.ConvertFromString("#16DAEA");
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

	public void SelectDefaultColor()
	{
		CurrentTrigger = null;
		ColorPicker.GetSolidColorBrush(new SolidColorBrush((Color)ColorConverter.ConvertFromString(DefaultColor)), (SolidColorBrush b) =>
		{
			DefaultColor = b.Color.ToString();
		});
	}

	private void RefreshTriggerComboBoxList()
	{
		List<string> conditionList = ConditionHelper.GetConditionList(FillTagDataType);
		foreach (TriggerItem trigger in TriggerList)
		{
			trigger.ComboBoxList = conditionList;
		}
		RefreshTextDataGrid();
	}

	private void RefreshAuxiliaryLines()
	{
		if (DemoControl == null || AuxiliaryLines == null)
		{
			return;
		}
		foreach (AuxiliaryLine2 auxiliaryLine in AuxiliaryLines)
		{
			if (string.IsNullOrEmpty(auxiliaryLine.TagDataType))
			{
				double result = 0.0;
				double.TryParse(auxiliaryLine.TagName, out result);
				DemoControl.AddAuxiliaryLine(auxiliaryLine.ID, result, auxiliaryLine.Color);
			}
			else
			{
				addCount++;
				DemoControl?.AddAuxiliaryLine(auxiliaryLine.ID, addCount + 10, auxiliaryLine.Color);
			}
		}
	}

	public void AddAuxiliaryLine()
	{
		int num = 0;
		if (AuxiliaryLines.Count > 0)
		{
			num = AuxiliaryLines.Max((AuxiliaryLine2 l) => l.NO);
		}
		num++;
		addCount++;
		AuxiliaryLine2 auxiliaryLine = new AuxiliaryLine2
		{
			ID = Guid.NewGuid().ToString(),
			NO = num,
			Color = "#FF732E"
		};
		AuxiliaryLines.Add(auxiliaryLine);
		DemoControl?.AddAuxiliaryLine(auxiliaryLine.ID, addCount + 10, auxiliaryLine.Color);
	}

	public void DeleteAuxiliaryLine()
	{
		if (CurrentAuxiliaryLine == null)
		{
			return;
		}
		DemoControl?.DeleteAuxiliaryLine(CurrentAuxiliaryLine.ID);
		AuxiliaryLines.Remove(CurrentAuxiliaryLine);
		int num = 1;
		foreach (AuxiliaryLine2 auxiliaryLine in AuxiliaryLines)
		{
			auxiliaryLine.NO = num;
			num++;
		}
	}

	public void AuxiliaryLineTagName_TextChanged()
	{
	}

	public void SelectAuxiliaryLineTagNameAddress()
	{
		if (CurrentAuxiliaryLine == null)
		{
			return;
		}
		AuxiliaryLine2 auxiliaryLine = AuxiliaryLines.SingleOrDefault((AuxiliaryLine2 l) => l.ID == CurrentAuxiliaryLine.ID);
		if (auxiliaryLine != null)
		{
			CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
			if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
			{
				auxiliaryLine.TagName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
				auxiliaryLine.TagDataType = commonVariableChoseViewModel.SelectedItems[0].VariableDataType;
			}
		}
	}

	public void SelectAuxiliaryLineFontColor()
	{
		if (CurrentAuxiliaryLine == null)
		{
			return;
		}
		AuxiliaryLine2 item = AuxiliaryLines.SingleOrDefault((AuxiliaryLine2 l) => l.ID == CurrentAuxiliaryLine.ID);
		if (item == null)
		{
			return;
		}
		ColorPicker.GetSolidColorBrush(new SolidColorBrush((Color)ColorConverter.ConvertFromString(item.Color)), (SolidColorBrush b) =>
		{
			item.Color = b.Color.ToString();
			if (DemoControl != null)
			{
				DemoControl?.SetAuxiliaryLineStroke(item.ID, item.Color);
			}
		});
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as Tank;
		RefreshAuxiliaryLines();
	}

	private void RefreshTankText()
	{
		if (TextStyle == 3)
		{
			TankText = "";
			return;
		}
		if (TextStyle == 2)
		{
			double num = 0.0;
			if (TankLiquidHeight > TankLiquidMin && TankLiquidMax > TankLiquidMin)
			{
				num = (TankLiquidHeight - TankLiquidMin) / (TankLiquidMax - TankLiquidMin) * 100.0;
			}
			string text = "#0";
			int result = 0;
			int.TryParse(DecimalCount, out result);
			if (result > 0)
			{
				text = "#0.";
				for (int i = 0; i < result; i++)
				{
					text += "0";
				}
			}
			string arg = num.ToString(text);
			TankText = $"{arg}{Unit}";
			return;
		}
		if (TextStyle == 1)
		{
			int num2 = 30;
			string text2 = "#0";
			int result2 = 0;
			int.TryParse(DecimalCount, out result2);
			if (result2 > 0)
			{
				text2 = "#0.";
				for (int j = 0; j < result2; j++)
				{
					text2 += "0";
				}
			}
			string arg2 = num2.ToString(text2);
			TankText = $"{arg2}{Unit}";
			return;
		}
		int num3 = 30;
		string text3 = "#0";
		int result3 = 0;
		int.TryParse(DecimalCount, out result3);
		if (result3 > 0)
		{
			text3 = "#0.";
			for (int k = 0; k < result3; k++)
			{
				text3 += "0";
			}
		}
		string arg3 = num3.ToString(text3);
		if (!string.IsNullOrEmpty(FillTagDataType))
		{
			arg3 = FillTagName;
		}
		else if (!string.IsNullOrEmpty(FillTagName))
		{
			double result4 = 0.0;
			if (double.TryParse(FillTagName, out result4))
			{
				arg3 = result4.ToString(text3);
			}
		}
		TankText = $"{arg3}{Unit}";
	}

	public void Confirm()
	{
		DataGridCommitEdit();
		RequestClose(true);
	}
}
