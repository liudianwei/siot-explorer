using System;
using Chart.Dashboard.Data;
using Chart.Model.Attributes;
using Newtonsoft.Json.Linq;

namespace Chart.Dashboard.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class DashboardTooltipDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is DashboardTooltip)
		{
			DashboardTooltip dashboardTooltip = (DashboardTooltip)context.Token.NewValue;
			string str = string.Empty;
			if (dashboardTooltip.SeriesDetailShow)
			{
				str = "{a}";
			}
			if (dashboardTooltip.AxisLabelShow)
			{
				str += " <br/>{b} : {c}";
			}
			JObject obj = JObject.FromObject(new
			{
				formatter = str
			});
			context.Target[context.WriteName] = obj;
			context.DoNotWrite = true;
		}
	}
}
