using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using SCMSExplorerData;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class InputDataViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	private new Window MainWindow;

	private Grid DataRangeGrid;

	private string m_maxValue;

	private string m_minValue;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark = "InputData";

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

	public string ElementName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ElementName");
			}
		}
	}

	public string TagID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagID");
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

	public string TagDataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagDataType");
			}
		}
	}

	public string MaxValue
	{
		get
		{
			return m_maxValue;
		}
		set
		{
			if (m_maxValue != value)
			{
				m_maxValue = value;
				OnPropertyChanged("MaxValue");
			}
		}
	}

	public string MinValue
	{
		get
		{
			return m_minValue;
		}
		set
		{
			if (m_minValue != value)
			{
				m_minValue = value;
				OnPropertyChanged("MinValue");
			}
		}
	}

	public InputDataViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		ElementName = argElementName;
		LoadTag();
		Mark = "InputData" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, new List<string>(), isNeedWritable: true);
	}

	~InputDataViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage != null && argMessage.Mark == Mark)
		{
			TagID = argMessage.TagID;
			TagDataType = argMessage.TagDataType;
			TagName = argMessage.TagName;
			if (!ProtocolDataType.IsNmericalDataType(TagDataType))
			{
				HideDataRangeGrid();
				MaxValue = null;
				MinValue = null;
			}
			else
			{
				ShowDataRangeGrid();
			}
		}
	}

	public void DataRangeGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataRangeGrid = sender as Grid;
		if (!ProtocolDataType.IsNmericalDataType(TagDataType))
		{
			HideDataRangeGrid();
			MaxValue = null;
			MinValue = null;
		}
	}

	public void ShowDataRangeGrid()
	{
		if (DataRangeGrid != null && DataRangeGrid.Visibility == Visibility.Collapsed)
		{
			DataRangeGrid.Visibility = Visibility.Visible;
		}
	}

	public void HideDataRangeGrid()
	{
		if (DataRangeGrid != null && DataRangeGrid.Visibility == Visibility.Visible)
		{
			DataRangeGrid.Visibility = Visibility.Collapsed;
		}
	}

	public void LoadTag()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			InputDataItem inputDataItem = currentDesignerViewModel.InputDataList.SingleOrDefault((InputDataItem l) => l.ElementName == ElementName);
			if (inputDataItem != null)
			{
				MaxValue = inputDataItem.MaxValue;
				MinValue = inputDataItem.MinValue;
				TagID = inputDataItem.TagID;
				TagDataType = inputDataItem.TagDataType;
				TagName = inputDataItem.TagName;
			}
			else
			{
				MaxValue = null;
				MinValue = null;
				TagName = "";
			}
		}
	}

	public void TagName_TextChanged()
	{
		if (!ProtocolDataType.IsNmericalDataType(TagDataType))
		{
			HideDataRangeGrid();
			MaxValue = null;
			MinValue = null;
		}
		else
		{
			ShowDataRangeGrid();
		}
	}

	public bool Judge_uint(string value)
	{
		if (uint.TryParse(value, out var _))
		{
			return true;
		}
		return false;
	}

	public void Confirm()
	{
		RequestClose(true);
	}
}
