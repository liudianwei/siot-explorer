using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class VariablesFilterViewModel : AutoScreen
{
	public string Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public string Desc
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Desc");
			}
		}
	}

	public string DataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataType");
			}
		}
	}

	public string Mode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Mode");
			}
		}
	}

	public string Interval
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Interval");
			}
		}
	}

	public List<string> ListModeTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListModeTypes");
			}
		}
	}

	public ObservableCollection<string> ListDataTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListDataTypes");
			}
		}
	}

	public ObservableCollection<string> ListIntervals
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListIntervals");
			}
		}
	}

	public VariablesFilterViewModel()
	{
		ListModeTypes = new List<string> { "全部", "读写", "只读", "只写" };
		ListDataTypes = new ObservableCollection<string> { "全部" };
		ListIntervals = new ObservableCollection<string> { "全部" };
		Mode = ListModeTypes.FirstOrDefault();
		DataType = ListDataTypes.FirstOrDefault();
		Interval = ListIntervals.FirstOrDefault();
	}

	public void Init(IEnumerable<string> listDataTypes, IEnumerable<string> listIntervals)
	{
		if (!ListIntervals.SequenceEqual(listIntervals))
		{
			ListIntervals.Clear();
			ListIntervals.AddRange(listIntervals);
			Interval = ListIntervals.FirstOrDefault();
		}
		if (!ListDataTypes.SequenceEqual(listDataTypes))
		{
			ListDataTypes.Clear();
			ListDataTypes.AddRange(listDataTypes);
			DataType = ListDataTypes.FirstOrDefault();
		}
	}

	public void Reset()
	{
		Name = "";
		Desc = "";
		Mode = ListModeTypes.FirstOrDefault();
		DataType = ListDataTypes.FirstOrDefault();
		Interval = ListIntervals.FirstOrDefault();
	}

	public void Confirm()
	{
		RequestClose(true);
	}
}
