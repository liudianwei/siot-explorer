using System;
using System.Linq;
using Chart.Model.Attributes;
using Chart.Model.Helpers;

namespace Chart.Dashboard.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class RangeScaleDecoratorAttribute : ValueDecoratorAttribute
{
	public bool IsFirst { get; set; }

	public override void Decorate(IValueDecoratorContext context)
	{
		string value = ((double)Convert.ChangeType(context.Token.NewValue, typeof(double)) / 100.0).DigitCut(2);
		if (context.Target.ContainsKey("AreaColor") && context.Target["AreaColor"].ToString().Count((char c) => c == ',') <= 1)
		{
			if (IsFirst)
			{
				context.Target["AreaColor"] = value + "," + context.Target["AreaColor"];
			}
			else
			{
				context.Target["AreaColor"] = context.Target["AreaColor"]?.ToString() + "," + value;
			}
		}
		else
		{
			context.Target["AreaColor"] = value;
		}
		context.DoNotWrite = true;
	}
}
