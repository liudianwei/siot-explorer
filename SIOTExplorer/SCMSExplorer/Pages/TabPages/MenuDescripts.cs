using System;
using System.Runtime.CompilerServices;
using System.Windows;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class MenuDescripts : PropertyChangedBase
{
	public string MainMenu
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("MainMenu");
			}
		}
	}

	public string ChildMenu
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("ChildMenu");
			}
		}
	}

	public string MainMenuName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("MainMenuName");
			}
		}
	}

	public string MainMenuCount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("MainMenuCount");
			}
		}
	}

	public string ChildMenutName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("ChildMenutName");
			}
		}
	}

	public string ChildSystemName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("ChildSystemName");
			}
		}
	}

	public Visibility MainEnableVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				NotifyOfPropertyChange("MainEnableVisibility");
			}
		}
	}
}
