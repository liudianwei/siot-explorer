using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using SYC.Common;

namespace SCMSExplorer.Model;

public class OpcuaServerRole : BaseNotifyPropertyChanged
{
	private string name;

	public Guid ID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("ID");
			}
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (!string.Equals(name, value, StringComparison.Ordinal))
			{
				name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public ObservableCollection<OpcuaServerRole> Children
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Children");
			}
		}
	}
}
