using System;
using Chart.Model.Attributes;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class FilterControl : NotifyableObject, ICountable<int>
{
	private bool isSpecial;

	private ControlTypes selectableControlType;

	private int no;

	private string elementName;

	[NonSerialized]
	private Action specialMethod;

	public Action SpecialMethod
	{
		get
		{
			return specialMethod;
		}
		set
		{
			RaisePropertyChanged(ref specialMethod, value, "SpecialMethod");
		}
	}

	[NotMonitor]
	public string ElementName
	{
		get
		{
			return elementName;
		}
		set
		{
			RaisePropertyChanged(ref elementName, value, "ElementName");
		}
	}

	[NotMonitor]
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
	public ControlTypes SelectableControlType
	{
		get
		{
			return selectableControlType;
		}
		set
		{
			RaisePropertyChanged(ref selectableControlType, value, "SelectableControlType");
		}
	}

	[NotMonitor]
	public bool IsSpecial
	{
		get
		{
			return isSpecial;
		}
		set
		{
			RaisePropertyChanged(ref isSpecial, value, "IsSpecial");
		}
	}

	public override int GetHashCode()
	{
		string text = ElementName;
		if (text == null)
		{
			_ = IsSpecial;
			return 0;
		}
		return text.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as FilterControl);
	}

	public bool Equals(FilterControl other)
	{
		if (other == null)
		{
			return false;
		}
		if (other.ElementName == ElementName)
		{
			return other.IsSpecial == IsSpecial;
		}
		return false;
	}
}
