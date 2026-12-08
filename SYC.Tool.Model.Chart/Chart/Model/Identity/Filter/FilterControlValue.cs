using System;
using System.Collections.Generic;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class FilterControlValue : NotifyableObject
{
	private string first;

	private string second;

	private IList<string> selectableControlNames;

	public string Second
	{
		get
		{
			return second;
		}
		set
		{
			RaisePropertyChanged(ref second, value, "Second");
		}
	}

	public string First
	{
		get
		{
			return first;
		}
		set
		{
			RaisePropertyChanged(ref first, value, "First");
		}
	}

	public ControlTypes ControlType { get; }

	public IList<string> SelectableControlNames
	{
		get
		{
			return selectableControlNames;
		}
		set
		{
			RaisePropertyChanged(ref selectableControlNames, value, "SelectableControlNames");
			SelectableControlChanged?.Invoke(this);
		}
	}

	public event Action<FilterControlValue> SelectableControlChanged;

	public FilterControlValue(ControlTypes controlType)
	{
		ControlType = controlType;
	}
}
