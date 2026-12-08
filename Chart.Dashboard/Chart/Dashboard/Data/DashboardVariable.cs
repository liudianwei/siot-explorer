using System;
using Chart.Dashboard.Attributes;
using Chart.Model.Attributes;
using Chart.Model.Identity;

namespace Chart.Dashboard.Data;

[Serializable]
public class DashboardVariable : VariableInfoBase<Guid>
{
	[NonSerialized]
	private float? value;

	public float? Value
	{
		get
		{
			return value;
		}
		set
		{
			RaisePropertyChanged(ref this.value, value, "Value");
		}
	}

	[ThrowupInnerChanged]
	public DashboardRange Range { get; }

	[IncludeButNotDeep]
	[ThrowupInnerChanged]
	[DashboardTooltipDecorator]
	public DashboardTooltip Tooltip { get; }

	public DashboardVariable()
	{
		Id = Guid.NewGuid();
		Range = new DashboardRange
		{
			Min = 0f,
			Max = 100f,
			WarnScale = 20,
			Scale = 1,
			NormalScale = 20,
			SplitSegments = 10
		};
		Tooltip = new DashboardTooltip
		{
			AxisLabelFontSize = 18,
			SeriesDetailFontSize = 20,
			SeriesDetailShow = true,
			AxisLabelShow = true
		};
	}

	public void SetValueNotNotify(float value)
	{
		this.value = value;
	}
}
