using System;
using Chart.Model.Attributes;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class ExternalFilterSetting : NotifyableObject, ICountable<int>
{
	private FilterTypes filterType;

	private string filterFieldName;

	private string descript;

	private FilterControlValue filterControlValue;

	private int no;

	private string type;

	private string controlDescript;

	private string group;

	public string Group
	{
		get
		{
			return group;
		}
		set
		{
			RaisePropertyChanged(ref group, value, "Group");
		}
	}

	public string ControlDescript
	{
		get
		{
			return controlDescript;
		}
		private set
		{
			RaisePropertyChanged(ref controlDescript, value, "ControlDescript");
		}
	}

	public string Type
	{
		get
		{
			return type;
		}
		set
		{
			RaisePropertyChanged(ref type, value, "Type");
		}
	}

	public int No
	{
		get
		{
			return no;
		}
		set
		{
			RaisePropertyChanged(ref no, value, "No");
		}
	}

	[NotMonitor]
	public FilterTypes FilterType
	{
		get
		{
			return filterType;
		}
		set
		{
			RaisePropertyChanged(ref filterType, value, "FilterType");
		}
	}

	[NotMonitor]
	public string FilterFieldName
	{
		get
		{
			return filterFieldName;
		}
		set
		{
			RaisePropertyChanged(ref filterFieldName, value, "FilterFieldName");
		}
	}

	[NotMonitor]
	public string Descript
	{
		get
		{
			return descript;
		}
		set
		{
			RaisePropertyChanged(ref descript, value, "Descript");
		}
	}

	[NotMonitor]
	public FilterControlValue FilterControlValue
	{
		get
		{
			return filterControlValue;
		}
		set
		{
			RaisePropertyChanged(ref filterControlValue, value, "FilterControlValue");
			ControlDescript = GetDescript();
		}
	}

	[NotMonitor]
	[field: NonSerialized]
	public FilterControl[] SelectableControls { get; set; }

	public ExternalFilterSetting()
	{
		FilterType = FilterTypes.Date;
		FilterFieldName = "fieldvar";
	}

	public string GetDescript()
	{
		return GetDescript(FilterType, FilterControlValue);
	}

	public static string GetDescript(FilterTypes type, FilterControlValue value)
	{
		return type switch
		{
			FilterTypes.Date => value.First + ", " + value.Second, 
			FilterTypes.Text => value.First, 
			FilterTypes.Number => "==" + value.First, 
			_ => string.Empty, 
		};
	}
}
