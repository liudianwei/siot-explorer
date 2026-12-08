using System;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Chart.Pie.Data;
using Newtonsoft.Json.Linq;

namespace Chart.Pie.Attriibute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class PieChartVariable2DecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is VariableCollection<PieVariable, Guid> || context.Token.NewValue is bool)
		{
			PieChartElement root = context.Token.Context.SourceMonitor.GetRoot().CurrentValue as PieChartElement;
			JObject res = PieChartVariableDecoratorAttribute.MakeVars(context, root);
			context.Source["series"] = res;
		}
		context.DoNotWrite = true;
	}
}
