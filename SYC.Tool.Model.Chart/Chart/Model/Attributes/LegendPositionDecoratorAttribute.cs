using System;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class LegendPositionDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (!(context.Token.NewValue is LegendPositions))
		{
			return;
		}
		context.Token.Context.ChangeMonitor.GetWhenType(typeof(Legend));
		LegendPositions potision = (LegendPositions)context.Token.NewValue;
		context.Target["left"] = null;
		context.Target["right"] = null;
		context.Target["top"] = null;
		context.Target["bottom"] = null;
		Action wrapper = () =>
		{
			if ((potision & LegendPositions.Left) != (LegendPositions)0L)
			{
				context.Target["left"] = "right";
			}
			if ((potision & LegendPositions.Right) != (LegendPositions)0L)
			{
				context.Target["right"] = "left";
			}
		};
		if ((potision & LegendPositions.Left) != (LegendPositions)0L)
		{
			context.Target["left"] = "left";
		}
		if ((potision & LegendPositions.Horizontally) != (LegendPositions)0L)
		{
			context.Target["left"] = "center";
		}
		if ((potision & LegendPositions.Right) != (LegendPositions)0L)
		{
			context.Target["right"] = "right";
			context.Target["padding"] = JArray.FromObject(new int[2] { 10, 30 });
		}
		if ((potision & LegendPositions.Top) != (LegendPositions)0L)
		{
			context.Target["top"] = "top";
			context.Target["padding"] = JArray.FromObject(new int[2] { 30, 10 });
			wrapper();
		}
		if ((potision & LegendPositions.Vertically) != (LegendPositions)0L)
		{
			context.Target["top"] = "center";
		}
		if ((potision & LegendPositions.Bottom) != (LegendPositions)0L)
		{
			context.Target["bottom"] = "bottom";
			context.Target["padding"] = JArray.FromObject(new int[2] { 10, 10 });
			wrapper();
		}
		context.DoNotWrite = true;
	}
}
