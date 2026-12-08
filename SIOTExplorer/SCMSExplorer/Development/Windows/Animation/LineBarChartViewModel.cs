using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Chart;
using Chart.LineBar;
using Chart.LineBar.Data;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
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

public class LineBarChartViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	private readonly SafeChangedPool pool;

	private readonly Func<LineBarProcessingContext, Task> dataHandler;

	private new Window MainWindow;

	private ScrollViewer scrollViewer;

	private LineBarChartUserControl lineBarChartUserControl;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private DataSourceTypes prevDataSouceType;

	public LineBarChartElement Element { get; }

	public JsInvoker JsInvoker { get; } = new JsInvoker();

	public AuxiliaryItemViewModel<LineBarVariable, Guid> AuxiliaryItemViewModel { get; }

	public YAxisCollectionViewModel YAxisCollectionViewModel { get; }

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

	public ExternalDisplaySettingView ExternalDisplaySettingView { get; }

	public StatisticDisplaySettingView StatisticDisplaySettingView { get; }

	public RealyDisplaySettingView RealySettingView { get; }

	public HistoryDisplaySettingView HistorySettingView { get; }

	public SortableHeader NoHeader { get; }

	public SortableHeader NameHeader { get; }

	public SortableHeader VariableHeader { get; }

	public SortableHeader DigitHeader { get; }

	public SortableHeader DescribeHeader { get; }

	public SortableHeader AxisHeader { get; }

	public SortableHeader DataTypeHeader { get; }

	public SortableHeader ColorHeader { get; }

	public LineBarChartViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string ViewName, string argElementName)
	{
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
		DigitHeader = new SortableHeader
		{
			Header = "小数位数",
			Aescending = new DelegateCommand(DataGridDigit_Ascending),
			Descending = new DelegateCommand(DataGridDigit_Descending)
		};
		VariableHeader = new SortableHeader
		{
			Header = "变量选择",
			Aescending = new DelegateCommand(DataGridVariableName_Ascending),
			Descending = new DelegateCommand(DataGridVariableName_Descending)
		};
		DescribeHeader = new SortableHeader
		{
			Header = "描述",
			Aescending = new DelegateCommand(DataGridDescription_Ascending),
			Descending = new DelegateCommand(DataGridDescription_Descending)
		};
		AxisHeader = new SortableHeader
		{
			Header = "对比轴",
			Aescending = new DelegateCommand(DataGridContrastAxis_Ascending),
			Descending = new DelegateCommand(DataGridContrastAxis_Descending)
		};
		DataTypeHeader = new SortableHeader
		{
			Header = "展示格式",
			Aescending = new DelegateCommand(DataGridDataType_Ascending),
			Descending = new DelegateCommand(DataGridDataType_Descending)
		};
		ColorHeader = new SortableHeader
		{
			Header = "样式",
			Aescending = new DelegateCommand(DataGridColour_Ascending),
			Descending = new DelegateCommand(DataGridColour_Descending)
		};
		LineBarChartElement lineBarChartElement = DevelopmentViewModel.CurrentDesignerViewModel.LineBarChartItemList.FirstOrDefault((LineBarChartElement d) => d.ElementName == CurrentElementName);
		if (lineBarChartElement != null)
		{
			Element = CloneHelper.CloneByBinary(lineBarChartElement);
			Element.FlushColorSchemeNotNotify();
			Element.Subject();
		}
		else
		{
			Element = new LineBarChartElement
			{
				ElementName = CurrentElementName
			};
			Element.AddDefaulVars();
			Element.RoundSetColor(force: true);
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
		dataHandler = ChartRunner.Build(new LineBarStartup
		{
			Debug = true,
			Target = Element
		});
		RealySettingView = new RealyDisplaySettingView(Element.RealtimeData);
		HistorySettingView = new HistoryDisplaySettingView(Element.HistoryData);
		AuxiliaryItemViewModel = new AuxiliaryItemViewModel<LineBarVariable, Guid>(Element.AuxiliaryLines, Element.Variables, Element.ContrastAxises);
		AuxiliaryItemViewModel.InvokeRemoved += AuxiliaryItemViewModel_InvokeRemoved;
		YAxisCollectionViewModel = new YAxisCollectionViewModel(Element.AxisChartYAxiss);
		FilterControlSelectionView = new FilterControlSelectionView();
		FilterControlSelectionView.ViewModel.ControlAdder = new DefaultControlAdder(WindowManager, ViewManager, EventAggregator, (ControlTypes x) => DefaultControlAdder.GetCountFromCurrentDesigner(x));
		FilterControlSelectionView.ViewModel.ControlPickers = Element.ControlPickers;
		FilterControlSelectionView.ViewModel.UpdatePickerSelectableControls(force: true);
		prevDataSouceType = Element.DataSource;
		Element.DataSourceChanged += Element_DataSourceChanged;
		HistorySettingView.ViewModel.FlushVisibility();
		StatisticDisplaySettingView = new StatisticDisplaySettingView(Element.StatisticsData);
		StatisticDisplaySettingView.ViewModel.FilterControlsUpdate += ViewModel_FilterControlsUpdate;
		StatisticDisplaySettingView.ViewModel.WindowManager = argWindowManager;
		ExternalDisplaySettingView = new ExternalDisplaySettingView(WindowManager, ViewManager, EventAggregator, Element.ExternalData);
		Element.RealtimeData.PropertyChanged += RealtimeData_PropertyChanged;
		Element.HistoryData.PropertyChanged += RealtimeData_PropertyChanged;
		Element.StatisticsData.PropertyChanged += RealtimeData_PropertyChanged;
		FlushVariable();
		Closed += LineBarChartViewModel_Closed;
	}

	private void RealtimeData_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "XAxisSetting" || e.PropertyName == "ValueMethod")
		{
			AddVariableChanged();
		}
	}

	private void AddVariableChanged()
	{
		IChangedToken changedToken = pool.Monitor.BeginFind<LineBarChartElement>().Find((LineBarChartElement x) => x.Variables).Monitor?.MakeChangedToken();
		if (changedToken != null && !changedToken.IsEmpty)
		{
			pool.PutChanged(changedToken);
		}
	}

	private void ViewModel_FilterControlsUpdate(FilterControlPickerTypes obj)
	{
		FilterControlSelectionView.ViewModel.UpdatePickerVisibility(obj);
	}

	private void LineBarChartViewModel_Closed(object sender, CloseEventArgs e)
	{
		Element.Close();
		pool.ChangedAdded -= Pool_ChangedAdded;
		Element.DataSourceChanged -= Element_DataSourceChanged;
		AuxiliaryItemViewModel.InvokeRemoved -= AuxiliaryItemViewModel_InvokeRemoved;
		pool.Unsubscribe();
		FilterControlSelectionView.ViewModel.Close();
		StatisticDisplaySettingView.ViewModel.Close();
		Element.RealtimeData.PropertyChanged -= RealtimeData_PropertyChanged;
		Element.HistoryData.PropertyChanged -= RealtimeData_PropertyChanged;
		Element.StatisticsData.PropertyChanged -= RealtimeData_PropertyChanged;
	}

	private void Element_DataSourceChanged(ChartElement<LineBarVariable, Guid> arg1, DataSourceTypes arg2)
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
		AddVariableChanged();
	}

	private void AuxiliaryItemViewModel_InvokeRemoved(AuxiliaryLine obj)
	{
		Element.AuxiliaryLines.Remove(obj);
	}

	public void SelectVariableName()
	{
		if (Element.DataSource == DataSourceTypes.External)
		{
			string variableName = Element.CurrentLineBarVariable.VariableName;
			int decimalDigit = 0;
			if (ExternalDisplaySettingView.ViewModel.SelectExtenalVariable(ref variableName, out decimalDigit, FilterTypes.Number))
			{
				Element.CurrentLineBarVariable.ValueDigit = (uint)decimalDigit;
				Element.CurrentLineBarVariable.VariableName = variableName;
			}
			return;
		}
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		commonVariableChoseViewModel.ThrowData(Element.DataSource);
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			Element.CurrentLineBarVariable.VariableName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			if (commonVariableChoseViewModel.SelectedItems[0].VariableDataType.EndsWith("浮点数IEEE754"))
			{
				Element.CurrentLineBarVariable.ValueDigit = 2u;
			}
			else
			{
				Element.CurrentLineBarVariable.ValueDigit = 0u;
			}
		}
	}

	public void SetY1AdapterValueRange()
	{
		Element.AxisChartYAxiss[0].Adaptive = true;
	}

	public void SetY1CustomValueRange()
	{
		Element.AxisChartYAxiss[0].Adaptive = false;
	}

	public void SetY1AdapterSplit()
	{
		Element.AxisChartYAxiss[0].IsCustomSegmentation = true;
	}

	public void SetY1CustomSplit()
	{
		Element.AxisChartYAxiss[0].IsCustomSegmentation = false;
	}

	public void SetY2AdapterValueRange()
	{
		Element.AxisChartYAxiss[1].Adaptive = true;
	}

	public void SetY2CustomValueRange()
	{
		Element.AxisChartYAxiss[1].Adaptive = false;
	}

	public void SetY2AdapterSplit()
	{
		Element.AxisChartYAxiss[1].IsCustomSegmentation = false;
	}

	public void SetY2CustomSplit()
	{
		Element.AxisChartYAxiss[1].IsCustomSegmentation = true;
	}

	public void SelectXFieldName()
	{
		if (Element.ExternalData.CurrentExternalXAxisSetting != null)
		{
			bool ok = false;
			AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel = FieldHelper.SelectField(WindowManager, ViewManager, Element.ExternalData.DataSourceSet?.ID ?? Guid.Empty, null, Element.ExternalData.CurrentExternalXAxisSetting.Field, out ok);
			if (ok)
			{
				Element.ExternalData.CurrentExternalXAxisSetting.Field = associateComboboxSelectDataSetViewModel.CurrentTreeItem.Name;
				AddVariableChanged();
			}
		}
	}

	private async void Pool_ChangedAdded(IChangedToken obj)
	{
		LineBarProcessingContext ctx = new LineBarProcessingContext(Element);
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
		JObject jObject3 = MakeChangeHelper.MakeChanges(jObject2, ctx.DataView, Element, Element.AuxiliaryLines, Element.Variables, Element.DataSource == DataSourceTypes.External, forceUpdate: true);
		if (AnalogDataHelper.IsTime(Element))
		{
			if (Element.DataSource == DataSourceTypes.External)
			{
				jObject3["XData"] = JArray.FromObject((from x in Enumerable.Range(0, Element.Variables.Count)
					select "类型" + (x + 1)).ToArray());
			}
			else
			{
				DateTime now = DateTime.Now;
				if (ctx.DataView.Count != 0)
				{
					List<string> list = new List<string>();
					IDataRow value = ctx.DataView.GetIndex(0).Value;
					for (int num = 0; num < value.Count; num++)
					{
						list.Add(now.AddDays(num).ToString("yyyy-MM-dd"));
					}
					jObject3["XData"] = JArray.FromObject(list);
				}
				else
				{
					jObject3["XData"] = JArray.FromObject((from x in Enumerable.Range(0, Element.Variables.Count)
						select now.AddSeconds(-x) into x
						select x.ToString("yyyy-MM-dd")).ToArray());
				}
			}
		}
		else
		{
			jObject3["XData"] = JArray.FromObject(Element.Variables.Select((LineBarVariable x) => x.DimensionName).ToArray());
		}
		jObject2["IsTime"] = AnalogDataHelper.IsTime(Element);
		jObject.Add("option", jObject2);
		JsInvoker.Send(new JsInvokePackage
		{
			Method = "changeLineBarChart",
			Args = new object[1] { jObject.ToString() }
		});
	}

	~LineBarChartViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
	}

	public void SV_Loaded(object sender, EventArgs e)
	{
		ScrollViewer sv = sender as ScrollViewer;
		sv.PreviewMouseWheel += (object s, MouseWheelEventArgs e3) =>
		{
			MouseWheelEventArgs e2 = new MouseWheelEventArgs(e3.MouseDevice, e3.Timestamp, e3.Delta)
			{
				RoutedEvent = UIElement.MouseWheelEvent,
				Source = sender
			};
			sv.RaiseEvent(e2);
		};
	}

	public void SetColorTheme(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement)
		{
			int selectedColorSechemeIndex = int.Parse(((FrameworkElement)sender).Tag.ToString());
			Element.SelectedColorSechemeIndex = selectedColorSechemeIndex;
			Element.SelectedLinearSchemeIndex = -1;
		}
	}

	public void SetLinearTheme(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement)
		{
			int selectedLinearSchemeIndex = int.Parse(((FrameworkElement)sender).Tag.ToString());
			Element.SelectedLinearSchemeIndex = selectedLinearSchemeIndex;
			Element.SelectedColorSechemeIndex = -1;
		}
	}

	public void Confirm()
	{
		if (!ValidateHelper.CheckAll<LineBarChartElement, LineBarVariable, Guid>(Element) || (FilterControlSelectionView.ViewModel.VisualPickers != null && !ValidateHelper.CheckFilterControls(FilterControlSelectionView.ViewModel.VisualPickers)))
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			int num = currentDesignerViewModel.LineBarChartItemList.Select((LineBarChartElement x) => x.ElementName).ToList().IndexOf(CurrentElementName);
			if (num != -1)
			{
				currentDesignerViewModel.LineBarChartItemList.RemoveAt(num);
				currentDesignerViewModel.LineBarChartItemList.Insert(num, Element);
			}
			else
			{
				currentDesignerViewModel.LineBarChartItemList.Add(Element);
			}
			ControlHelper.EnsureFolderCreate(ControlHelper.ViewFolderPath, CurrentElementName);
			CurrentImagePath = Path.Combine(ControlHelper.ViewFolderPath, CurrentElementName, CurrentElementName + DateTime.Now.ToString("yyyyMMddHHmmss") + ".bmp");
			ControlHelper.DrawControlInFile(lineBarChartUserControl, CurrentImagePath);
			RequestClose(true);
		}
	}

	public void ScrollViewer_Loaded(object sender, RoutedEventArgs e)
	{
		scrollViewer = sender as ScrollViewer;
	}

	public void LineBarChartUserControl_Loaded(object sender, RoutedEventArgs e)
	{
		lineBarChartUserControl = sender as LineBarChartUserControl;
		lineBarChartUserControl.JsInvoker = JsInvoker;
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
		Element.Variables.Sort((LineBarVariable v) => v.No);
	}

	public void DataGridNumber_Descending()
	{
		Element.Variables.SortByDescending((LineBarVariable v) => v.No);
	}

	public void DataGridDimensionName_Ascending()
	{
		Element.Variables.Sort((LineBarVariable v) => v.DimensionName);
	}

	public void DataGridDigit_Ascending()
	{
		Element.Variables.Sort((LineBarVariable v) => v.ValueDigit);
	}

	public void DataGridDigit_Descending()
	{
		Element.Variables.SortByDescending((LineBarVariable v) => v.ValueDigit);
	}

	public void DataGridDimensionName_Descending()
	{
		Element.Variables.SortByDescending((LineBarVariable v) => v.DimensionName);
	}

	public void DataGridVariableName_Ascending()
	{
		Element.Variables.Sort((LineBarVariable v) => v.VariableName);
	}

	public void DataGridVariableName_Descending()
	{
		Element.Variables.SortByDescending((LineBarVariable v) => v.VariableName);
	}

	public void DataGridDescription_Ascending()
	{
		Element.Variables.Sort((LineBarVariable v) => v.Descript);
	}

	public void DataGridDescription_Descending()
	{
		Element.Variables.SortByDescending((LineBarVariable v) => v.Descript);
	}

	public void DataGridContrastAxis_Ascending()
	{
		Element.Variables.Sort((LineBarVariable v) => v.CurrentAxis);
	}

	public void DataGridContrastAxis_Descending()
	{
		Element.Variables.SortByDescending((LineBarVariable v) => v.CurrentAxis);
	}

	public void DataGridDataType_Ascending()
	{
		Element.Variables.Sort((LineBarVariable v) => v.DataType);
	}

	public void DataGridDataType_Descending()
	{
		Element.Variables.SortByDescending((LineBarVariable v) => v.DataType);
	}

	public void DataGridColour_Ascending()
	{
		Element.Variables.Sort((LineBarVariable v) => v.Color);
	}

	public void DataGridColour_Descending()
	{
		Element.Variables.SortByDescending((LineBarVariable v) => v.Color);
	}

	public void SelectColour()
	{
		LineBarVariable current = Element.CurrentLineBarVariable;
		if (current == null)
		{
			return;
		}
		if (current.DataType == DataTypes.Line)
		{
			ColorPicker.GetSolidColorBrush(new SolidColorBrush(current.Color), (SolidColorBrush b) =>
			{
				current.Color = b.Color;
			});
		}
		else if (current.DataType == DataTypes.Bar)
		{
			ColorPicker.GetBrush(current.CreateBrush().Brush, (Brush x) =>
			{
				current.SetFromBrush(x);
			});
		}
	}

	public void SetLegendForeground(object sender, RoutedEventArgs e)
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.Legend.Color), (SolidColorBrush b) =>
		{
			Element.Legend.Color = b.Color;
		});
	}

	public void SetBarLabelForeground(object sender, RoutedEventArgs e)
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.BarLabel.Color), (SolidColorBrush b) =>
		{
			Element.BarLabel.Color = b.Color;
		});
	}

	public void SetLineLabelForeground(object sender, RoutedEventArgs e)
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.LineLabel.Color), (SolidColorBrush b) =>
		{
			Element.LineLabel.Color = b.Color;
		});
	}

	public void DataGridAdd()
	{
		Element.Variables.Add(new LineBarVariable
		{
			VariableName = "配置变量",
			ValueDigit = 0u,
			Color = Element.RoundGetColor(Element.Variables.Count)
		});
	}

	public void SetLabelForeground(object sender, RoutedEventArgs e)
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.LineLabel.Color), (SolidColorBrush b) =>
		{
			Element.LineLabel.Color = b.Color;
		});
	}

	public void Delete()
	{
		if (Element.CurrentLineBarVariable != null && SYCMessageBox.Show($"确定删除第<{Element.CurrentLineBarVariable.No}>行变量名为<{Element.CurrentLineBarVariable.VariableName}>的变量？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.Yes)
		{
			Element.Variables.Remove(Element.CurrentLineBarVariable);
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
		foreach (LineBarVariable variable in Element.Variables)
		{
			variable.No = num;
			num++;
		}
	}

	public void AddAuxiliaryLine()
	{
		Element.AuxiliaryLines.Add(new AuxiliaryLine
		{
			Color = ((Element.ThemeType == ThemeTypes.Dark) ? Colors.White : Colors.Black),
			Axis = Element.ContrastAxises.FirstOrDefault(),
			TargetVariable = Element.Variables.FirstOrDefault(),
			Type = AuxiliaryLineTypes.Const
		});
	}

	public void SetXAxisForeground()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.XAxis.Color), (SolidColorBrush b) =>
		{
			Element.XAxis.Color = b.Color;
		});
	}

	public void SetYAxis0Foreground()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.AxisChartYAxiss[0].Color), (SolidColorBrush b) =>
		{
			Element.AxisChartYAxiss[0].Color = b.Color;
		});
	}

	public void SetYAxis1Foreground()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.AxisChartYAxiss[1].Color), (SolidColorBrush b) =>
		{
			Element.AxisChartYAxiss[1].Color = b.Color;
		});
	}

	public void SetBarYAxisForeground()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.AxisChartYAxiss[0].Color), (SolidColorBrush b) =>
		{
			Element.AxisChartYAxiss[0].Color = b.Color;
		});
	}

	public void SetLineYAxisForeground()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.AxisChartYAxiss[1].Color), (SolidColorBrush b) =>
		{
			Element.AxisChartYAxiss[1].Color = b.Color;
		});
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
}
