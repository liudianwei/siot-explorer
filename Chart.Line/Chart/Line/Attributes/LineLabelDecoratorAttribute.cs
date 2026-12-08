using System;
using Chart.Line.Data;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Line.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class LineLabelDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is PointLabel)
		{
			LineChartElement root = context.Token.Context.SourceMonitor.GetRoot().CurrentValue as LineChartElement;
			Tuple<JArray, JArray> res = LineChartVariableDecoratorAttribute.MakeVars(context, root);
			context.Source["xAxis"]["data"] = res.Item2;
			context.Source["series"] = res.Item1;
			context.DoNotWrite = true;
		}
	}
}
