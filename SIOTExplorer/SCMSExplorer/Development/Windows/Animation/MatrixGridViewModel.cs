using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.PopUpControls;
using SYCCustomControl;
using Stylet;
using Xceed.Wpf.Toolkit;

namespace SCMSExplorer.Development.Windows.Animation;

public class MatrixGridViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class MatrixDataItem : ValidatingModelBase
	{
		public string ID
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("ID");
				}
			}
		}

		public bool IsSetMatrix
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("IsSetMatrix");
				}
			}
		}

		public bool CanRefreshMatrixGrid
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("CanRefreshMatrixGrid");
				}
			}
		}

		public int No
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("No");
				}
			}
		}

		public string Name
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("Name");
				}
			}
		}

		public string NameType
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("NameType");
				}
			}
		}

		public double MatrixGridWidth
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!(field == value))
				{
					field = value;
					OnPropertyChanged("MatrixGridWidth");
				}
			}
		}

		public double MatrixGridHeight
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!(field == value))
				{
					field = value;
					OnPropertyChanged("MatrixGridHeight");
				}
			}
		}

		public string MatrixGridFormat
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("MatrixGridFormat");
				}
			}
		}

		public int MatrixGridIndex
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("MatrixGridIndex");
				}
			}
		}

		public MatrixGridRowDataCollection MatrixGridRowDatas
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					OnPropertyChanged("MatrixGridRowDatas");
				}
			}
		}

		public MatrixGridColumnDataCollection MatrixGridColumnDatas
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					OnPropertyChanged("MatrixGridColumnDatas");
				}
			}
		}

		public MatrixGridDataCollection MatrixGridDatas
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					OnPropertyChanged("MatrixGridDatas");
				}
			}
		}

		public MatrixDataItem()
		{
			CanRefreshMatrixGrid = true;
			MatrixGridIndex = 1;
			MatrixGridRowDatas = new MatrixGridRowDataCollection();
			MatrixGridColumnDatas = new MatrixGridColumnDataCollection();
			MatrixGridDatas = new MatrixGridDataCollection();
		}
	}

	public class TriggerItem : ValidatingModelBase
	{
		public bool Up
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("Up");
				}
			}
		}

		public bool Down
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("Down");
				}
			}
		}

		public int NO
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("NO");
				}
			}
		}

		public Brush ConfigureColor
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					OnPropertyChanged("ConfigureColor");
				}
			}
		}

		public string ID
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("ID");
				}
			}
		}

		public string FillColor
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("FillColor");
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

		public List<string> ComboBoxList
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					OnPropertyChanged("ComboBoxList");
				}
			}
		}

		public string ComboBoxSelectItem
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("ComboBoxSelectItem");
				}
			}
		}

		public string TagName
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("TagName");
				}
			}
		}

		public string TagType
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("TagType");
				}
			}
		}

		public TriggerItem()
		{
			Up = true;
			Down = true;
			ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
		}
	}

	private new Window MainWindow;

	private ScrollViewer scrollViewer;

	private DataGrid DataGrid;

	private Dictionary<string, string> tags = new Dictionary<string, string>();

	private string monitorName = "监测";

	private string setName = "设定";

	private int currentSelectRow;

	private int currentSelectColumn;

	private string errorFillColor = "#8F2626";

	private string selectFillColor = "#153C43";

	private string defaultFillColor = "#222222";

	private double defaultWidth = 170.0;

	private double defaultHeight = 32.0;

	private double noWidth = 34.0;

	private double titleHeight = 38.0;

	private int m_row = 4;

	private int m_column = 4;

	private bool m_hasColorStyle;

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

	public int Row
	{
		get
		{
			return m_row;
		}
		set
		{
			if (m_row != value)
			{
				m_row = value;
				OnPropertyChanged("Row");
				RefreshMatrixGridAll();
			}
		}
	}

	public int Column
	{
		get
		{
			return m_column;
		}
		set
		{
			if (m_column != value)
			{
				m_column = value;
				OnPropertyChanged("Column");
				RefreshMatrixGridAll();
			}
		}
	}

	public double MatrixGridWidth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("MatrixGridWidth");
			}
		}
	}

	public double MatrixGridHeight
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("MatrixGridHeight");
			}
		}
	}

	public MatrixDataItem CurrentMatrixGridData
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentMatrixGridData");
			}
		}
	}

	public ObservableCollection<MatrixDataItem> MatrixGridDatas
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("MatrixGridDatas");
			}
		}
	}

	public Visibility ColorStyleButtonVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ColorStyleButtonVisibility");
			}
		}
	}

	public bool HasColorStyle
	{
		get
		{
			return m_hasColorStyle;
		}
		set
		{
			if (m_hasColorStyle != value)
			{
				m_hasColorStyle = value;
				OnPropertyChanged("HasColorStyle");
				if (m_hasColorStyle)
				{
					ColorStyleButtonVisibility = Visibility.Collapsed;
				}
				else
				{
					ColorStyleButtonVisibility = Visibility.Visible;
				}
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
				ClearTriggerListSelected();
				RefreshDataGrid();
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

	public string TriggerFillColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TriggerFillColor");
			}
		}
	}

	public string TriggerFontColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TriggerFontColor");
			}
		}
	}

	public string TriggerText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TriggerText");
			}
		}
	}

	public MatrixGridViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		MatrixGridDatas = new ObservableCollection<MatrixDataItem>();
		TriggerList = new ObservableCollection<TriggerItem>();
		TriggerFillColor = "#4270E4";
		TriggerFontColor = "#FFFFFF";
		TriggerText = "";
		SYCLog.Info($"【{argElementName}】单点矩阵控件进行动画配置");
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		RefreshTags();
		RefreshMatrixGridSize();
		Load();
	}

	~MatrixGridViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	protected override void OnClose()
	{
		base.OnClose();
		SYCLog.Info($"【{CurrentElementName}】单点矩阵控件退出动画配置");
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
	}

	public void RowValueChanged()
	{
		if (Row < 1)
		{
			SYCMessageBox.Show("矩阵行、列数不能小于1！");
			Row = 1;
		}
	}

	public void ColumnValueChanged()
	{
		if (Column < 1)
		{
			SYCMessageBox.Show("矩阵行、列数不能小于1！");
			Column = 1;
		}
	}

	private void RefreshTags()
	{
	}

	private void Load()
	{
		List<MatrixDataItem> list = new List<MatrixDataItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			MatrixGridAnimationItem matrixGridAnimationItem = currentDesignerViewModel.MatrixGridAnimationList.FirstOrDefault((MatrixGridAnimationItem l) => l.ElementName == CurrentElementName);
			if (matrixGridAnimationItem != null)
			{
				int num = matrixGridAnimationItem.MatrixGridList.Count();
				Row = (matrixGridAnimationItem.Row + 1) / 2;
				Column = (matrixGridAnimationItem.Column + 1) / (num + 1);
				MatrixGridItem monitor = matrixGridAnimationItem.MatrixGridList.FirstOrDefault((MatrixGridItem l) => !l.IsSetMatrix);
				if (monitor != null)
				{
					List<MatrixGridDataItem> argMatrixGridDatas = matrixGridAnimationItem.MatrixGridDatas.Where((MatrixGridDataItem l) => l.ID == monitor.ID).ToList();
					MatrixDataItem item = new MatrixDataItem
					{
						IsSetMatrix = false,
						ID = monitor.ID,
						Name = monitorName,
						NameType = monitorName,
						MatrixGridWidth = MatrixGridWidth,
						MatrixGridHeight = MatrixGridHeight,
						MatrixGridFormat = monitor.MatrixGridFormat,
						MatrixGridIndex = monitor.MatrixGridIndex,
						MatrixGridRowDatas = GetMatrixGridRowDataCollection(),
						MatrixGridColumnDatas = GetMatrixGridColumnDataCollection(),
						MatrixGridDatas = GetMatrixGridDataCollection(monitorName, monitor.No, num, argMatrixGridDatas)
					};
					list.Add(item);
				}
				int num2 = 0;
				foreach (MatrixGridItem item2 in from l in matrixGridAnimationItem.MatrixGridList
					where l.IsSetMatrix
					orderby l.No
					select l)
				{
					num2++;
					List<MatrixGridDataItem> argMatrixGridDatas2 = matrixGridAnimationItem.MatrixGridDatas.Where((MatrixGridDataItem l) => l.ID == item2.ID).ToList();
					MatrixDataItem item3 = new MatrixDataItem
					{
						IsSetMatrix = true,
						No = num2,
						ID = item2.ID,
						Name = item2.Name,
						NameType = setName,
						MatrixGridWidth = MatrixGridWidth,
						MatrixGridHeight = MatrixGridHeight,
						MatrixGridFormat = item2.MatrixGridFormat,
						MatrixGridIndex = item2.MatrixGridIndex,
						MatrixGridRowDatas = GetMatrixGridRowDataCollection(),
						MatrixGridColumnDatas = GetMatrixGridColumnDataCollection(),
						MatrixGridDatas = GetMatrixGridDataCollection(setName, item2.No, num, argMatrixGridDatas2)
					};
					list.Add(item3);
				}
				MatrixGridDatas = new ObservableCollection<MatrixDataItem>(list);
				if (matrixGridAnimationItem.HasMatrixCellStyle)
				{
					HasColorStyle = true;
					LoadTriggerList(matrixGridAnimationItem.MatrixCellStyles);
				}
				else
				{
					LoadDefaultTriggerList();
				}
			}
			else
			{
				MatrixDataItem item4 = new MatrixDataItem
				{
					IsSetMatrix = false,
					No = 0,
					ID = Guid.NewGuid().ToString(),
					Name = monitorName,
					NameType = monitorName,
					MatrixGridWidth = MatrixGridWidth,
					MatrixGridHeight = MatrixGridHeight,
					MatrixGridFormat = "",
					MatrixGridIndex = 1,
					MatrixGridRowDatas = GetMatrixGridRowDataCollection(),
					MatrixGridColumnDatas = GetMatrixGridColumnDataCollection(),
					MatrixGridDatas = GetMatrixGridDataCollection(monitorName)
				};
				list.Add(item4);
				MatrixGridDatas = new ObservableCollection<MatrixDataItem>(list);
				LoadDefaultTriggerList();
			}
		}
		RefreshTriggerList();
	}

	public void MatrixGridIndexValueChanged(object sender, RoutedEventArgs e)
	{
		if (sender is IntegerUpDown { DataContext: MatrixDataItem { MatrixGridIndex: <0 } dataContext })
		{
			SYCMessageBox.Show("起始值不能小于0！");
			dataContext.MatrixGridIndex = 0;
		}
	}

	public void ScrollViewer_Loaded(object sender, RoutedEventArgs e)
	{
		scrollViewer = sender as ScrollViewer;
	}

	public void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
		e2.RoutedEvent = UIElement.MouseWheelEvent;
		e2.Source = sender;
		scrollViewer.RaiseEvent(e2);
	}

	public void DeleteMatrixGrid()
	{
		if (CurrentMatrixGridData == null)
		{
			return;
		}
		MatrixDataItem matrixDataItem = MatrixGridDatas.FirstOrDefault((MatrixDataItem l) => l.Name == CurrentMatrixGridData.Name);
		if (matrixDataItem != null)
		{
			MatrixGridDatas.Remove(matrixDataItem);
		}
		int num = 0;
		int num2 = 65;
		foreach (MatrixDataItem item in MatrixGridDatas.OrderBy((MatrixDataItem l) => l.No))
		{
			if (item.NameType == setName)
			{
				num++;
				char c = (char)num2;
				item.Name = $"{setName}{c}";
				item.No = num;
				num2++;
			}
		}
	}

	public void AddMatrixGrid()
	{
		int count = MatrixGridDatas.Count;
		if (count >= 6)
		{
			SYCMessageBox.Show("设定矩阵的数量的上限为5个！");
			return;
		}
		int num = 0;
		if (count > 0)
		{
			num = MatrixGridDatas.Max((MatrixDataItem l) => l.No);
		}
		int num2 = 65 + num;
		num++;
		char c = (char)num2;
		MatrixDataItem item = new MatrixDataItem
		{
			IsSetMatrix = true,
			No = num,
			ID = Guid.NewGuid().ToString(),
			Name = $"{setName}{c}",
			NameType = setName,
			MatrixGridWidth = MatrixGridWidth,
			MatrixGridHeight = MatrixGridHeight,
			MatrixGridIndex = 1,
			MatrixGridRowDatas = GetMatrixGridRowDataCollection(),
			MatrixGridColumnDatas = GetMatrixGridColumnDataCollection(),
			MatrixGridDatas = GetMatrixGridDataCollection(setName)
		};
		MatrixGridDatas.Add(item);
	}

	public void CheckTag()
	{
		foreach (MatrixDataItem matrixGridData in MatrixGridDatas)
		{
			foreach (MatrixGridData matrixGridData2 in matrixGridData.MatrixGridDatas)
			{
				if (matrixGridData2.Row > 0 && matrixGridData2.Column > 0)
				{
					if (tags.ContainsKey(matrixGridData2.TagValue) && ProtocolDataType.IsNmericalDataType(tags[matrixGridData2.TagValue]))
					{
						matrixGridData2.FillColor = defaultFillColor;
					}
					else
					{
						matrixGridData2.FillColor = errorFillColor;
					}
				}
			}
		}
	}

	public void SelectTag()
	{
		bool flag = false;
		foreach (MatrixDataItem matrixGridData2 in MatrixGridDatas)
		{
			MatrixGridData matrixGridData = matrixGridData2.MatrixGridDatas.FirstOrDefault((MatrixGridData l) => l.IsSelected);
			if (matrixGridData != null)
			{
				flag = true;
				CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().ToList());
				if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
				{
					matrixGridData.TagValue = commonVariableChoseViewModel.SelectedItems[0].VariableName;
					break;
				}
			}
		}
		if (!flag)
		{
			SYCMessageBox.Show("请点击选择要修改的变量！");
		}
	}

	private void RefreshMatrixGridWidth()
	{
		MatrixGridWidth = noWidth + defaultWidth * (double)Column;
	}

	private void RefreshMatrixGridHeight()
	{
		MatrixGridHeight = titleHeight + defaultHeight * (double)Row;
	}

	public void ConfigMatrixGrid()
	{
		if (CurrentMatrixGridData == null)
		{
			return;
		}
		if (CurrentMatrixGridData.MatrixGridDatas.FirstOrDefault((MatrixGridData l) => l.IsSelected) == null)
		{
			SYCMessageBox.Show("请选择快速配置起始的单元格！");
			return;
		}
		if (string.IsNullOrEmpty(CurrentMatrixGridData.MatrixGridFormat))
		{
			SYCMessageBox.Show("格式不能为空！");
			return;
		}
		if (CurrentMatrixGridData.MatrixGridIndex < 0)
		{
			SYCMessageBox.Show("起始值不允许小于0！");
			return;
		}
		int num = currentSelectRow;
		int num2 = currentSelectColumn;
		int num3 = CurrentMatrixGridData.MatrixGridIndex;
		MatrixGridDataCollection matrixGridDatas = CurrentMatrixGridData.MatrixGridDatas;
		if (matrixGridDatas == null)
		{
			return;
		}
		for (int j = num2; j <= Column; j++)
		{
			int i;
			for (i = num; i <= Row; i++)
			{
				MatrixGridData matrixGridData = matrixGridDatas.FirstOrDefault((MatrixGridData l) => l.Row == i && l.Column == j);
				if (matrixGridData != null)
				{
					matrixGridData.TagValue = $"{CurrentMatrixGridData.MatrixGridFormat}{num3}";
					num3++;
				}
			}
			num = 1;
		}
	}

	public void MatrixGrid_Loaded(object sender, RoutedEventArgs e)
	{
		(sender as MatrixGrid).MatrixGridSelectChanged += (object o1, RoutedEventArgs e2) =>
		{
			object originalSource = e2.OriginalSource;
			if (originalSource != null && originalSource is MatrixGridReadWrite)
			{
				MatrixGridReadWrite matrixGridReadWrite = originalSource as MatrixGridReadWrite;
				currentSelectRow = matrixGridReadWrite.Row;
				currentSelectColumn = matrixGridReadWrite.Column;
				foreach (MatrixDataItem matrixGridData in MatrixGridDatas)
				{
					foreach (MatrixGridData item in matrixGridData.MatrixGridDatas.Where((MatrixGridData l) => l.IsSelected).ToList())
					{
						item.IsSelected = false;
						item.FillColor = defaultFillColor;
					}
				}
				matrixGridReadWrite.IsSelected = true;
				matrixGridReadWrite.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(selectFillColor));
			}
		};
	}

	public void ListBox_Loaded(object sender, RoutedEventArgs e)
	{
		RefreshMatrixGridAll();
	}

	private void RefreshMatrixGridSize()
	{
		RefreshMatrixGridWidth();
		RefreshMatrixGridHeight();
		foreach (MatrixDataItem matrixGridData in MatrixGridDatas)
		{
			matrixGridData.MatrixGridWidth = MatrixGridWidth;
			matrixGridData.MatrixGridHeight = MatrixGridHeight;
		}
	}

	private MatrixGridRowDataCollection GetMatrixGridRowDataCollection()
	{
		MatrixGridRowDataCollection matrixGridRowDataCollection = new MatrixGridRowDataCollection();
		for (int i = 0; i <= Row; i++)
		{
			MatrixGridRowData matrixGridRowData = new MatrixGridRowData
			{
				Row = i,
				Height = defaultHeight
			};
			if (i == 0)
			{
				matrixGridRowData.Height = titleHeight;
			}
			matrixGridRowDataCollection.Add(matrixGridRowData);
		}
		return matrixGridRowDataCollection;
	}

	private MatrixGridColumnDataCollection GetMatrixGridColumnDataCollection()
	{
		MatrixGridColumnDataCollection matrixGridColumnDataCollection = new MatrixGridColumnDataCollection();
		for (int i = 0; i <= Column; i++)
		{
			MatrixGridColumnData matrixGridColumnData = new MatrixGridColumnData
			{
				Column = i,
				Width = defaultWidth
			};
			if (i == 0)
			{
				matrixGridColumnData.Width = noWidth;
			}
			matrixGridColumnDataCollection.Add(matrixGridColumnData);
		}
		return matrixGridColumnDataCollection;
	}

	private MatrixGridDataCollection GetMatrixGridDataCollection(string argNameType, int argNo, int argMatrixAmount, List<MatrixGridDataItem> argMatrixGridDatas)
	{
		int num = argMatrixAmount + 1;
		MatrixGridDataCollection matrixGridDataCollection = new MatrixGridDataCollection();
		for (int i = 0; i <= Row; i++)
		{
			for (int j = 0; j <= Column; j++)
			{
				string tagValue = string.Empty;
				if (i > 0 && j > 0)
				{
					int row = (i - 1) * 2;
					int column = (j - 1) * num + argNo;
					MatrixGridDataItem matrixGridDataItem = argMatrixGridDatas.FirstOrDefault((MatrixGridDataItem l) => l.Row == row && l.Column == column);
					if (matrixGridDataItem != null)
					{
						tagValue = matrixGridDataItem.TagName;
					}
				}
				MatrixGridData matrixGridData = new MatrixGridData
				{
					Row = i,
					Column = j,
					TagValue = tagValue
				};
				if (i == 0 && j == 0)
				{
					matrixGridData.CellType = CellType.MatrixGridTextGrey;
				}
				else if (i == 0)
				{
					matrixGridData.TagValue = $"{argNameType}{j}";
					matrixGridData.CellType = CellType.MatrixGridTextGrey;
				}
				else if (j == 0)
				{
					matrixGridData.TagValue = $"{i}";
					matrixGridData.CellType = CellType.MatrixGridTextBlack;
				}
				else
				{
					matrixGridData.FillColor = defaultFillColor;
					matrixGridData.CellType = CellType.MatrixGridReadWriteBlack;
				}
				matrixGridDataCollection.Add(matrixGridData);
			}
		}
		return matrixGridDataCollection;
	}

	private MatrixGridDataCollection GetMatrixGridDataCollection(string argNameType)
	{
		MatrixGridDataCollection matrixGridDataCollection = new MatrixGridDataCollection();
		for (int i = 0; i <= Row; i++)
		{
			for (int j = 0; j <= Column; j++)
			{
				MatrixGridData matrixGridData = new MatrixGridData
				{
					Row = i,
					Column = j
				};
				if (i == 0 && j == 0)
				{
					matrixGridData.CellType = CellType.MatrixGridTextGrey;
				}
				else if (i == 0)
				{
					matrixGridData.TagValue = $"{argNameType}{j}";
					matrixGridData.CellType = CellType.MatrixGridTextGrey;
				}
				else if (j == 0)
				{
					matrixGridData.TagValue = $"{i}";
					matrixGridData.CellType = CellType.MatrixGridTextBlack;
				}
				else
				{
					matrixGridData.FillColor = defaultFillColor;
					matrixGridData.CellType = CellType.MatrixGridReadWriteBlack;
				}
				matrixGridDataCollection.Add(matrixGridData);
			}
		}
		return matrixGridDataCollection;
	}

	private void RefreshMatrixGridDatas()
	{
		foreach (MatrixDataItem matrixGridData2 in MatrixGridDatas)
		{
			matrixGridData2.CanRefreshMatrixGrid = false;
			matrixGridData2.MatrixGridRowDatas = GetMatrixGridRowDataCollection();
			matrixGridData2.MatrixGridColumnDatas = GetMatrixGridColumnDataCollection();
			MatrixGridDataCollection matrixGridDataCollection = new MatrixGridDataCollection();
			for (int i = 0; i <= Row; i++)
			{
				int j;
				for (j = 0; j <= Column; j++)
				{
					MatrixGridData matrixGridData = matrixGridData2.MatrixGridDatas.FirstOrDefault((MatrixGridData l) => l.Row == i && l.Column == j);
					if (matrixGridData == null)
					{
						matrixGridData = new MatrixGridData
						{
							Row = i,
							Column = j
						};
						if (i == 0 && j == 0)
						{
							matrixGridData.CellType = CellType.MatrixGridTextGrey;
						}
						else if (i == 0)
						{
							matrixGridData.TagValue = $"{matrixGridData2.NameType}{j}";
							matrixGridData.CellType = CellType.MatrixGridTextGrey;
						}
						else if (j == 0)
						{
							matrixGridData.TagValue = $"{i}";
							matrixGridData.CellType = CellType.MatrixGridTextBlack;
						}
						else
						{
							matrixGridData.FillColor = defaultFillColor;
							matrixGridData.CellType = CellType.MatrixGridReadWriteBlack;
						}
					}
					matrixGridDataCollection.Add(matrixGridData);
				}
			}
			matrixGridData2.CanRefreshMatrixGrid = true;
			matrixGridData2.MatrixGridDatas = matrixGridDataCollection;
		}
	}

	private void RefreshMatrixGridAll()
	{
		RefreshMatrixGridSize();
		RefreshMatrixGridDatas();
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
		DataGrid.SelectedIndex = -1;
	}

	private void RefreshDemo()
	{
		if (CurrentTrigger != null)
		{
			TriggerText = CurrentTrigger.TagName;
			TriggerFillColor = CurrentTrigger.FillColor;
			TriggerFontColor = CurrentTrigger.FontColor;
		}
	}

	public void DataGrid_SelectionChanged()
	{
		RefreshDemo();
	}

	public void LoadTriggerList(List<MatrixCellStyleAnimationItem> argMatrixCellStyles)
	{
		List<TriggerItem> list = new List<TriggerItem>();
		int num = 0;
		int count = argMatrixCellStyles.Count;
		if (count > 0)
		{
			foreach (MatrixCellStyleAnimationItem item in argMatrixCellStyles)
			{
				num++;
				List<string> comboBoxList = ConditionHelper.GetConditionList(item.TagDataType);
				double result = 0.0;
				if (MatrixGridDatas.Any((MatrixDataItem l) => l.Name == item.TagName) || double.TryParse(item.TagName, out result))
				{
					comboBoxList = ConditionHelper.GetAllConditionList();
				}
				TriggerItem triggerItem = new TriggerItem
				{
					NO = num,
					ComboBoxList = comboBoxList,
					ComboBoxSelectItem = item.Condition,
					ID = item.ID,
					TagName = item.TagName,
					TagType = item.TagDataType,
					FillColor = item.FillColor,
					FontColor = item.FontColor
				};
				if (triggerItem.NO == 1)
				{
					triggerItem.Up = false;
				}
				else if (triggerItem.NO == count)
				{
					triggerItem.Down = false;
				}
				list.Add(triggerItem);
			}
		}
		TriggerList = new ObservableCollection<TriggerItem>(list);
	}

	public void LoadDefaultTriggerList()
	{
		if (TriggerList != null)
		{
			List<string> allConditionList = ConditionHelper.GetAllConditionList();
			TriggerItem triggerItem = new TriggerItem
			{
				NO = 1,
				ComboBoxList = allConditionList,
				ID = Guid.NewGuid().ToString(),
				TagName = "",
				TagType = "",
				FillColor = "#4270E4",
				FontColor = "#FFFFFF",
				Up = false,
				Down = false
			};
			triggerItem.ComboBoxSelectItem = allConditionList.FirstOrDefault();
			TriggerList.Add(triggerItem);
		}
	}

	public void TagName_TextChanged()
	{
		if (CurrentTrigger == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(CurrentTrigger.TagName))
		{
			string oldCondition = CurrentTrigger.ComboBoxSelectItem;
			_ = CurrentTrigger.TagType;
			if (tags.ContainsKey(CurrentTrigger.TagName))
			{
				CurrentTrigger.TagType = tags[CurrentTrigger.TagName];
			}
			else
			{
				CurrentTrigger.TagType = "";
			}
			List<string> comboBoxList = ConditionHelper.GetConditionList(CurrentTrigger.TagType);
			double result = 0.0;
			if (MatrixGridDatas.Any((MatrixDataItem l) => l.Name == CurrentTrigger.TagName) || double.TryParse(CurrentTrigger.TagName, out result))
			{
				comboBoxList = ConditionHelper.GetAllConditionList();
			}
			CurrentTrigger.ComboBoxList = comboBoxList;
			if (string.IsNullOrEmpty(CurrentTrigger.ComboBoxList.FirstOrDefault((string l) => l == oldCondition)))
			{
				CurrentTrigger.ComboBoxSelectItem = CurrentTrigger.ComboBoxList.FirstOrDefault();
			}
		}
		RefreshDemo();
	}

	public void SelectTagName()
	{
		if (CurrentTrigger != null)
		{
			CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().ToList());
			if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
			{
				CurrentTrigger.TagName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			}
		}
	}

	public void SelectFillColor()
	{
		if (CurrentTrigger == null)
		{
			return;
		}
		Color color = (Color)ColorConverter.ConvertFromString("#4270E4");
		try
		{
			if (!string.IsNullOrEmpty(CurrentTrigger.FillColor))
			{
				color = (Color)ColorConverter.ConvertFromString(CurrentTrigger.FillColor);
			}
		}
		catch
		{
		}
		SYC.PopUpControls.ColorPicker.GetSolidColorBrush(new SolidColorBrush(color), (SolidColorBrush b) =>
		{
			CurrentTrigger.FillColor = b.Color.ToString();
			RefreshDemo();
		});
	}

	public void SelectFontColor()
	{
		if (CurrentTrigger == null)
		{
			return;
		}
		Color color = (Color)ColorConverter.ConvertFromString("#FFFFFF");
		try
		{
			if (!string.IsNullOrEmpty(CurrentTrigger.FontColor))
			{
				color = (Color)ColorConverter.ConvertFromString(CurrentTrigger.FontColor);
			}
		}
		catch
		{
		}
		SYC.PopUpControls.ColorPicker.GetSolidColorBrush(new SolidColorBrush(color), (SolidColorBrush b) =>
		{
			CurrentTrigger.FontColor = b.Color.ToString();
			RefreshDemo();
		});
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

	public void ClearTriggerListSelected()
	{
		if (TriggerList == null)
		{
			return;
		}
		foreach (TriggerItem trigger in TriggerList)
		{
			trigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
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
			List<string> allConditionList = ConditionHelper.GetAllConditionList();
			TriggerItem triggerItem = new TriggerItem
			{
				NO = triggerListMaxNO + 1,
				ComboBoxList = allConditionList,
				ID = Guid.NewGuid().ToString(),
				TagName = "",
				TagType = "",
				FillColor = "#4270E4",
				FontColor = "#FFFFFF"
			};
			triggerItem.ComboBoxSelectItem = allConditionList.FirstOrDefault();
			TriggerList.Add(triggerItem);
		}
	}

	public void ShowColorEffectInfo()
	{
		SYCMessageBox.Show("请激活<字体颜色按条件变色>后进行编辑！");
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

	public void Delete()
	{
		if (CurrentTrigger == null || SYCMessageBox.Show($"确定删除<{CurrentTrigger.ComboBoxSelectItem}{CurrentTrigger.TagName}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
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
		RefreshDataGrid();
		if (TriggerList.Count == 0)
		{
			AddDefaultTriggerItem();
			DataGrid.SelectedIndex = 0;
		}
	}

	public void ShowColorStyleInfo()
	{
		SYCMessageBox.Show("请激活<变量监测样式按条件变化>后进行编辑！");
	}

	public void Confirm()
	{
		DataGridCommitEdit();
		if (Row < 1 || Column < 1)
		{
			SYCMessageBox.Show("矩阵行、列数不能小于1！");
			return;
		}
		if (HasColorStyle && TriggerList.Count > 0)
		{
			foreach (TriggerItem itemx in TriggerList)
			{
				if (string.IsNullOrEmpty(itemx.ComboBoxSelectItem) && string.IsNullOrEmpty(itemx.TagName) && string.IsNullOrEmpty(itemx.FillColor) && string.IsNullOrEmpty(itemx.FontColor))
				{
					continue;
				}
				if (string.IsNullOrEmpty(itemx.ComboBoxSelectItem))
				{
					SYCMessageBox.Show("第" + itemx.NO + "行条件不能为空，请选择！");
					return;
				}
				if (string.IsNullOrEmpty(itemx.TagName))
				{
					SYCMessageBox.Show("第" + itemx.NO + "行变量值不能为空，请重新输入！");
					return;
				}
				if (string.IsNullOrEmpty(itemx.FillColor))
				{
					SYCMessageBox.Show("第" + itemx.NO + "行未选择填充颜色！");
					return;
				}
				if (string.IsNullOrEmpty(itemx.FontColor))
				{
					SYCMessageBox.Show("第" + itemx.NO + "行未选择字体颜色！");
					return;
				}
				double result = 0.0;
				if (double.TryParse(itemx.TagName, out result))
				{
					itemx.TagType = "";
					continue;
				}
				if (tags.ContainsKey(itemx.TagName))
				{
					itemx.TagType = tags[itemx.TagName];
				}
				else
				{
					itemx.TagType = "";
				}
				if (string.IsNullOrEmpty(itemx.TagType))
				{
					double result2 = 0.0;
					if (!MatrixGridDatas.Any((MatrixDataItem l) => l.Name == itemx.TagName) && !double.TryParse(itemx.TagName, out result2))
					{
						SYCMessageBox.Show("变量监测样式按条件变化第" + itemx.NO + "行数值判断<" + itemx.TagName + ">不存在（注意区分大小写），请重新关联！");
						return;
					}
				}
				else if (!ProtocolDataType.IsNmericalDataType(itemx.TagType))
				{
					SYCMessageBox.Show("变量监测样式按条件变化第" + itemx.NO + "行数值判断<" + itemx.TagName + ">类型不匹配，请重新关联数值型变量！");
					return;
				}
			}
		}
		if (MatrixGridDatas.Count > 0)
		{
			foreach (MatrixDataItem matrixGridData in MatrixGridDatas)
			{
				foreach (MatrixGridData matrixGridData2 in matrixGridData.MatrixGridDatas)
				{
					if (matrixGridData2.Row > 0 && matrixGridData2.Column > 0)
					{
						if (string.IsNullOrEmpty(matrixGridData2.TagValue))
						{
							SYCMessageBox.Show($"{matrixGridData.Name}矩阵第{matrixGridData2.Row}行第{matrixGridData2.Column}列不允许为空，请重新关联！");
							return;
						}
						string text = string.Empty;
						string tagValue = matrixGridData2.TagValue;
						if (tags.ContainsKey(tagValue))
						{
							text = tags[tagValue];
						}
						if (string.IsNullOrEmpty(text))
						{
							SYCMessageBox.Show($"{matrixGridData.Name}矩阵第{matrixGridData2.Row}行第{matrixGridData2.Column}列变量<{tagValue}>不存在（注意区分大小写），请重新关联！");
							return;
						}
						if (!ProtocolDataType.IsNmericalDataType(text))
						{
							SYCMessageBox.Show($"{matrixGridData.Name}矩阵第{matrixGridData2.Row}行第{matrixGridData2.Column}列变量<{tagValue}>类型不匹配，请重新关联数值型变量！");
							return;
						}
					}
				}
			}
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			int num = MatrixGridDatas.Count() + 1;
			MatrixGridAnimationItem matrixGridAnimationItem = currentDesignerViewModel.MatrixGridAnimationList.FirstOrDefault((MatrixGridAnimationItem l) => l.ElementName == CurrentElementName);
			if (matrixGridAnimationItem != null)
			{
				matrixGridAnimationItem.Row = Row * 2 - 1;
				matrixGridAnimationItem.Column = Column * num - 1;
				matrixGridAnimationItem.HasMatrixCellStyle = false;
				matrixGridAnimationItem.MatrixGridList.Clear();
				matrixGridAnimationItem.MatrixGridDatas.Clear();
				matrixGridAnimationItem.MatrixCellStyles.Clear();
			}
			else
			{
				matrixGridAnimationItem = new MatrixGridAnimationItem
				{
					ElementName = CurrentElementName,
					Row = Row * 2 - 1,
					Column = Column * num - 1
				};
				currentDesignerViewModel.MatrixGridAnimationList.Add(matrixGridAnimationItem);
			}
			if (MatrixGridDatas != null)
			{
				foreach (MatrixDataItem matrixGridData3 in MatrixGridDatas)
				{
					MatrixGridItem matrixGridItem = new MatrixGridItem
					{
						ID = matrixGridData3.ID,
						IsSetMatrix = matrixGridData3.IsSetMatrix,
						No = matrixGridData3.No,
						Name = matrixGridData3.Name,
						NameType = matrixGridData3.NameType,
						MatrixGridFormat = matrixGridData3.MatrixGridFormat,
						MatrixGridIndex = matrixGridData3.MatrixGridIndex
					};
					matrixGridAnimationItem.MatrixGridList.Add(matrixGridItem);
					int cellType = 0;
					if (matrixGridData3.IsSetMatrix)
					{
						cellType = 1;
					}
					foreach (MatrixGridData matrixGridData4 in matrixGridData3.MatrixGridDatas)
					{
						int num2 = matrixGridData4.Row - 1;
						int num3 = matrixGridData4.Column - 1;
						if (num2 >= 0 && num3 >= 0)
						{
							matrixGridAnimationItem.MatrixGridDatas.Add(new MatrixGridDataItem
							{
								ID = matrixGridItem.ID,
								Row = num2 * 2,
								Column = num3 * num + matrixGridData3.No,
								CellType = cellType,
								TagName = matrixGridData4.TagValue
							});
						}
					}
				}
			}
			if (HasColorStyle && TriggerList != null && TriggerList.Count > 0)
			{
				matrixGridAnimationItem.HasMatrixCellStyle = true;
				foreach (TriggerItem trigger in TriggerList)
				{
					MatrixCellStyleAnimationItem item = new MatrixCellStyleAnimationItem
					{
						ID = trigger.ID,
						NO = trigger.NO,
						Condition = trigger.ComboBoxSelectItem,
						FillColor = trigger.FillColor,
						FontColor = trigger.FontColor,
						TagName = trigger.TagName,
						TagDataType = trigger.TagType
					};
					matrixGridAnimationItem.MatrixCellStyles.Add(item);
				}
			}
		}
		RequestClose(true);
	}
}
