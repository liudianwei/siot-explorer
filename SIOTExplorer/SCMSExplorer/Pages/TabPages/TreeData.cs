using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class TreeData : ValidatingModelBase
{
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

	public bool IsExpanded
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsExpanded");
			}
		}
	}

	public bool IsChecked
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}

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

	public TreeData Parent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Parent");
			}
		}
	}

	public List<TreeData> Children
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

	public TreeData()
	{
		IsExpanded = true;
	}
}
