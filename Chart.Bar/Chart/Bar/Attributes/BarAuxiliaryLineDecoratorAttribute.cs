using System;
using System.Collections.Generic;
using Chart.Bar.Data;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Bar.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class BarAuxiliaryLineDecoratorAttribute : AuxiliaryLineDecoratorAttribute
{
	public override IDataRow GetLineValue(AuxiliaryLine targetVariable, IValueDecoratorContext context)
	{
		if (context?.DataView == null)
		{
			return new DataRow();
		}
		return context.DataView[targetVariable.TargetVariableName];
	}

	public override void WriteIn(IValueDecoratorContext context, IReadOnlyDictionary<ContrastAxis, JObject> auxiliaryData)
	{
		BarChartElement root = context.Token.Context.SourceMonitor.GetRoot().CurrentValue as BarChartElement;
		Tuple<JArray, JArray> res = BarChartVariableDecoratorAttribute.MakeVars(context, root);
		context.Source["xAxis"]["data"] = res.Item2;
		context.Source["series"] = res.Item1;
	}
}
