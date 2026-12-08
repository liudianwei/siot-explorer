using System;
using Chart.Dashboard.Data;
using Chart.Model.Attributes;
using Newtonsoft.Json.Linq;

namespace Chart.Dashboard.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class DashboardVariableDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is DashboardVariable)
		{
			DashboardVariable var = context.Token.NewValue as DashboardVariable;
			JArray arr = new JArray();
			float normal = (float)var.Range.NormalScale / 100f;
			float warn = 1f - (float)var.Range.WarnScale / 100f;
			JObject obj = JObject.FromObject(new
			{
				name = var.DimensionName,
				type = "gauge",
				max = var.Range.Max,
				min = var.Range.Min,
				splitNumber = var.Range.SplitSegments,
				detail = new
				{
					formatter = "{value}" + var.Unit,
					show = var.Tooltip.SeriesDetailShow,
					fontSize = var.Tooltip.SeriesDetailFontSize
				},
				data = new[]
				{
					new
					{
						value = var.Value,
						name = var.DimensionName
					}
				},
				center = new string[2] { "50%", "55%" },
				axisLabel = new
				{
					show = var.Tooltip.AxisLabelShow,
					fontSize = var.Tooltip.AxisLabelFontSize
				},
				axisTick = new
				{
					splitNumber = var.Range.Scale
				},
				axisLine = new
				{
					lineStyle = new
					{
						color = new object[3]
						{
							new object[2] { normal, "#91c7ae" },
							new object[2] { warn, "#63869e" },
							new object[2] { 1, "#c23531" }
						}
					}
				}
			});
			arr.Add(obj);
			context.Target[context.WriteName] = arr;
			context.DoNotWrite = true;
		}
	}
}
