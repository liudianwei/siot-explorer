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
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class MatrixGridSetViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class SetType : ValidatingModelBase
	{
		public int MatrixGridType
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("MatrixGridType");
				}
			}
		}

		public bool IsSelected
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("IsSelected");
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
	}

	private new Window MainWindow;

	private ScrollViewer scrollViewer;

	private Dictionary<string, string> tags = new Dictionary<string, string>();

	private string m_currentMatrixGrid;

	private string NameType;

	private int currentSelectRow;

	private int currentSelectColumn;

	private string errorFillColor;

	private string selectFillColor;

	private string defaultFillColor;

	private double defaultWidth;

	private double defaultHeight;

	private double noWidth;

	private double titleHeight;

	private int m_row;

	private int m_column;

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

	public string CurrentMatrixGrid
	{
		get
		{
			return m_currentMatrixGrid;
		}
		set
		{
			if (m_currentMatrixGrid != value)
			{
				m_currentMatrixGrid = value;
				OnPropertyChanged("CurrentMatrixGrid");
				RefreshMatrixGridAll();
			}
		}
	}

	public List<string> MatrixGridList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("MatrixGridList");
			}
		}
	}

	public int MatrixGridType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("MatrixGridType");
			}
		}
	}

	public SetType CurrentSetType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentSetType");
			}
		}
	}

	public ObservableCollection<SetType> SetTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SetTypeList");
			}
		}
	}

	public int MatrixGridSetAmount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("MatrixGridSetAmount");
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

	public MatrixGridSetViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		MatrixGridList = new List<string>();
		SetTypeList = new ObservableCollection<SetType>();
		NameType = "设定";
		errorFillColor = "#8F2626";
		selectFillColor = "#153C43";
		defaultFillColor = "#222222";
		defaultWidth = 170.0;
		defaultHeight = 32.0;
		noWidth = 34.0;
		titleHeight = 38.0;
		MatrixGridSetAmount = 1;
		m_row = 1;
		m_column = 4;
		CanRefreshMatrixGrid = true;
		MatrixGridIndex = 1;
		MatrixGridRowDatas = new MatrixGridRowDataCollection();
		MatrixGridColumnDatas = new MatrixGridColumnDataCollection();
		MatrixGridDatas = new MatrixGridDataCollection();
		SYCLog.Info($"【{argElementName}】设定矩阵控件进行动画配置");
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		RefreshTags();
		RefreshSetTypeList();
		Load();
	}

	~MatrixGridSetViewModel()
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

	private void RefreshTags()
	{
	}

	private void Load()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		MatrixGridList = (from l in currentDesignerViewModel.MatrixGridAnimationList
			where l.MatrixGridList.Count > 1
			select l.ElementName into l
			orderby l
			select l).ToList();
		MatrixGridSetAnimationItem set = currentDesignerViewModel.MatrixGridSetAnimationList.FirstOrDefault((MatrixGridSetAnimationItem l) => l.ElementName == CurrentElementName);
		if (set != null)
		{
			CurrentMatrixGrid = MatrixGridList.FirstOrDefault((string l) => l == set.MatrixGridElementName);
			MatrixGridAnimationItem matrixGridAnimationItem = currentDesignerViewModel.MatrixGridAnimationList.FirstOrDefault((MatrixGridAnimationItem l) => l.ElementName == CurrentMatrixGrid);
			if (matrixGridAnimationItem != null)
			{
				MatrixGridSetAmount = matrixGridAnimationItem.MatrixGridList.Count((MatrixGridItem l) => l.IsSetMatrix);
			}
			SetType setType = SetTypeList.FirstOrDefault((SetType l) => l.MatrixGridType == set.MatrixGridType);
			if (setType != null)
			{
				MatrixGridType = setType.MatrixGridType;
				setType.IsSelected = true;
			}
			RefreshMatrixGridRowColumn();
			MatrixGridFormat = set.MatrixGrid.MatrixGridFormat;
			MatrixGridIndex = set.MatrixGrid.MatrixGridIndex;
			MatrixGridRowDatas = GetMatrixGridRowDataCollection();
			MatrixGridColumnDatas = GetMatrixGridColumnDataCollection();
			MatrixGridDatas = GetMatrixGridDataCollection(set.MatrixGridDatas);
		}
		else
		{
			CurrentMatrixGrid = MatrixGridList.FirstOrDefault();
			SetType setType2 = SetTypeList.FirstOrDefault();
			if (setType2 != null)
			{
				MatrixGridType = setType2.MatrixGridType;
				setType2.IsSelected = true;
			}
			RefreshMatrixGridRowColumn();
		}
		RefreshMatrixGridAll();
	}

	private void RefreshSetTypeList()
	{
		List<SetType> list = new List<SetType>();
		list.Add(new SetType
		{
			MatrixGridType = 0,
			Name = "行设定"
		});
		list.Add(new SetType
		{
			MatrixGridType = 1,
			Name = "列设定"
		});
		list.Add(new SetType
		{
			MatrixGridType = 2,
			Name = "整体设定"
		});
		SetTypeList = new ObservableCollection<SetType>(list);
	}

	public void SetTypeChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: SetType dataContext })
		{
			MatrixGridType = dataContext.MatrixGridType;
			RefreshMatrixGridAll();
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

	public void MatrixGridIndexValueChanged()
	{
		if (MatrixGridIndex < 0)
		{
			SYCMessageBox.Show("起始值不能小于0！");
			MatrixGridIndex = 0;
		}
	}

	public void CheckTag()
	{
		foreach (MatrixGridData matrixGridData in MatrixGridDatas)
		{
			if (matrixGridData.Row > 0 && matrixGridData.Column > 0)
			{
				if (tags.ContainsKey(matrixGridData.TagValue) && ProtocolDataType.IsNmericalDataType(tags[matrixGridData.TagValue]))
				{
					matrixGridData.FillColor = defaultFillColor;
				}
				else
				{
					matrixGridData.FillColor = errorFillColor;
				}
			}
		}
	}

	public void SelectTag()
	{
		bool flag = false;
		MatrixGridData matrixGridData = MatrixGridDatas.FirstOrDefault((MatrixGridData l) => l.IsSelected);
		if (matrixGridData != null)
		{
			flag = true;
			CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().ToList());
			if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
			{
				matrixGridData.TagValue = commonVariableChoseViewModel.SelectedItems[0].VariableName;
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
		if (MatrixGridDatas.FirstOrDefault((MatrixGridData l) => l.IsSelected) == null)
		{
			SYCMessageBox.Show("请选择快速配置起始的单元格！");
			return;
		}
		if (string.IsNullOrEmpty(MatrixGridFormat))
		{
			SYCMessageBox.Show("格式不能为空！");
			return;
		}
		if (MatrixGridIndex < 0)
		{
			SYCMessageBox.Show("起始值不允许小于0！");
			return;
		}
		int num = currentSelectRow;
		int num2 = currentSelectColumn;
		int num3 = MatrixGridIndex;
		MatrixGridDataCollection matrixGridDatas = MatrixGridDatas;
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
					matrixGridData.TagValue = $"{MatrixGridFormat}{num3}";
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
				foreach (MatrixGridData item in MatrixGridDatas.Where((MatrixGridData l) => l.IsSelected).ToList())
				{
					item.IsSelected = false;
					item.FillColor = defaultFillColor;
				}
				matrixGridReadWrite.IsSelected = true;
				matrixGridReadWrite.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(selectFillColor));
			}
		};
	}

	private void RefreshMatrixGridRowColumn()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null || string.IsNullOrEmpty(CurrentMatrixGrid))
		{
			return;
		}
		MatrixGridAnimationItem matrixGridAnimationItem = currentDesignerViewModel.MatrixGridAnimationList.FirstOrDefault((MatrixGridAnimationItem l) => l.ElementName == CurrentMatrixGrid);
		if (matrixGridAnimationItem != null)
		{
			MatrixGridSetAmount = matrixGridAnimationItem.MatrixGridList.Count((MatrixGridItem l) => l.IsSetMatrix);
			switch (MatrixGridType)
			{
			case 0:
				Row = (matrixGridAnimationItem.Row + 1) / 2;
				Column = MatrixGridSetAmount;
				break;
			case 1:
				Row = 1;
				Column = (matrixGridAnimationItem.Column + 1) / (MatrixGridSetAmount + 1 + 1) * MatrixGridSetAmount;
				break;
			case 2:
				Row = 1;
				Column = MatrixGridSetAmount;
				break;
			}
		}
	}

	private void RefreshMatrixGridSize()
	{
		RefreshMatrixGridWidth();
		RefreshMatrixGridHeight();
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

	private string GetSuffix(int argMatrixGridSetNo, int argColumn)
	{
		char c = 'A';
		c = (char)(c + argMatrixGridSetNo - 1);
		string result = string.Empty;
		switch (MatrixGridType)
		{
		case 0:
			result = $"{c}";
			break;
		case 1:
			result = $"{c}{argColumn}";
			break;
		case 2:
			result = $"{c}";
			break;
		}
		return result;
	}

	public static int GetWithSpaceRow(int argGroupPerAoumt, int argIndex)
	{
		int num = argGroupPerAoumt + 1;
		int num2 = argIndex % argGroupPerAoumt;
		return argIndex / argGroupPerAoumt * num + num2;
	}

	public static int GetWithSpaceColumn(int argGroupPerAoumt, int argIndex)
	{
		int num = argGroupPerAoumt + 1;
		int num2 = argIndex % argGroupPerAoumt;
		return argIndex / argGroupPerAoumt * num + num2;
	}

	private MatrixGridDataCollection GetMatrixGridDataCollection(List<MatrixGridDataItem> argMatrixGridDatas)
	{
		_ = MatrixGridSetAmount;
		MatrixGridDataCollection matrixGridDataCollection = new MatrixGridDataCollection();
		int num = 0;
		int num2 = 1;
		for (int i = 0; i <= Row; i++)
		{
			for (int j = 0; j <= Column; j++)
			{
				string tagValue = string.Empty;
				if (i > 0 && j > 0)
				{
					int row = GetWithSpaceRow(1, i - 1);
					int column = GetWithSpaceColumn(MatrixGridSetAmount, j - 1);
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
					num++;
					string suffix = GetSuffix(num, num2);
					matrixGridData.TagValue = $"{NameType}{suffix}";
					matrixGridData.CellType = CellType.MatrixGridTextGrey;
					if (num >= MatrixGridSetAmount)
					{
						num = 0;
						num2++;
					}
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
		CanRefreshMatrixGrid = false;
		MatrixGridRowDatas = GetMatrixGridRowDataCollection();
		MatrixGridColumnDatas = GetMatrixGridColumnDataCollection();
		MatrixGridDataCollection matrixGridDataCollection = new MatrixGridDataCollection();
		int num = 0;
		int num2 = 1;
		for (int i = 0; i <= Row; i++)
		{
			int j;
			for (j = 0; j <= Column; j++)
			{
				MatrixGridData matrixGridData = MatrixGridDatas.FirstOrDefault((MatrixGridData l) => l.Row == i && l.Column == j);
				if (matrixGridData == null)
				{
					matrixGridData = new MatrixGridData
					{
						Row = i,
						Column = j
					};
				}
				if (i == 0 && j == 0)
				{
					matrixGridData.CellType = CellType.MatrixGridTextGrey;
				}
				else if (i == 0)
				{
					num++;
					string suffix = GetSuffix(num, num2);
					matrixGridData.TagValue = $"{NameType}{suffix}";
					matrixGridData.CellType = CellType.MatrixGridTextGrey;
					if (num >= MatrixGridSetAmount)
					{
						num = 0;
						num2++;
					}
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
		CanRefreshMatrixGrid = true;
		MatrixGridDatas = matrixGridDataCollection;
	}

	private void RefreshMatrixGridAll()
	{
		RefreshMatrixGridRowColumn();
		RefreshMatrixGridSize();
		RefreshMatrixGridDatas();
	}

	public void Confirm()
	{
		if (string.IsNullOrEmpty(CurrentMatrixGrid))
		{
			SYCMessageBox.Show("请选择单点矩阵！");
			return;
		}
		if (MatrixGridDatas.Count > 0)
		{
			foreach (MatrixGridData matrixGridData in MatrixGridDatas)
			{
				if (matrixGridData.Row > 0 && matrixGridData.Column > 0)
				{
					if (string.IsNullOrEmpty(matrixGridData.TagValue))
					{
						SYCMessageBox.Show(string.Format("第{1}行第{2}列不允许为空，请重新关联！", "", matrixGridData.Row, matrixGridData.Column));
						return;
					}
					string text = string.Empty;
					string tagValue = matrixGridData.TagValue;
					if (tags.ContainsKey(tagValue))
					{
						text = tags[tagValue];
					}
					if (string.IsNullOrEmpty(text))
					{
						SYCMessageBox.Show(string.Format("第{1}行第{2}列变量<{3}>不存在（注意区分大小写），请重新关联！", "", matrixGridData.Row, matrixGridData.Column, tagValue));
						return;
					}
					if (!ProtocolDataType.IsNmericalDataType(text))
					{
						SYCMessageBox.Show(string.Format("第{1}行第{2}列变量<{3}>类型不匹配，请重新关联数值型变量！", "", matrixGridData.Row, matrixGridData.Column, tagValue));
						return;
					}
				}
			}
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			MatrixGridDatas.Count();
			MatrixGridSetAnimationItem matrixGridSetAnimationItem = currentDesignerViewModel.MatrixGridSetAnimationList.FirstOrDefault((MatrixGridSetAnimationItem l) => l.ElementName == CurrentElementName);
			if (matrixGridSetAnimationItem != null)
			{
				matrixGridSetAnimationItem.MatrixGridSetAmount = MatrixGridSetAmount;
				matrixGridSetAnimationItem.Row = Row * 2 - 1;
				matrixGridSetAnimationItem.Column = Column / MatrixGridSetAmount * (MatrixGridSetAmount + 1) - 1;
				matrixGridSetAnimationItem.MatrixGridElementName = CurrentMatrixGrid;
				matrixGridSetAnimationItem.MatrixGridType = MatrixGridType;
				matrixGridSetAnimationItem.MatrixGridDatas.Clear();
			}
			else
			{
				matrixGridSetAnimationItem = new MatrixGridSetAnimationItem
				{
					ElementName = CurrentElementName,
					MatrixGridSetAmount = MatrixGridSetAmount,
					Row = Row * 2 - 1,
					Column = Column / MatrixGridSetAmount * (MatrixGridSetAmount + 1) - 1,
					MatrixGridElementName = CurrentMatrixGrid,
					MatrixGridType = MatrixGridType
				};
				currentDesignerViewModel.MatrixGridSetAnimationList.Add(matrixGridSetAnimationItem);
			}
			matrixGridSetAnimationItem.MatrixGrid = new MatrixGridItem
			{
				IsSetMatrix = true,
				MatrixGridFormat = MatrixGridFormat,
				MatrixGridIndex = MatrixGridIndex
			};
			if (MatrixGridDatas != null)
			{
				foreach (MatrixGridData matrixGridData2 in MatrixGridDatas)
				{
					int num = matrixGridData2.Row - 1;
					int num2 = matrixGridData2.Column - 1;
					if (num >= 0 && num2 >= 0)
					{
						int withSpaceRow = GetWithSpaceRow(1, num);
						int withSpaceColumn = GetWithSpaceColumn(MatrixGridSetAmount, num2);
						matrixGridSetAnimationItem.MatrixGridDatas.Add(new MatrixGridDataItem
						{
							Row = withSpaceRow,
							Column = withSpaceColumn,
							CellType = 1,
							TagName = matrixGridData2.TagValue
						});
					}
				}
			}
		}
		RequestClose(true);
	}
}
