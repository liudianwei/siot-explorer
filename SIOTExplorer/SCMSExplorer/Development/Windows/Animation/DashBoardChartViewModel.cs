using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Chart;
using Chart.Dashboard;
using Chart.Dashboard.Data;
using Chart.Model;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip;
using Newtonsoft.Json.Linq;
using SCMSExplorer.Development.Windows.Animation.Charts;
using SCMSExplorer.Pages;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.PopUpControls;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class DashBoardChartViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	private readonly SafeChangedPool pool;

	private readonly Func<DashboardProcessingContext, Task> dataHandler;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private DataSourceTypes prevDataSouceType;

	private DashBoardUserControl dashBoardUserControl;

	public DashboardChartElement Element { get; }

	public JsInvoker JsInvoker { get; } = new JsInvoker();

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

	public UIElement ExternalSettingView { get; }

	public ExternalDisplaySettingViewModel ExternalSettingViewModel { get; }

	public FilterControlSelectionView FilterControlSelectionView { get; }

	public DashBoardChartViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string ViewName, string argElementName)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		CurrentViewName = ViewName;
		DashboardChartElement dashboardChartElement = DevelopmentViewModel.CurrentDesignerViewModel.DashBoardChartItemList.FirstOrDefault((DashboardChartElement d) => d.ElementName == CurrentElementName);
		if (dashboardChartElement != null)
		{
			Element = CloneHelper.CloneByBinary(dashboardChartElement);
			Element.Subject();
		}
		else
		{
			Element = new DashboardChartElement
			{
				ElementName = CurrentElementName
			};
		}
		prevDataSouceType = Element.DataSource;
		Element.DataSourceChanged += Element_DataSourceChanged;
		Element_DataSourceChanged(Element, Element.DataSource);
		pool = new SafeChangedPool(Element);
		pool.Subscribe();
		JsInvoker.LoadedAction = () =>
		{
			IChangedToken[] source = pool.Monitor.MakeChangeAllTokens(ignoreThrowupInnerChangedAttribute: true);
			pool.PutChanged(source.ToArray());
			Pool_ChangedAdded(null);
			pool.ChangedAdded += Pool_ChangedAdded;
		};
		dataHandler = ChartRunner.Build(new DashboardStartup
		{
			Debug = true,
			SourceType = DataSourceTypes.Realy,
			Target = Element
		});
		ExternalSettingViewModel = ((ExternalDisplaySettingView)(ExternalSettingView = new ExternalDisplaySettingView(argWindowManager, argViewManager, argEventAggregator, Element.ExternalData))).ViewModel;
		FilterControlSelectionView = new FilterControlSelectionView();
		FilterControlSelectionView.ViewModel.ControlAdder = new DefaultControlAdder(WindowManager, ViewManager, EventAggregator, (ControlTypes x) => DefaultControlAdder.GetCountFromCurrentDesigner(x));
		FilterControlSelectionView.ViewModel.ControlPickers = Element.ControlPickers;
		FilterControlSelectionView.ViewModel.UpdatePickerVisibility(FilterControlPickerTypes.Query);
		FilterControlSelectionView.ViewModel.UpdatePickerSelectableControls(force: true);
		Element.Variables.ReCalcNo();
		Closed += DashBoardChartViewModel_Closed;
	}

	private void DashBoardChartViewModel_Closed(object sender, CloseEventArgs e)
	{
		Element.Close();
		pool.ChangedAdded -= Pool_ChangedAdded;
		Element.DataSourceChanged -= Element_DataSourceChanged;
		pool.Unsubscribe();
		FilterControlSelectionView.ViewModel.Close();
	}

	private void Element_DataSourceChanged(ChartElement<DashboardVariable, Guid> arg1, DataSourceTypes arg2)
	{
		if (prevDataSouceType != arg2)
		{
			Element.Variables.ClearVariableNames();
		}
		if (arg2 == DataSourceTypes.External)
		{
			Element.ExternalData.UpdateDataSources(ShellViewModel.ProjectPath);
		}
		prevDataSouceType = Element.DataSource;
	}

	~DashBoardChartViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
	}

	public void DashBoardUserControl_Loaded(object sender, RoutedEventArgs e)
	{
		dashBoardUserControl = sender as DashBoardUserControl;
		dashBoardUserControl.JsInvoker = JsInvoker;
	}

	public void SetTitleForeground()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.Title.Color), (SolidColorBrush b) =>
		{
			Element.Title.Color = b.Color;
		});
	}

	public void SetDetailColor()
	{
		Color color = Colors.Black;
		if (Element.DetailColor != null)
		{
			color = Element.DetailColor;
		}
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(color), (SolidColorBrush b) =>
		{
			Element.DetailColor = b.Color;
		});
	}

	public void SetBackGround()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.BackgroundColor), (SolidColorBrush b) =>
		{
			Element.BackgroundColor = b.Color;
		});
	}

	public void SetNormalLinearColor()
	{
		DashboardRange range = Element.Variable.Range;
		Brush initColor = null;
		if (range.NormalLinearColor != null)
		{
			initColor = new LinearGradientBrush
			{
				RelativeTransform = new RotateTransform(range.NormalLinearAngle),
				GradientStops = new GradientStopCollection(range.NormalLinearColor.GradientStops.Select((GradientStopEntity x) => new GradientStop(x.Color, x.Offset)))
			};
		}
		ColorPicker.GetBrush(initColor, (Brush x) =>
		{
			if (x is SolidColorBrush)
			{
				SolidColorBrush solidColorBrush = (SolidColorBrush)x;
				range.NormalLinearColor = new LinearBrushEntity
				{
					GradientStops = 
					{
						new GradientStopEntity(solidColorBrush.Color, 1.0)
					}
				};
			}
			else if (x is LinearGradientBrush)
			{
				LinearGradientBrush linearGradientBrush = (LinearGradientBrush)x;
				range.NormalLinearColor = LinearBrushEntity.CreateFromBrush((LinearGradientBrush)x);
				double angle = ((RotateTransform)linearGradientBrush.RelativeTransform).Angle;
				AnglePoints unitIntersectPoints = AngleMathHelper.GetUnitIntersectPoints(angle);
				range.NormalLinearAngle = angle;
				range.NormalLinearStartPoint = new Point(unitIntersectPoints.Start.X, unitIntersectPoints.Start.Y);
				range.NormalLinearEndPoint = new Point(unitIntersectPoints.End.X, unitIntersectPoints.End.Y);
			}
		});
	}

	public void SetNormalColor()
	{
		DashboardRange range = Element.Variable.Range;
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(range.NormalColor), (SolidColorBrush b) =>
		{
			range.NormalColor = b.Color;
		});
	}

	public void SetExcessColor()
	{
		DashboardRange range = Element.Variable.Range;
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(range.ExcessColor), (SolidColorBrush b) =>
		{
			range.ExcessColor = b.Color;
		});
	}

	public void SetWarnColor()
	{
		DashboardRange range = Element.Variable.Range;
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(range.WarnColor), (SolidColorBrush b) =>
		{
			range.WarnColor = b.Color;
		});
	}

	public void SelectColour()
	{
		if (Element.Variable != null)
		{
			ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.Variable.Color), (SolidColorBrush b) =>
			{
				Element.Variable.Color = b.Color;
			});
		}
	}

	public void SetColorTheme(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement)
		{
			int num = int.Parse(((FrameworkElement)sender).Tag.ToString());
			if (Element.SelectedColorSechemeIndex != num)
			{
				Element.SelectedColorSechemeIndex = num;
				Element.SelectedLinearSchemeIndex = -1;
				Element.ColorType = DashboardColorTypes.Multicolor;
			}
		}
	}

	public void SetLinearColorTheme(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement)
		{
			int num = int.Parse(((FrameworkElement)sender).Tag.ToString());
			if (Element.SelectedLinearSchemeIndex != num)
			{
				Element.SelectedLinearSchemeIndex = num;
				Element.SelectedColorSechemeIndex = -1;
				Element.ColorType = DashboardColorTypes.Monochrome;
			}
		}
	}

	public void SelectVariableName()
	{
		if (Element.DataSource == DataSourceTypes.External)
		{
			string variableName = Element.Variable.VariableName;
			int decimalDigit = 0;
			if (ExternalSettingViewModel.SelectExtenalVariable(ref variableName, out decimalDigit, FilterTypes.Number))
			{
				Element.Variable.ValueDigit = (uint)decimalDigit;
				Element.Variable.VariableName = variableName;
			}
			return;
		}
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType()).ToList());
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) ?? true)
		{
			Element.Variable.VariableName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			if (commonVariableChoseViewModel.SelectedItems[0].VariableDataType.EndsWith("浮点数IEEE754"))
			{
				Element.Variable.ValueDigit = 2u;
			}
			else
			{
				Element.Variable.ValueDigit = 0u;
			}
		}
	}

	private bool ValidateData()
	{
		if (Element.DataSource == DataSourceTypes.External)
		{
			if (!Element.ExternalData.CheckDataSource())
			{
				SYCMessageBox.Show("请选择数据集");
				return false;
			}
			string text = ValidateHelper.ValidateOutterVariables(Element.Variables, Element.ExternalData.DataSourceSet.ID);
			if (text != null)
			{
				SYCMessageBox.Show("变量配置<" + text + ">错误，此变量不存在数据集中");
				return false;
			}
			ExternalFilterSetting externalFilterSetting = ValidateHelper.ValidateExternalFilters(Element.ExternalData.FilterSettingItems, Element.ExternalData.DataSourceSet.ID);
			if (externalFilterSetting != null)
			{
				SYCMessageBox.Show("过滤设置<" + externalFilterSetting.FilterFieldName + ">错误或没有设置控件");
				return false;
			}
		}
		else
		{
			VariableInfoBase variableInfoBase = ValidateHelper.ValidateInnerVariables(Element.Variables);
			if (variableInfoBase != null)
			{
				SYCMessageBox.Show("变量配置<" + variableInfoBase.VariableName + ">错误");
				return false;
			}
		}
		return true;
	}

	public void Confirm()
	{
		if (!ValidateData() || (Element.DataSource == DataSourceTypes.External && FilterControlSelectionView.ViewModel.VisualPickers != null && !ValidateHelper.CheckFilterControls(FilterControlSelectionView.ViewModel.VisualPickers)))
		{
			return;
		}
		IEnumerable<string> mustInlucdeTypes = ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType());
		VariableInfoBase variableInfoBase = ValidateHelper.ValidateVariableTypes(new VariableInfoBase[1] { Element.Variable }, mustInlucdeTypes);
		if (variableInfoBase != null)
		{
			SYCMessageBox.Show(variableInfoBase.VariableName + "类型不匹配，请重新关联二进制、整数或浮点数类型的变量");
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			int num = currentDesignerViewModel.DashBoardChartItemList.Select((DashboardChartElement x) => x.ElementName).ToList().IndexOf(CurrentElementName);
			if (num != -1)
			{
				currentDesignerViewModel.DashBoardChartItemList.RemoveAt(num);
				currentDesignerViewModel.DashBoardChartItemList.Insert(num, Element);
			}
			else
			{
				currentDesignerViewModel.DashBoardChartItemList.Add(Element);
			}
			ControlHelper.EnsureFolderCreate(ControlHelper.ViewFolderPath, CurrentElementName);
			CurrentImagePath = Path.Combine(ControlHelper.ViewFolderPath, CurrentElementName, CurrentElementName + DateTime.Now.ToString("yyyyMMddHHmmss") + ".bmp");
			ControlHelper.DrawControlInFile(dashBoardUserControl, CurrentImagePath);
			RequestClose(true);
		}
	}

	private async void Pool_ChangedAdded(IChangedToken obj)
	{
		DashboardProcessingContext ctx = new DashboardProcessingContext(Element);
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
		jObject2["Datas"] = Element.Variable.Value;
		jObject2["IsTime"] = false;
		jObject.Add("option", jObject2);
		JsInvoker.Send(new JsInvokePackage
		{
			Method = "changeDashBoardChart",
			Args = new object[1] { jObject.ToString() }
		});
	}
}
