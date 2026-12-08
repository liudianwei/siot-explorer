using System;
using Chart.Model.Attributes;
using Chart.Model.Identity;

namespace Chart.Pie.Data;

[Serializable]
public class PieChartTitle : ChartTitle
{
	private TitlePosition position;

	[Redirect(new string[] { "left" })]
	[TitlePositionDecorator]
	public override TitlePosition Position
	{
		get
		{
			return position;
		}
		set
		{
			RaisePropertyChanged(ref position, value, "Position");
		}
	}
}
