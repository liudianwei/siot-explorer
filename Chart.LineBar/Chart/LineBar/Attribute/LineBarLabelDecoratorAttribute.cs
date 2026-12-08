using System;
using Chart.LineBar.Data;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.LineBar.Attribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class LineBarLabelDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is BarLabel || context.Token.NewValue is PointLabel)
		{
			LineBarChartElement root = context.Token.Context.SourceMonitor.GetRoot().CurrentValue as LineBarChartElement;
			Tuple<JArray, JArray> res = LineBarChartVariableDecoratorAttribute.MakeVars(context, root);
			context.Source["series"] = res.Item1;
		}
		context.DoNotWrite = true;
	}
}
