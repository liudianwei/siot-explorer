using System;
using Chart.Model;

namespace Chart.Pie.Data;

[Serializable]
public class PieLabel : NotifyableObject
{
	private int fontSize;

	private bool percentageShow;

	private bool dimensionShow;

	private bool valueShow;

	private bool showOutter;

	public bool ShowOutter
	{
		get
		{
			return showOutter;
		}
		set
		{
			RaisePropertyChanged(ref showOutter, value, "ShowOutter");
		}
	}

	public bool ValueShow
	{
		get
		{
			return valueShow;
		}
		set
		{
			RaisePropertyChanged(ref valueShow, value, "ValueShow");
		}
	}

	public bool DimensionShow
	{
		get
		{
			return dimensionShow;
		}
		set
		{
			RaisePropertyChanged(ref dimensionShow, value, "DimensionShow");
		}
	}

	public bool PercentageShow
	{
		get
		{
			return percentageShow;
		}
		set
		{
			RaisePropertyChanged(ref percentageShow, value, "PercentageShow");
		}
	}

	public int FontSize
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

	public PieLabel()
	{
		ValueShow = (DimensionShow = true);
		PercentageShow = false;
		FontSize = 14;
	}
}
