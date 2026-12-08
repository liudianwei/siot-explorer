using System;
using Chart.Model;

namespace Chart.Dashboard.Data;

[Serializable]
public class DashboardLabel : NotifyableObject
{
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

	public DashboardLabel()
	{
		ValueShow = (DimensionShow = true);
	}
}
