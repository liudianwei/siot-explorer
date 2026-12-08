using System;
using Chart.Dashboard.Data;
using Chart.Model.Attributes;

namespace Chart.Dashboard.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class DashboardLabelDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is DashboardLabel)
		{
			DashboardLabel dashboardLabel = (DashboardLabel)context.Token.NewValue;
			string str = string.Empty;
			if (dashboardLabel.DimensionShow)
			{
				str = "{b}";
			}
			if (dashboardLabel.ValueShow)
			{
				if (!string.IsNullOrEmpty(str))
				{
					str += ":";
				}
				str += "{c}";
			}
			context.Target[context.WriteName] = str;
		}
		else
		{
			context.Target[context.WriteName] = context.Token.NewValue?.ToString();
		}
		context.DoNotWrite = true;
	}
}
