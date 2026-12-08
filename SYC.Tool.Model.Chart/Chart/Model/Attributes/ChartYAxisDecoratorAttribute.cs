using System;
using System.Collections.Generic;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class ChartYAxisDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is IEnumerable<ChartYAxis>)
		{
			IEnumerable<ChartYAxis> obj = context.Token.NewValue as IEnumerable<ChartYAxis>;
			JArray arr = new JArray();
			foreach (ChartYAxis item in obj)
			{
				JObject obj2 = MakeYAxisObject(item);
				arr.Add(obj2);
			}
			context.Target[context.WriteName] = arr;
			context.DoNotWrite = true;
		}
		else if (context.Token.NewValue is ChartYAxis)
		{
			ChartYAxis axise = context.Token.NewValue as ChartYAxis;
			context.Target[context.WriteName] = MakeYAxisObject(axise);
			context.DoNotWrite = true;
		}
	}

	private JObject MakeYAxisObject(ChartYAxis axis)
	{
		string axisColor = ColorHelper.ColorToString(axis.Color, ColorHelper.HtmlColorPattern);
		JObject obj = JObject.FromObject(new
		{
			name = axis.Name,
			axisLabel = new
			{
				formatter = "{value} " + axis.Unit,
				color = axisColor,
				fontFamily = axis.FontFamily,
				fontWeight = 400,
				fontSize = axis.FontSize,
				textStyle = new
				{
					fontWeight = axis.SplitLineFontWeight
				}
			},
			label = new
			{
				textStyle = new
				{
					color = axisColor
				}
			},
			min = (axis.Adaptive ? ((float?)null) : axis.Min),
			max = (axis.Adaptive ? ((float?)null) : axis.Max),
			nameTextStyle = new
			{
				fontSize = axis.FontSize,
				color = axisColor
			},
			axisLine = new
			{
				lineStyle = new
				{
					color = axisColor
				}
			}
		});
		if (axis is AxisChartYAxis)
		{
			AxisChartYAxis acx = (AxisChartYAxis)axis;
			obj["splitLine"] = JObject.FromObject(new
			{
				show = acx.ShowSeparator
			});
		}
		return obj;
	}
}
