using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class FilterControlPicker : NotifyableObject, ICountable<int>
{
	private FilterControl filterControl;

	private string descript;

	private int no;

	private ControlTypes controlType;

	private string selectType;

	private Visibility visibility;

	private FilterControlPickerTypes pickerType;

	private readonly ObservableCollection<FilterControl> canSelectFilterControls = new ObservableCollection<FilterControl>();

	public ObservableCollection<FilterControl> CanSelectFilterControls => canSelectFilterControls;

	public FilterControlPickerTypes PickerType
	{
		get
		{
			return pickerType;
		}
		set
		{
			RaisePropertyChanged(ref pickerType, value, "PickerType");
		}
	}

	public Visibility Visibility
	{
		get
		{
			return visibility;
		}
		set
		{
			RaisePropertyChanged(ref visibility, value, "Visibility");
		}
	}

	public bool IsVisibility => Visibility == Visibility.Visible;

	public ControlTypes ControlType
	{
		get
		{
			return controlType;
		}
		set
		{
			RaisePropertyChanged(ref controlType, value, "ControlType");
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

	public string SelectType
	{
		get
		{
			return selectType;
		}
		set
		{
			RaisePropertyChanged(ref selectType, value, "SelectType");
		}
	}

	public FilterControl FilterControl
	{
		get
		{
			return filterControl;
		}
		set
		{
			if (value != null && value.IsSpecial)
			{
				value.SpecialMethod?.Invoke();
			}
			else
			{
				RaisePropertyChanged(ref filterControl, value, "FilterControl");
			}
		}
	}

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

	public void UpdateCanSelectFilterControls(IEnumerable<FilterControl> controls, bool force = false)
	{
		if (force)
		{
			canSelectFilterControls.Clear();
			foreach (FilterControl item in controls)
			{
				canSelectFilterControls.Add(item);
			}
		}
		else
		{
			FilterControl[] array = canSelectFilterControls.Except(controls).ToArray();
			FilterControl[] news = controls.Except(canSelectFilterControls).ToArray();
			FilterControl[] array2 = array;
			foreach (FilterControl item2 in array2)
			{
				canSelectFilterControls.Remove(item2);
			}
			array2 = news;
			foreach (FilterControl item3 in array2)
			{
				canSelectFilterControls.Add(item3);
			}
			FilterControl[] cp = canSelectFilterControls.ToArray();
			int baseIndex = cp.Length - 1;
			for (int j = 0; j < cp.Length; j++)
			{
				if (cp[j].IsSpecial)
				{
					canSelectFilterControls.Move(j, baseIndex++);
				}
			}
		}
		Visibility = Visibility.Visible;
	}
}
