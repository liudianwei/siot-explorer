using System;

namespace Chart.Model.Identity;

[Serializable]
public class ChartTag : NotifyableObject
{
	protected int fontSize;

	protected bool show;

	public virtual bool Show
	{
		get
		{
			return show;
		}
		set
		{
			RaisePropertyChanged(ref show, value, "Show");
		}
	}

	public virtual int FontSize
	{
		get
		{
			return fontSize;
		}
		set
		{
			RaisePropertyChanged(ref fontSize, value, "FontSize");
		}
	}
}
