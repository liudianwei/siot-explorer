using System;
using System.Runtime.CompilerServices;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class AuxiliaryLine2 : PropertyChangedBase
{
	public string ID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("ID");
			}
		}
	}

	public int NO
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				NotifyOfPropertyChange("NO");
			}
		}
	}

	public string TagName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("TagName");
			}
		}
	}

	public string TagDataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("TagDataType");
			}
		}
	}

	public string Color
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("Color");
			}
		}
	}
}
