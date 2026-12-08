using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
using Chart.Line;
using Chart.Line.Data;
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

public class LineChartViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	private readonly SafeChangedPool pool;

	private readonly Func<LineProcessingContext, Task> dataHandler;

	private new Window MainWindow;

	private ScrollViewer scrollViewer;

	private LineChartUserControl lineChartUserControl;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private DataSourceTypes prevDataSouceType;

	private double originOpacity;

	public LineChartElement Element { get; }

	public JsInvoker JsInvoker { get; } = new JsInvoker();

	public AuxiliaryItemViewModel<LineVariable, Guid> AuxiliaryItemViewModel { get; }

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

	public SortableHeader ColorHeader { get; }

	public LineChartViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string ViewName, string argElementName)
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
		ColorHeader = new SortableHeader
		{
			Header = "样式",
			Aescending = new DelegateCommand(DataGridColour_Ascending),
			Descending = new DelegateCommand(DataGridColour_Descending)
		};
		LineChartElement lineChartElement = DevelopmentViewModel.CurrentDesignerViewModel.LineChartItemList.FirstOrDefault((LineChartElement d) => d.ElementName == CurrentElementName);
		if (lineChartElement != null)
		{
			Element = CloneHelper.CloneByBinary(lineChartElement);
			Element.FlushColorSchemeNotNotify();
			Element.Subject();
		}
		else
		{
			Element = new LineChartElement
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
		dataHandler = ChartRunner.Build(new LineStartup
		{
			Debug = true,
			Target = Element
		});
		RealySettingView = new RealyDisplaySettingView(Element.RealtimeData);
		HistorySettingView = new HistoryDisplaySettingView(Element.HistoryData);
		AuxiliaryItemViewModel = new AuxiliaryItemViewModel<LineVariable, Guid>(Element.AuxiliaryLines, Element.Variables, Element.ContrastAxises);
		AuxiliaryItemViewModel.InvokeRemoved += AuxiliaryItemViewModel_InvokeRemoved;
		YAxisCollectionViewModel = new YAxisCollectionViewModel(Element.YAxises);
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
		Element.YAxises.CollectionChanged += YAxises_CollectionChanged;
		Element.RealtimeData.PropertyChanged += RealtimeData_PropertyChanged;
		Element.HistoryData.PropertyChanged += RealtimeData_PropertyChanged;
		Element.StatisticsData.PropertyChanged += RealtimeData_PropertyChanged;
		Element.YAxises.CollectionChanged += YAxises_CollectionChanged1;
		FlushVariable();
		Closed += LineChartViewModel_Closed;
	}

	private void YAxises_CollectionChanged1(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			Element.DrawContent.RightMargin += 50f;
		}
		else if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			Element.DrawContent.RightMargin -= 50f;
		}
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
		IChangedToken changedToken = pool.Monitor.BeginFind<LineChartElement>().Find((LineChartElement x) => x.Variables).Monitor?.MakeChangedToken();
		if (changedToken != null && !changedToken.IsEmpty)
		{
			pool.PutChanged(changedToken);
		}
	}

	public void SetColorTheme(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement)
		{
			int selectedColorSechemeIndex = int.Parse(((FrameworkElement)sender).Tag.ToString());
			Element.SelectedColorSechemeIndex = selectedColorSechemeIndex;
		}
	}

	private void YAxises_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		ContrastAxis[] array = Enumerable.Range(0, Element.YAxises.Count).Select((int y) =>
		{
			_ = Element.YAxises[y];
			return new ContrastAxis(y + 1, AxisTypes.Y);
		}).ToArray();
		Element.ContrastAxises.YIncrementalAdd(array);
		foreach (LineVariable item in Element.Variables)
		{
			if (item.CurrentAxis == null || !array.Any((ContrastAxis x) => x.Value == item.CurrentAxis.Value))
			{
				item.CurrentAxis = Element.ContrastAxises[0];
			}
		}
	}

	public void Delete()
	{
		if (Element.CurrentLineVariable != null && SYCMessageBox.Show($"确定删除第<{Element.CurrentLineVariable.No}>行变量名为<{Element.CurrentLineVariable.VariableName}>的变量？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.Yes)
		{
			Element.Variables.Remove(Element.CurrentLineVariable);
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
		foreach (LineVariable variable in Element.Variables)
		{
			variable.No = num;
			num++;
		}
	}

	private void ViewModel_FilterControlsUpdate(FilterControlPickerTypes obj)
	{
		FilterControlSelectionView.ViewModel.UpdatePickerVisibility(obj);
	}

	private void LineChartViewModel_Closed(object sender, CloseEventArgs e)
	{
		Element.Close();
		pool.ChangedAdded -= Pool_ChangedAdded;
		Element.DataSourceChanged -= Element_DataSourceChanged;
		AuxiliaryItemViewModel.InvokeRemoved -= AuxiliaryItemViewModel_InvokeRemoved;
		Element.YAxises.CollectionChanged -= YAxises_CollectionChanged;
		Element.RealtimeData.PropertyChanged -= RealtimeData_PropertyChanged;
		Element.HistoryData.PropertyChanged -= RealtimeData_PropertyChanged;
		Element.StatisticsData.PropertyChanged -= RealtimeData_PropertyChanged;
		Element.YAxises.CollectionChanged -= YAxises_CollectionChanged1;
		pool.Unsubscribe();
		FilterControlSelectionView.ViewModel.Close();
		StatisticDisplaySettingView.ViewModel.Close();
	}

	private void Element_DataSourceChanged(ChartElement<LineVariable, Guid> arg1, DataSourceTypes arg2)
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

	public void SelectVariableName()
	{
		if (Element.DataSource == DataSourceTypes.External)
		{
			string variableName = Element.CurrentLineVariable.VariableName;
			int decimalDigit = 0;
			if (ExternalDisplaySettingView.ViewModel.SelectExtenalVariable(ref variableName, out decimalDigit, FilterTypes.Number))
			{
				Element.CurrentLineVariable.ValueDigit = (uint)decimalDigit;
				Element.CurrentLineVariable.VariableName = variableName;
			}
			return;
		}
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		commonVariableChoseViewModel.ThrowData(Element.DataSource);
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			Element.CurrentLineVariable.VariableName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			if (commonVariableChoseViewModel.SelectedItems[0].VariableDataType.EndsWith("浮点数IEEE754"))
			{
				Element.CurrentLineVariable.ValueDigit = 2u;
			}
			else
			{
				Element.CurrentLineVariable.ValueDigit = 0u;
			}
		}
	}

	public void BeginRangeOpacityEdit()
	{
		originOpacity = Element.RangeOpacity;
	}

	public void RangeOpacityEmit(object sender, RoutedEventArgs e)
	{
		if (Validation.GetHasError((TextBox)sender))
		{
			Element.RangeOpacity = 0.0;
			Element.RangeOpacity = originOpacity;
		}
	}

	private async void Pool_ChangedAdded(IChangedToken obj)
	{
		LineProcessingContext ctx = new LineProcessingContext(Element);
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
			jObject3["XData"] = JArray.FromObject(Element.Variables.Select((LineVariable x) => x.DimensionName).ToArray());
		}
		jObject2["Datas"] = jObject3;
		jObject2["IsTime"] = AnalogDataHelper.IsTime(Element);
		jObject.Add("option", jObject2);
		JsInvoker.Send(new JsInvokePackage
		{
			Method = "changeLineChart",
			Args = new object[1] { jObject.ToString() }
		});
	}

	~LineChartViewModel()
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

	public void Confirm()
	{
		if (!ValidateHelper.CheckAll<LineChartElement, LineVariable, Guid>(Element) || (FilterControlSelectionView.ViewModel.VisualPickers != null && !ValidateHelper.CheckFilterControls(FilterControlSelectionView.ViewModel.VisualPickers)))
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			int num = currentDesignerViewModel.LineChartItemList.Select((LineChartElement x) => x.ElementName).ToList().IndexOf(CurrentElementName);
			if (num != -1)
			{
				currentDesignerViewModel.LineChartItemList.RemoveAt(num);
				currentDesignerViewModel.LineChartItemList.Insert(num, Element);
			}
			else
			{
				currentDesignerViewModel.LineChartItemList.Add(Element);
			}
			ControlHelper.EnsureFolderCreate(ControlHelper.ViewFolderPath, CurrentElementName);
			CurrentImagePath = Path.Combine(ControlHelper.ViewFolderPath, CurrentElementName, CurrentElementName + DateTime.Now.ToString("yyyyMMddHHmmss") + ".bmp");
			ControlHelper.DrawControlInFile(lineChartUserControl, CurrentImagePath);
			RequestClose(true);
		}
	}

	public void ScrollViewer_Loaded(object sender, RoutedEventArgs e)
	{
		scrollViewer = sender as ScrollViewer;
	}

	public void LineChartUserControl_Loaded(object sender, RoutedEventArgs e)
	{
		lineChartUserControl = sender as LineChartUserControl;
		lineChartUserControl.JsInvoker = JsInvoker;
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
		Element.Variables.Sort((LineVariable v) => v.No);
	}

	public void DataGridNumber_Descending()
	{
		Element.Variables.SortByDescending((LineVariable v) => v.No);
	}

	public void DataGridDimensionName_Ascending()
	{
		Element.Variables.Sort((LineVariable v) => v.DimensionName);
	}

	public void DataGridDigit_Ascending()
	{
		Element.Variables.Sort((LineVariable v) => v.ValueDigit);
	}

	public void DataGridDigit_Descending()
	{
		Element.Variables.SortByDescending((LineVariable v) => v.ValueDigit);
	}

	public void DataGridDimensionName_Descending()
	{
		Element.Variables.SortByDescending((LineVariable v) => v.DimensionName);
	}

	public void DataGridVariableName_Ascending()
	{
		Element.Variables.Sort((LineVariable v) => v.VariableName);
	}

	public void DataGridVariableName_Descending()
	{
		Element.Variables.SortByDescending((LineVariable v) => v.VariableName);
	}

	public void DataGridDescription_Ascending()
	{
		Element.Variables.Sort((LineVariable v) => v.Descript);
	}

	public void DataGridDescription_Descending()
	{
		Element.Variables.SortByDescending((LineVariable v) => v.Descript);
	}

	public void DataGridContrastAxis_Ascending()
	{
		Element.Variables.Sort((LineVariable v) => v.CurrentAxis);
	}

	public void DataGridContrastAxis_Descending()
	{
		Element.Variables.SortByDescending((LineVariable v) => v.CurrentAxis);
	}

	public void DataGridColour_Ascending()
	{
		Element.Variables.Sort((LineVariable v) => v.Color);
	}

	public void DataGridColour_Descending()
	{
		Element.Variables.SortByDescending((LineVariable v) => v.Color);
	}

	public void SelectColour()
	{
		if (Element.CurrentLineVariable != null)
		{
			ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.CurrentLineVariable.Color), (SolidColorBrush b) =>
			{
				Element.CurrentLineVariable.Color = b.Color;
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

	public void SetLabelForeground(object sender, RoutedEventArgs e)
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.Label.Color), (SolidColorBrush b) =>
		{
			Element.Label.Color = b.Color;
		});
	}

	public void DataGridAdd()
	{
		string text = "变量" + Element.Variables.Count;
		Element.Variables.Add(new LineVariable
		{
			DimensionName = text,
			Descript = text,
			Unit = "%",
			Color = Element.RoundGetColor(Element.Variables.Count),
			CurrentAxis = Element.ContrastAxises.FirstOrDefault()
		});
	}

	public void AddYAxis()
	{
		AxisChartYAxis axisChartYAxis = new AxisChartYAxis
		{
			Adaptive = true
		};
		if (Element.ThemeType == ThemeTypes.Dark)
		{
			ColorEntity colorEntity = (axisChartYAxis.SplitLineColor = ChartElement<LineVariable, Guid>.DarkAxisxColor);
			ColorEntity colorEntity3 = (axisChartYAxis.FontColor = colorEntity);
			ColorEntity color = (axisChartYAxis.AxisColor = colorEntity3);
			axisChartYAxis.Color = color;
		}
		else
		{
			ColorEntity colorEntity = (axisChartYAxis.SplitLineColor = ChartElement<LineVariable, Guid>.LightAxisxColor);
			ColorEntity colorEntity3 = (axisChartYAxis.FontColor = colorEntity);
			ColorEntity color = (axisChartYAxis.AxisColor = colorEntity3);
			axisChartYAxis.Color = color;
		}
		Element.YAxises.Add(axisChartYAxis);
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
