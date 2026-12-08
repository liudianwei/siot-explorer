using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Helpers;
using Chart.Pie.Data;
using Newtonsoft.Json.Linq;

namespace Chart.Pie.Attriibute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class PieChartVariableDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		IChangeMonitor root = context.Token.Context.SourceMonitor.GetRoot();
		if (root == null || (!(context.Token.NewValue is IEnumerable<PieVariable>) && !(context.Token.NewValue is IEnumerable<PieVariable>) && !(context.Token.NewValue is bool)) || !(root.CurrentValue is PieChartElement))
		{
			return;
		}
		PieChartElement ele = root.CurrentValue as PieChartElement;
		if (!context.Source.ContainsKey("color"))
		{
			context.Source["color"] = new JObject();
		}
		JArray colors = new JArray();
		foreach (PieVariable item in ele.Variables)
		{
			colors.Add(ColorHelper.ColorToString(item.Color, ColorHelper.HtmlColorPatternWithoutA));
		}
		context.Source["color"] = colors;
		JObject res = MakeVars(context, ele);
		context.Source["series"] = res;
		if (!context.Source.ContainsKey("legend"))
		{
			context.Source["legend"] = new JObject();
		}
		context.Source["legend"]["data"] = JArray.FromObject(ele.Variables.Select((PieVariable v) => v.DimensionName).ToArray());
		context.Source["color"] = JArray.FromObject(ele.Variables.Select((PieVariable x) => x.Color.HtmlWithoutAColor).ToArray());
		context.DoNotWrite = true;
	}

	public static JObject MakeVars(IValueDecoratorContext context, PieChartElement ele)
	{
		PieVariable[] lines = ele.Variables.ToArray();
		JArray arr = new JArray();
		int min = Math.Min(lines.Length, context.DataView?.Count ?? lines.Length);
		for (int i = 0; i < min; i++)
		{
			PieVariable item = lines[i];
			JObject obj = MakeVarObject(ele, item);
			arr.Add(obj);
		}
		return JObject.FromObject(new
		{
			type = "pie",
			radius = new JArray
			{
				ele.PieConfiguration.InRadius,
				ele.PieConfiguration.OutRadius
			},
			center = new JArray { "50%", "50%" },
			itemStyle = JObject.FromObject(new
			{
				normal = JObject.FromObject(new
				{
					shadowBlur = 18,
					shadowColor = "rgba(127,128,128,0.2)",
					shadowOffsetX = 0,
					shadowOffsetY = 4
				})
			}),
			selectedMode = "single",
			labelLine = JObject.FromObject(new
			{
				show = ele.PieLabelLine.Show,
				length = ele.PieLabelLine.Length,
				length2 = ele.PieLabelLine.Length2
			}),
			data = arr
		});
	}

	public static JObject MakeVarObject(PieChartElement ele, PieVariable item)
	{
		string tmp = string.Empty;
		if (ele.Label.DimensionShow)
		{
			tmp += "{b}";
		}
		if (ele.Label.ValueShow)
		{
			if (!string.IsNullOrEmpty(tmp))
			{
				tmp += ":";
			}
			tmp = tmp + "{c}" + ele.PieConfiguration.Unit;
		}
		if (ele.Label.PercentageShow)
		{
			tmp = (string.IsNullOrEmpty(tmp) ? (tmp + "{d}%") : (tmp + "({d}%)"));
		}
		return JObject.FromObject(new
		{
			value = new Random().Next(20, 100),
			name = item.DimensionName,
			label = new
			{
				normal = JObject.FromObject(new
				{
					fontSize = ele.Label.FontSize,
					formatter = tmp
				})
			}
		});
	}
}
