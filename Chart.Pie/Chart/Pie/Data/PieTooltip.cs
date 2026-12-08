using System;
using Chart.Model;

namespace Chart.Pie.Data;

[Serializable]
public class PieTooltip : NotifyableObject
{
	private bool percentageShow;

	private bool dimensionShow;

	private bool valueShow;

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

	public PieTooltip()
	{
		ValueShow = (DimensionShow = true);
		PercentageShow = false;
	}
}
