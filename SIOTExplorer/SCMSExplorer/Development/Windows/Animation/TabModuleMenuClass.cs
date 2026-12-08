using System;
using System.Runtime.CompilerServices;
using SYC.Common;

namespace SCMSExplorer.Development.Windows.Animation;

public class TabModuleMenuClass : BaseNotifyPropertyChanged
{
	private bool m_isChecked;

	public int No
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("No");
			}
		}
	}

	public string ModelType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ModelType");
			}
		}
	}

	public bool IsChecked
	{
		get
		{
			return m_isChecked;
		}
		set
		{
			if (m_isChecked != value)
			{
				m_isChecked = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}

	public Guid SCMSChildMenuID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("SCMSChildMenuID");
			}
		}
	}

	public Guid SCMSMainMenuID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("SCMSMainMenuID");
			}
		}
	}

	public Guid SCMSModelID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("SCMSModelID");
			}
		}
	}

	public string SCMSChildMenuKey
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SCMSChildMenuKey");
			}
		}
	}

	public string SCMSChildMenuName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SCMSChildMenuName");
			}
		}
	}

	public string SCMSMenuType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SCMSMenuType");
			}
		}
	}
}
