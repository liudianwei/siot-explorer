using System;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Pie.Data;
using Newtonsoft.Json.Linq;

namespace Chart.Pie.Attriibute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class PieTooltipDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		IChangeMonitor root = context.Token.Context.SourceMonitor.GetRoot();
		if (root == null)
		{
			return;
		}
		if (root.CurrentValue is PieChartElement)
		{
			PieChartElement obj = root.CurrentValue as PieChartElement;
			string tmp = string.Empty;
			if (obj.PieTooltip.DimensionShow)
			{
				tmp += "{b}";
			}
			if (obj.PieTooltip.ValueShow)
			{
				if (!string.IsNullOrEmpty(tmp))
				{
					tmp += ":";
				}
				tmp += "{c}";
			}
			if (obj.PieTooltip.PercentageShow)
			{
				tmp = (string.IsNullOrEmpty(tmp) ? (tmp + "{d}%") : (tmp + "({d}%)"));
			}
			JObject res = JObject.FromObject(new
			{
				formatter = tmp
			});
			context.Source["tooltip"] = res;
			context.DoNotWrite = true;
		}
		context.DoNotWrite = true;
	}
}
