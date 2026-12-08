using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Chart.Model.Identity.Filter;
using SCMSExplorer.Development.Windows.Animation;
using SCMSExplorerData;
using SCMSExplorerData.ControlEntities;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class ExternalFieldChoseViewModel : AutoScreen
{
	public static readonly string ControlAdderName = "+新增控件";

	public static readonly string ControlAdderId = int.MinValue.ToString();

	private readonly IControlAdder controlAdder;

	private ControlData selectedBeginDateTime;

	private ControlData selectedEndDateTime;

	private ControlData selectedText;

	private ControlData selectedNumerical;

	public FilterTypes FieldChoseType { get; }

	public ObservableCollection<ControlData> DateTimeNames { get; }

	public ObservableCollection<ControlData> TextNames { get; }

	public ObservableCollection<ControlData> NumericalNames { get; }

	public ControlData SelectedNumerical
	{
		get
		{
			return selectedNumerical;
		}
		set
		{
			if (!object.Equals(selectedNumerical, value))
			{
				SetAndNotify(ref selectedNumerical, value, "SelectedNumerical");
				selectedNumerical = AddNewControlIfNeed(NumericalNames, ControlTypes.AssociateNumerical, value);
				OnPropertyChanged("SelectedNumerical");
			}
		}
	}

	public ControlData SelectedText
	{
		get
		{
			return selectedText;
		}
		set
		{
			if (!object.Equals(selectedText, value))
			{
				SetAndNotify(ref selectedText, value, "SelectedText");
				selectedText = AddNewControlIfNeed(TextNames, ControlTypes.TextImport, value);
				OnPropertyChanged("SelectedText");
			}
		}
	}

	public ControlData SelectedEndDateTime
	{
		get
		{
			return selectedEndDateTime;
		}
		set
		{
			if (!object.Equals(selectedEndDateTime, value))
			{
				SetAndNotify(ref selectedEndDateTime, value, "SelectedEndDateTime");
				selectedEndDateTime = AddNewControlIfNeed(DateTimeNames, ControlTypes.AssociateDateTimePicker, value, first: false);
				OnPropertyChanged("SelectedEndDateTime");
			}
		}
	}

	public ControlData SelectedBeginDateTime
	{
		get
		{
			return selectedBeginDateTime;
		}
		set
		{
			if (!object.Equals(selectedBeginDateTime, value))
			{
				SetAndNotify(ref selectedBeginDateTime, value, "SelectedBeginDateTime");
				selectedBeginDateTime = AddNewControlIfNeed(DateTimeNames, ControlTypes.AssociateDateTimePicker, value);
				OnPropertyChanged("SelectedBeginDateTime");
			}
		}
	}

	public ExternalFieldChoseViewModel(FilterTypes fieldChoseType, IControlAdder adder)
	{
		controlAdder = adder;
		FieldChoseType = fieldChoseType;
		switch (fieldChoseType)
		{
		case FilterTypes.Date:
			WindowWidth = 520.0;
			break;
		case FilterTypes.Text:
		case FilterTypes.Number:
			WindowWidth = 320.0;
			break;
		}
		DateTimeNames = new ObservableCollection<ControlData>();
		NumericalNames = new ObservableCollection<ControlData>();
		TextNames = new ObservableCollection<ControlData>();
		FlushData();
	}

	private ControlData AddNewControlIfNeed(ObservableCollection<ControlData> soureList, ControlTypes type, ControlData value, bool first = true)
	{
		if (value != null && value.IsSpecial)
		{
			string text = controlAdder?.Raise(type);
			if (!string.IsNullOrEmpty(text))
			{
				value = new ControlData(text, type);
				if (soureList.Count == 0)
				{
					soureList.Add(value);
				}
				else
				{
					soureList.Insert(soureList.Count - 1, value);
				}
				switch (type)
				{
				case ControlTypes.AssociateDateTimePicker:
					if (first)
					{
						SelectedBeginDateTime = value;
					}
					else
					{
						SelectedEndDateTime = value;
					}
					break;
				case ControlTypes.ComboBox:
				case ControlTypes.TextImport:
					SelectedText = value;
					break;
				case ControlTypes.AssociateNumerical:
					SelectedNumerical = value;
					break;
				}
				return value;
			}
			if (soureList.Count > 1)
			{
				return soureList[soureList.Count - 2];
			}
			return null;
		}
		return value;
	}

	protected override void OnViewLoaded()
	{
		if (View is Window && View is Window window)
		{
			double windowWidth = WindowWidth;
			double height = window.Height;
			double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			if (windowWidth > primaryScreenWidth)
			{
				WindowLeft = 0.0;
				WindowWidth = primaryScreenWidth;
				ContentWidth = primaryScreenWidth;
			}
			else
			{
				WindowLeft = (primaryScreenWidth - windowWidth) / 2.0;
				WindowWidth = windowWidth;
				ContentWidth = windowWidth;
			}
			if (height > primaryScreenHeight)
			{
				WindowTop = 0.0;
				WindowHeight = primaryScreenHeight;
				ContentHeight = primaryScreenHeight - TitleHeight;
			}
			else
			{
				WindowTop = (primaryScreenHeight - height) / 2.0;
				WindowHeight = height;
				ContentHeight = height - TitleHeight;
			}
			window.Width = WindowWidth;
			window.Height = WindowHeight;
			window.Top = WindowTop;
			window.Left = WindowLeft;
		}
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void Comfirm()
	{
		RequestClose(true);
	}

	public void FlushData()
	{
		DesignerViewModel vm = DevelopmentViewModel.CurrentDesignerViewModel;
		HashSet<string> existSet = new HashSet<string>(from x in vm.CurrentCanvas.Children.OfType<ContentControl>()
			select vm.GetContentControlName(x));
		DateTimeNames.Clear();
		TextNames.Clear();
		NumericalNames.Clear();
		DateTimeNames.AddRange(from d in vm.AssociateDateTimePickerList
			where existSet.Contains(d.ElementName)
			select new ControlData(d.ElementName, ControlTypes.AssociateDateTimePicker));
		TextNames.AddRange(from d in vm.TextImportList
			where existSet.Contains(d.ElementName)
			select new ControlData(d.ElementName, ControlTypes.TextImport));
		NumericalNames.AddRange(from d in vm.AssociateNumericalList
			where existSet.Contains(d.ElementName)
			select new ControlData(d.ElementName, ControlTypes.AssociateNumerical));
		TextNames.AddRange(from d in vm.ComboBoxList
			where existSet.Contains(d.ElementName)
			select new ControlData(d.ElementName, ControlTypes.ComboBox));
		DateTimeNames.Add(new ControlData(ControlAdderName, ControlTypes.UnKnow, isSpecial: true));
		TextNames.Add(new ControlData(ControlAdderName, ControlTypes.UnKnow, isSpecial: true));
		NumericalNames.Add(new ControlData(ControlAdderName, ControlTypes.UnKnow, isSpecial: true));
	}
}
