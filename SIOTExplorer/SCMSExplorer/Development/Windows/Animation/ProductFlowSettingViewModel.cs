using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using Chart.Model;
using Chart.Model.Helpers;
using ProductFlow;
using ProductFlow.Settings;
using ProductFlow.Settings.Information;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SYC.PopUpControls;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class ProductFlowSettingViewModel : AutoScreen
{
	private readonly IWindowManager windowManager;

	private readonly IViewManager viewManager;

	private readonly IEventAggregator eventAggregator;

	private Thickness templateMargin;

	private ShowInfo currentShowInfo;

	private SizeInfo currentSizeInfo;

	private Thickness titleMargin;

	private int productInterval;

	private Thickness rowMargin;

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

	public double BoxWidth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("BoxWidth");
			}
		}
	}

	public double BoxHeight
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("BoxHeight");
			}
		}
	}

	public int ProductInterval
	{
		get
		{
			return productInterval;
		}
		set
		{
			if (productInterval == value)
			{
				return;
			}
			SetAndNotify(ref productInterval, value, "ProductInterval");
			if (Element is MovableProductFlowElement)
			{
				MovableProductFlowElement movableProductFlowElement = (MovableProductFlowElement)Element;
				switch (movableProductFlowElement.Direction)
				{
				case ProductFlowDirections.Left:
				case ProductFlowDirections.Right:
					movableProductFlowElement.Interval.RowInterval.Value = value;
					break;
				case ProductFlowDirections.Top:
				case ProductFlowDirections.Bottom:
					movableProductFlowElement.Interval.ColumnInterval.Value = value;
					break;
				}
			}
			OnPropertyChanged("ProductInterval");
		}
	}

	public Thickness RowMargin
	{
		get
		{
			return rowMargin;
		}
		set
		{
			if (!(rowMargin == value))
			{
				SetAndNotify(ref rowMargin, value, "RowMargin");
				OnPropertyChanged("RowMargin");
			}
		}
	}

	public Thickness TitleMargin
	{
		get
		{
			return titleMargin;
		}
		set
		{
			if (!(titleMargin == value))
			{
				SetAndNotify(ref titleMargin, value, "TitleMargin");
				OnPropertyChanged("TitleMargin");
			}
		}
	}

	public bool IsMovable { get; }

	public SizeInfo CurrentSizeInfo
	{
		get
		{
			return currentSizeInfo;
		}
		set
		{
			if (!object.Equals(currentSizeInfo, value))
			{
				SetAndNotify(ref currentSizeInfo, value, "CurrentSizeInfo");
				OnPropertyChanged("CurrentSizeInfo");
			}
		}
	}

	public ShowInfo CurrentShowInfo
	{
		get
		{
			return currentShowInfo;
		}
		set
		{
			if (!object.Equals(currentShowInfo, value))
			{
				SetAndNotify(ref currentShowInfo, value, "CurrentShowInfo");
				OnPropertyChanged("CurrentShowInfo");
			}
		}
	}

	public Thickness TemplateMargin
	{
		get
		{
			return templateMargin;
		}
		set
		{
			if (!(templateMargin == value))
			{
				SetAndNotify(ref templateMargin, value, "TemplateMargin");
				OnPropertyChanged("TemplateMargin");
			}
		}
	}

	public bool IsUseNewer { get; }

	public ProductFlowElement Element { get; }

	public IndexProductFlowViewModel ProcuctFlowViewModel { get; }

	public ProductFlowView ProcuctFlowView { get; }

	public SizeInfo[] SizeInfos { get; }

	public ProductFlowSettingViewModel(IWindowManager windowManager, IViewManager viewManager, IEventAggregator eventAggregator, ProductFlowElement element, bool isMovable)
	{
		Title = "产品流动控件";
		titleMargin = new Thickness(0.0, 31.0, 0.0, 0.0);
		IsMovable = isMovable;
		if (IsMovable)
		{
			TitleMargin = new Thickness(0.0);
			RowMargin = new Thickness(0.0, 23.0, 0.0, 0.0);
		}
		if (element == null)
		{
			IsUseNewer = true;
			element = ((!IsMovable) ? new ProductFlowElement() : new MovableProductFlowElement
			{
				ProductCount = 4,
				Direction = ProductFlowDirections.Bottom
			});
		}
		else
		{
			element = CloneHelper.CloneByBinary(element);
		}
		Element = element;
		this.windowManager = windowManager;
		this.viewManager = viewManager;
		this.eventAggregator = eventAggregator;
		if (IsUseNewer)
		{
			AddDefaultShowInfo();
			element.ShowInfos.ReCalcNo();
		}
		element.Build();
		if (IsUseNewer)
		{
			element.FlushCorrelationInfos();
		}
		SizeInfos = new SizeInfo[2]
		{
			element.SizeInfo.SimulationWidth,
			element.SizeInfo.SimulationHeight
		};
		for (int i = 0; i < SizeInfos.Length; i++)
		{
			SizeInfos[i].No = i + 1;
		}
		element.AttributeChanged += Element_AttributeChanged;
		element.StartPoint.X.ValueChanged += X_ValueChanged;
		element.StartPoint.Y.ValueChanged += X_ValueChanged;
		Closed += ProductFlowSettingViewModel_Closed;
		ProcuctFlowViewModel = new IndexProductFlowViewModel(element);
		ProcuctFlowView = new ProductFlowView
		{
			DataContext = ProcuctFlowViewModel
		};
		ProcuctFlowViewModel.FlushData();
		element.Watch();
		X_ValueChanged(null, 0, 0);
		element.ReCalcCorrelationNo();
		if (IsMovable && Element is MovableProductFlowElement)
		{
			MovableProductFlowElement movableProductFlowElement = Element as MovableProductFlowElement;
			if (movableProductFlowElement.Direction == ProductFlowDirections.Bottom || movableProductFlowElement.Direction == ProductFlowDirections.Top)
			{
				ProductInterval = movableProductFlowElement.Interval.ColumnInterval.Value;
			}
			else
			{
				ProductInterval = movableProductFlowElement.Interval.RowInterval.Value;
			}
		}
	}

	public void AddDefaultShowInfo()
	{
		Element.ShowInfos.Add(new ShowInfo
		{
			PromptText = "ID",
			Remarks = "编号"
		});
		Element.ShowInfos.Add(new ShowInfo
		{
			PromptText = "W",
			Remarks = "宽度"
		});
		Element.ShowInfos.Add(new ShowInfo
		{
			PromptText = "H",
			Remarks = "高度"
		});
	}

	public void SelectSizeRow(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			if (frameworkElement.Tag is SizeInfo)
			{
				SizeInfo sizeInfo = (SizeInfo)frameworkElement.Tag;
				CurrentSizeInfo = sizeInfo;
			}
		}
	}

	private void ProductFlowSettingViewModel_Closed(object sender, CloseEventArgs e)
	{
		Element.AttributeChanged -= Element_AttributeChanged;
		Element.StartPoint.X.ValueChanged -= X_ValueChanged;
		Element.StartPoint.Y.ValueChanged -= X_ValueChanged;
		ProcuctFlowViewModel.Dispose();
		Element.UnWatch();
	}

	private void X_ValueChanged(RangeValue<int> source, int oldValue, int newValue)
	{
		TemplateMargin = new Thickness(Element.StartPoint.X.Value, Element.StartPoint.Y.Value, 0.0, 0.0);
	}

	private async void Element_AttributeChanged(ProductFlowElementBase obj)
	{
		await ProcuctFlowViewModel.FlushDataAsync();
	}

	public void DeleteShowInfo()
	{
		if (CurrentShowInfo != null)
		{
			Element.ShowInfos.Remove(CurrentShowInfo);
		}
	}

	public void Save()
	{
		RequestClose(true);
	}

	public void SelectEntryVariable()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetBoolDataType());
		if ((windowManager.ShowDialog(commonVariableChoseViewModel) ?? true) && Element is MovableProductFlowElement)
		{
			((MovableProductFlowElement)Element).EntryVariable = commonVariableChoseViewModel.SelectedItems[0].VariableName;
		}
	}

	public void SelectSpeedVariable()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType());
		if ((windowManager.ShowDialog(commonVariableChoseViewModel) ?? true) && Element is MovableProductFlowElement)
		{
			((MovableProductFlowElement)Element).SpeedVariable = commonVariableChoseViewModel.SelectedItems[0].VariableName;
		}
	}

	public void AddShowInfo()
	{
		Element.ShowInfos.Add(new ShowInfo());
	}

	public void DataGridProductNo_Ascending()
	{
		Element.CorrelationInfos.Sort((CorrelationInfo x) => x.ProductId);
	}

	public void DataGridProductNo_Descending()
	{
		Element.CorrelationInfos.SortByDescending((CorrelationInfo x) => x.ProductId);
	}

	public void DataGridShowNo_Ascending()
	{
		Element.CorrelationInfos.Sort((CorrelationInfo x) => x.Info.No);
	}

	public void DataGridShowNo_Descending()
	{
		Element.CorrelationInfos.SortByDescending((CorrelationInfo x) => x.Info.No);
	}

	public void SelectShowFontColor()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.FontColor ?? ProductFlowElementBase.DefaultFontColor), (SolidColorBrush brush) =>
		{
			Element.FontColor = brush.Color;
		});
	}

	public void SelectProductColor()
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(Element.ProductColor ?? ProductFlowElementBase.DefaultProductColor), (SolidColorBrush brush) =>
		{
			Element.ProductColor = brush.Color;
		});
	}

	public void GoSelectVariable()
	{
		FlowBatchSelectVariablesViewModel viewModel = new FlowBatchSelectVariablesViewModel(Element.CorrelationInfos);
		windowManager.ShowDialog(viewModel);
	}
}
