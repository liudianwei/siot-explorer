using System;
using System.Runtime.CompilerServices;
using SCMSExplorer.ItemUserControl;

namespace SCMSExplorer.Model;

public class ViewGatewayNodeRow : DataGridRowWrap<ViewGatewayNodeViewModel>
{
	public string Static_SN
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("Static_SN");
			}
		}
	}

	public string Foreground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("Foreground");
			}
		}
	}
}
