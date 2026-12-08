using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Chart;
using Chart.Model;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pie;
using Chart.Pie.Data;
using Chart.Pip;
using Newtonsoft.Json.Linq;
using Prism.Commands;
using SCMSExplorer.Development.Windows.Animation.Charts;
using SCMSExplorer.Pages;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.PopUpControls;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class PieChartViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	private readonly SafeChangedPool pool;

	private readonly Func<PieProcessingContext, Task> dataHandler;

	private new Window MainWindow;

	private ScrollViewer scrollViewer;

	private PieChartUserControl pieChartUserControl;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private DataSourceTypes prevDataSouceType;

	public PieChartElement Element { get; }

	public JsInvoker JsInvoker { get; } = new JsInvoker();

	public FilterControlSelectionView FilterControlSelectionView { get; }

	public string CurrentImagePath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentImagePath");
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

	public string CurrentViewName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentViewName");
			}
		}
	}

	public Dictionary<int, string> DataSetList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataSetList");
			}
		}
	}

	public int CurrentDataSet
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CurrentDataSet");
			}
		}
	}

	public Visibility DataGrid1Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("DataGrid1Visibility");
			}
		}
	}

	public Visibility DataGrid2Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("DataGrid2Visibility");
			}
		}
	}

	public ExternalDisplaySettingView ExternalDisplaySettingView { get; }

	public StatisticDisplaySettingView StatisticDisplaySettingView { get; }

	public RealyDisplaySettingView RealySettingView { get; }

	public HistoryDisplaySettingView HistorySettingView { get; }

	public SortableHeader NoHeader { get; }

	public SortableHeader NameHeader { get; }

	public SortableHeader VariableHeader { get; }

	public SortableHeader DigitHeader { get; }

	public SortableHeader DescribeHeader { get; }

	public SortableHeader ColorHeader { get; }

	public SortableHeader NoHeader2 { get; }

	public SortableHeader NameHeader2 { get; }

	public SortableHeader ValueHeader2 { get; }

	public SortableHeader DigitHeader2 { get; }

	public SortableHeader DescribeHeader2 { get; }

	public PieChartViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string ViewName, string argElementName)
	{
		DataSetList = new Dictionary<int, string>
		{
			{ 1, "仅设置数值字段" },
			{ 2, "设置图例、数值字段" }
		};
		CurrentDataSet = 1;
		DataGrid2Visibility = Visibility.Collapsed;
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		CurrentViewName = ViewName;
		NoHeader = new SortableHeader
		{
			Header = "序号",
			Aescending = new DelegateCommand(DataGridNumber_Ascending),
			Descending = new DelegateCommand(DataGridNumber_Descending)
		};
		NameHeader = new SortableHeader
		{
			Header = "图例名称",
			Aescending = new DelegateCommand(DataGridDimensionName_Ascending),
			Descending = new DelegateCommand(DataGridDimensionName_Descending)
		};
		VariableHeader = new SortableHeader
		{
			Header = "选择变量",
			Aescending = new DelegateCommand(DataGridVariableName_Ascending),
			Descending = new DelegateCommand(DataGridVariableName_Descending)
		};
		DigitHeader = new SortableHeader
		{
			Header = "小数位数",
			Aescending = new DelegateCommand(DataGridDigit_Ascending),
			Descending = new DelegateCommand(DataGridDigit_Descending)
		};
		ColorHeader = new SortableHeader
		{
			Header = "颜色",
			Aescending = new DelegateCommand(DataGridColor_Ascending),
			Descending = new DelegateCommand(DataGridColor_Descending)
		};
		DescribeHeader = new SortableHeader
		{
			Header = "描述",
			Aescending = new DelegateCommand(DataGridDescription_Ascending),
			Descending = new DelegateCommand(DataGridDescription_Descending)
		};
		NoHeader2 = new SortableHeader
		{
			Header = "序号",
			Aescending = new DelegateCommand(DataGridNumber2_Ascending),
			Descending = new DelegateCommand(DataGridNumber2_Descending)
		};
		NameHeader2 = new SortableHeader
		{
			Header = "图例字段",
			Aescending = new DelegateCommand(DataGridDimensionName2_Ascending),
			Descending = new DelegateCommand(DataGridDimensionName2_Descending)
		};
		ValueHeader2 = new SortableHeader
		{
			Header = "数值字段",
			Aescending = new DelegateCommand(DataGridValueName2_Ascending),
			Descending = new DelegateCommand(DataGridValueName2_Descending)
		};
		DigitHeader2 = new SortableHeader
		{
			Header = "小数位数",
			Aescending = new DelegateCommand(DataGridDigit2_Ascending),
			Descending = new DelegateCommand(DataGridDigit2_Descending)
		};
		DescribeHeader2 = new SortableHeader
		{
			Header = "描述",
			Aescending = new DelegateCommand(DataGridDescription2_Ascending),
			Descending = new DelegateCommand(DataGridDescription2_Descending)
		};
		PieChartElement pieChartElement = DevelopmentViewModel.CurrentDesignerViewModel.PieChartItemList.FirstOrDefault((PieChartElement d) => d.ElementName == CurrentElementName);
		if (pieChartElement != null)
		{
			Element = CloneHelper.CloneByBinary(pieChartElement);
			Element.Subject();
		}
		else
		{
			Element = new PieChartElement
			{
				ElementName = CurrentElementName
			};
			Element.AddDefaulVars();
			Element.AddDefaulVars2();
			Element.RoundSetColor(force: true);
		}
		if (Element.IsUseVariables2)
		{
			CurrentDataSet = 2;
			DataGrid1Visibility = Visibility.Collapsed;
			DataGrid2Visibility = Visibility.Visible;
		}
		pool = new SafeChangedPool(Element);
		pool.Subscribe();
		JsInvoker.LoadedAction = () =>
		{
			IChangedToken[] source = pool.Monitor.MakeChangeAllTokens(ignoreThrowupInnerChangedAttribute: true);
			pool.PutChanged(source.ToArray());
			Pool_ChangedAdded(null);
			pool.ChangedAdded += Pool_ChangedAdded;
		};
		dataHandler = ChartRunner.Build(new PieStartup
		{
			Debug = true,
			Target = Element
		});
		RealySettingView = new RealyDisplaySettingView(Element.RealtimeData);
		HistorySettingView = new HistoryDisplaySettingView(Element.HistoryData);
		HistorySettingView.ViewModel.IgnoreVisibility = true;
		HistorySettingView.ViewModel.ValueMethodVisibility = Visibility.Visible;
		HistorySettingView.ViewModel.XAxisVisibility = Visibility.Collapsed;
		FilterControlSelectionView = new FilterControlSelectionView();
		FilterControlSelectionView.ViewModel.ControlAdder = new DefaultControlAdder(WindowManager, ViewManager, EventAggregator, (ControlTypes x) => DefaultControlAdder.GetCountFromCurrentDesigner(x));
		FilterControlSelectionView.ViewModel.ControlPickers = Element.ControlPickers;
		FilterControlSelectionView.ViewModel.UpdatePickerSelectableControls(force: true);
		prevDataSouceType = Element.DataSource;
		Element.DataSourceChanged += Element_DataSourceChanged;
		HistorySettingView.ViewModel.FlushVisibility();
		StatisticDisplaySettingView = new StatisticDisplaySettingView(Element.StatisticsData, KnowFilterSettings.TruckShiftsTypes, KnowFilterSettings.KnowValueMethods);
		StatisticDisplaySettingView.ViewModel.XAxisVisibility = Visibility.Collapsed;
		StatisticDisplaySettingView.ViewModel.IgnoreValueMethodVisibility = true;
		StatisticDisplaySettingView.ViewModel.ValueMethodVisisbility = Visibility.Visible;
		StatisticDisplaySettingView.ViewModel.FilterControlsUpdate += ViewModel_FilterControlsUpdate;
		StatisticDisplaySettingView.ViewModel.WindowManager = argWindowManager;
		ExternalDisplaySettingView = new ExternalDisplaySettingView(WindowManager, ViewManager, EventAggregator, Element.ExternalData);
		FlushVariable();
		Closed += PieChartViewModel_Closed;
	}

	private void ViewModel_FilterControlsUpdate(FilterControlPickerTypes obj)
	{
		FilterControlSelectionView.ViewModel.UpdatePickerVisibility(obj);
	}

	private void PieChartViewModel_Closed(object sender, CloseEventArgs e)
	{
		Element.Close();
		pool.ChangedAdded -= Pool_ChangedAdded;
		Element.DataSourceChanged -= Element_DataSourceChanged;
		pool.Unsubscribe();
		FilterControlSelectionView.ViewModel.Close();
		StatisticDisplaySettingView.ViewModel.Close();
	}

	public void SetColorTheme(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement)
		{
			int selectedColorSechemeIndex = int.Parse(((FrameworkElement)sender).Tag.ToString());
			Element.SelectedLinearSchemeIndex = -1;
			Element.SelectedColorSechemeIndex = selectedColorSechemeIndex;
		}
	}

	public void SetLinearTheme(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement)
		{
			int selectedLinearSchemeIndex = int.Parse(((FrameworkElement)sender).Tag.ToString());
			Element.SelectedColorSechemeIndex = -1;
			Element.SelectedLinearSchemeIndex = selectedLinearSchemeIndex;
		}
	}

	private void Element_DataSourceChanged(ChartElement<PieVariable, Guid> arg1, DataSourceTypes arg2)
	{
		if ((arg2 == DataSourceTypes.External && prevDataSouceType != DataSourceTypes.External) || prevDataSouceType == DataSourceTypes.External)
		{
			Element.Variables.ClearVariableNames();
		}
		FlushVariable();
		prevDataSouceType = Element.DataSource;
	}

	private void FlushVariable()
	{
		if (Element.DataSource == DataSourceTypes.Statistic)
		{
			StatisticDisplaySettingView?.ViewModel.FlushVisibility();
		}
		else
		{
			FilterControlSelectionView.ViewModel.UpdatePickerVisibility(KnowFilterSettings.GetFromDataSource(Element.DataSource));
		}
		if (Element.DataSource == DataSourceTypes.External)
		{
			Element.ExternalData.UpdateDataSources(ShellViewModel.ProjectPath);
		}
		FilterControlSelectionView.ViewModel.NoVisibility = ((Element.DataSource == DataSourceTypes.External) ? Visibility.Collapsed : Visibility.Visible);
	}

	public void SelectVariableName()
	{
		if (Element.DataSource == DataSourceTypes.External)
		{
			PieVariable pieVariable = Element.CurrentPieVariable;
			if (pieVariable == null)
			{
				pieVariable = Element.CurrentPieVariable2;
			}
			string variableName = pieVariable.VariableName;
			int decimalDigit = 0;
			if (ExternalDisplaySettingView.ViewModel.SelectExtenalVariable(ref variableName, out decimalDigit, FilterTypes.Number))
			{
				pieVariable.ValueDigit = (uint)decimalDigit;
				pieVariable.VariableName = variableName;
			}
			return;
		}
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		commonVariableChoseViewModel.ThrowData(Element.DataSource);
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			Element.CurrentPieVariable.VariableName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			if (commonVariableChoseViewModel.SelectedItems[0].VariableDataType.EndsWith("浮点数IEEE754"))
			{
				Element.CurrentPieVariable.ValueDigit = 2u;
			}
			else
			{
				Element.CurrentPieVariable.ValueDigit = 0u;
			}
		}
	}

	public void SelectDataSetDimensionField()
	{
		string variableName = Element.Variables2[0].DimensionName;
		int decimalDigit = 0;
		if (ExternalDisplaySettingView.ViewModel.SelectExtenalVariable(ref variableName, out decimalDigit, FilterTypes.TextAndNumber))
		{
			Element.CurrentPieVariable2.DimensionName = variableName;
		}
	}

	public void SelectDataSetValueField()
	{
		string variableName = Element.Variables2[0].VariableName;
		int decimalDigit = 0;
		if (ExternalDisplaySettingView.ViewModel.SelectExtenalVariable(ref variableName, out decimalDigit, FilterTypes.Number))
		{
			Element.CurrentPieVariable2.ValueDigit = (uint)decimalDigit;
			Element.CurrentPieVariable2.VariableName = variableName;
		}
	}

	private async void Pool_ChangedAdded(IChangedToken obj)
	{
		PieProcessingContext ctx = new PieProcessingContext(Element);
		await dataHandler(ctx);
		pool.MergeChanged();
		JObject jObject = new JObject();
		jObject.Add("name", Element.ElementName);
		JObject jObject2 = pool.ChangesAsJObject(ctx.DataView, new AsObjectSetting
		{
			EnumToString = true,
			IgnoreDecorator = true,
			IgnoreRedirect = true
		});
		IEnumerable<VariableInfoBase> enumerable;
		if (!Element.IsUseVariables2)
		{
			IEnumerable<VariableInfoBase> variables = Element.Variables;
			enumerable = variables;
		}
		else
		{
			IEnumerable<VariableInfoBase> variables = Element.Variables2;
			enumerable = variables;
		}
		IEnumerable<VariableInfoBase> variables2 = enumerable;
		JObject jObject3 = MakeChangeHelper.MakeChanges(jObject2, ctx.DataView, Element, null, variables2, Element.DataSource == DataSourceTypes.External);
		if (AnalogDataHelper.IsTime(Element))
		{
			DateTime now = DateTime.Now;
			jObject3["XData"] = JArray.FromObject((from x in Enumerable.Range(0, Element.Variables.Count)
				select now.AddSeconds(-x) into x
				select x.ToString("yyyy-MM-dd")).ToArray());
		}
		else
		{
			jObject3["XData"] = JArray.FromObject(Element.Variables.Select((PieVariable x) => x.DimensionName).ToArray());
		}
		jObject2["Datas"] = jObject3;
		jObject2["IsTime"] = AnalogDataHelper.IsTime(Element);
		jObject.Add("option", jObject2);
		JsInvoker.Send(new JsInvokePackage
		{
			Method = "changePieChart",
			Args = new object[1] { jObject.ToString() }
		});
	}

	~PieChartViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
	}

	public void Confirm()
	{
		if (!ValidateHelper.CheckAll<PieChartElement, PieVariable, Guid>(Element, Element.IsUseVariables2 ? Element.Variables2 : Element.Variables) || (FilterControlSelectionView.ViewModel.VisualPickers != null && !ValidateHelper.CheckFilterControls(FilterControlSelectionView.ViewModel.VisualPickers)))
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			int num = currentDesignerViewModel.PieChartItemList.Select((PieChartElement x) => x.ElementName).ToList().IndexOf(CurrentElementName);
			if (num != -1)
			{
				currentDesignerViewModel.PieChartItemList.RemoveAt(num);
				currentDesignerViewModel.PieChartItemList.Insert(num, Element);
			}
			else
			{
				currentDesignerViewModel.PieChartItemList.Add(Element);
			}
			ControlHelper.EnsureFolderCreate(ControlHelper.ViewFolderPath, CurrentElementName);
			CurrentImagePath = Path.Combine(ControlHelper.ViewFolderPath, CurrentElementName, CurrentElementName + DateTime.Now.ToString("yyyyMMddHHmmss") + ".bmp");
			ControlHelper.DrawControlInFile(pieChartUserControl, CurrentImagePath);
			RequestClose(true);
		}
	}

	public void ScrollViewer_Loaded(object sender, RoutedEventArgs e)
	{
		scrollViewer = sender as ScrollViewer;
	}

	public void PieChartUserControl_Loaded(object sender, RoutedEventArgs e)
	{
		pieChartUserControl = sender as PieChartUserControl;
		pieChartUserControl.JsInvoker = JsInvoker;
	}

	public void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
		e2.RoutedEvent = UIElement.MouseWheelEvent;
		e2.Source = sender;
		scrollViewer.RaiseEvent(e2);
	}

	public void DataGridNumber_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.No);
	}

	public void DataGridNumber_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.No);
	}

	public void DataGridDimensionName_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.DimensionName);
	}

	public void DataGridDimensionName_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.DimensionName);
	}

	public void DataGridVariableName_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.VariableName);
	}

	public void DataGridVariableName_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.VariableName);
	}

	public void DataGridDigit_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.ValueDigit);
	}

	public void DataGridDigit_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.ValueDigit);
	}

	public void DataGridDescription_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.Descript);
	}

	public void DataGridDescription_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.Descript);
	}

	public void DataGridColor_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.Color);
	}

	public void DataGridColor_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.Color);
	}

	public void DataGridNumber2_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.No);
	}

	public void DataGridNumber2_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.No);
	}

	public void DataGridDimensionName2_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.DimensionName);
	}

	public void DataGridDimensionName2_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.DimensionName);
	}

	public void DataGridValueName2_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.VariableName);
	}

	public void DataGridValueName2_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.VariableName);
	}

	public void DataGridDigit2_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.ValueDigit);
	}

	public void DataGridDigit2_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.ValueDigit);
	}

	public void DataGridDescription2_Ascending()
	{
		Element.Variables.Sort((PieVariable v) => v.Descript);
	}

	public void DataGridDescription2_Descending()
	{
		Element.Variables.SortByDescending((PieVariable v) => v.Descript);
	}

	public void SelectColour(object sender, RoutedEventArgs e)
	{
		PieVariable variable = Element.CurrentPieVariable;
		if (variable != null)
		{
			_ = (Button)sender;
			ColorPicker.GetBrush(variable.CreateBrush().Brush, (Brush x) =>
			{
				variable.SetFromBrush(x);
			});
		}
	}

	public void SelectColour2(object sender, RoutedEventArgs e)
	{
		PieVariable variable = Element.CurrentPieVariable2;
		if (variable != null)
		{
			Button fe = (Button)sender;
			ColorPicker.GetBrush(variable.CreateBrush().Brush, (Brush x) =>
			{
				fe.Background = x;
				variable.SetFromBrush(x);
			});
		}
	}

	public void SetCircularBackgroundColor()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.CircularBackgroundColor), (SolidColorBrush b) =>
		{
			Element.CircularBackgroundColor = b.Color;
		});
	}

	public void SetLegendForeground(object sender, RoutedEventArgs e)
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.Legend.Color), (SolidColorBrush b) =>
		{
			Element.Legend.Color = b.Color;
		});
	}

	public void SetLabelForeground(object sender, RoutedEventArgs e)
	{
	}

	public void DataGridAdd()
	{
		PieVariable pieVariable = new PieVariable
		{
			VariableName = "配置变量",
			DimensionName = "图例" + (Element.Variables.Count + 1),
			ValueDigit = 0u,
			Color = Element.RoundGetColor(Element.Variables.Count)
		};
		if (Element.SelectedColorSechemeIndex == -1)
		{
			pieVariable.BrushTypes = BrushTypes.Liner;
			pieVariable.LinearBrush.GradientStops.Clear();
			foreach (GradientStopEntity gradientStop in Element.RoundGetLinear(Element.Variables.Count).GradientStops)
			{
				pieVariable.LinearBrush.GradientStops.Add(gradientStop);
			}
		}
		else
		{
			pieVariable.BrushTypes = BrushTypes.Solid;
		}
		Element.Variables.Add(pieVariable);
	}

	public void Delete()
	{
		if (Element.CurrentPieVariable != null && SYCMessageBox.Show($"确定删除第<{Element.CurrentPieVariable.No}>行变量名为<{Element.CurrentPieVariable.VariableName}>的变量？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.Yes)
		{
			Element.Variables.Remove(Element.CurrentPieVariable);
			if (Element.Variables.Count == 0)
			{
				Element.AddDefaulVars();
				Element.RoundSetColor(force: true);
			}
			RefreshVariablesNO();
		}
	}

	public void RefreshVariablesNO()
	{
		int num = 1;
		foreach (PieVariable variable in Element.Variables)
		{
			variable.No = num;
			num++;
		}
	}

	public void SetTitleForeground()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.Title.Color), (SolidColorBrush b) =>
		{
			Element.Title.Color = b.Color;
		});
	}

	public void SetBackGround()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.BackgroundColor), (SolidColorBrush b) =>
		{
			Element.BackgroundColor = b.Color;
		});
	}

	private void CheckDataGridVisible()
	{
		if (Element.DataSource == DataSourceTypes.External)
		{
			if (CurrentDataSet == 2)
			{
				Element.IsUseVariables2 = true;
				DataGrid1Visibility = Visibility.Collapsed;
				DataGrid2Visibility = Visibility.Visible;
			}
			else
			{
				Element.IsUseVariables2 = false;
				DataGrid1Visibility = Visibility.Visible;
				DataGrid2Visibility = Visibility.Collapsed;
			}
		}
		else
		{
			Element.IsUseVariables2 = false;
			DataGrid1Visibility = Visibility.Visible;
			DataGrid2Visibility = Visibility.Collapsed;
		}
	}

	public void DataSetList_SelectionChanged()
	{
		CheckDataGridVisible();
	}

	public void DataSourceList_SelectionChanged()
	{
		CheckDataGridVisible();
	}
}
