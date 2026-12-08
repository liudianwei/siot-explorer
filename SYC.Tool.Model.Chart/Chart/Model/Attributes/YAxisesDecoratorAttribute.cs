using System;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class YAxisesDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (!(context.Token.NewValue is ChartYAxisCollection))
		{
			return;
		}
		ChartYAxisCollection chartYAxisCollection = (ChartYAxisCollection)context.Token.NewValue;
		new JArray();
		foreach (ChartYAxis item in chartYAxisCollection)
		{
			JObject obj = JObject.FromObject(new
			{
				name = item.Name,
				nameTextStyle = new
				{
					fontSize = item.FontSize,
					color = ColorHelper.ColorToString(item.Color, ColorHelper.HtmlColorPattern)
				}
			});
			if (!item.Adaptive)
			{
				obj["min"] = item.Min;
				obj["max"] = item.Max;
			}
			WriteSpecials(context, obj);
		}
		context.DoNotWrite = true;
	}

	protected virtual void WriteSpecials(IValueDecoratorContext context, JObject writeInObject)
	{
	}
}
