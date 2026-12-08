using System;
using System.Windows.Input;
using Chart.Model;

namespace SCMSExplorer.Development.Windows.Animation.Charts;

public class SortableHeader : NotifyableObject
{
	private string header;

	private ICommand aescending;

	private ICommand descending;

	public ICommand Descending
	{
		get
		{
			return descending;
		}
		set
		{
			if (!object.Equals(descending, value))
			{
				RaisePropertyChanged(ref descending, value, "Descending");
			}
		}
	}

	public ICommand Aescending
	{
		get
		{
			return aescending;
		}
		set
		{
			if (!object.Equals(aescending, value))
			{
				RaisePropertyChanged(ref aescending, value, "Aescending");
			}
		}
	}

	public string Header
	{
		get
		{
			return header;
		}
		set
		{
			if (!string.Equals(header, value, StringComparison.Ordinal))
			{
				RaisePropertyChanged(ref header, value, "Header");
			}
		}
	}
}
