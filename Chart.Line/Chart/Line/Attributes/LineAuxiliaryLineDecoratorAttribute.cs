using System;
using System.Collections.Generic;
using Chart.Line.Data;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Line.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class LineAuxiliaryLineDecoratorAttribute : AuxiliaryLineDecoratorAttribute
{
	public override IDataRow GetLineValue(AuxiliaryLine targetVariable, IValueDecoratorContext context)
	{
		return context.DataView?[targetVariable.TargetVariableName];
	}

	public override void WriteIn(IValueDecoratorContext context, IReadOnlyDictionary<ContrastAxis, JObject> auxiliaryData)
	{
		LineChartElement root = context.Token.Context.SourceMonitor.GetRoot().CurrentValue as LineChartElement;
		Tuple<JArray, JArray> res = LineChartVariableDecoratorAttribute.MakeVars(context, root);
		context.Source["xAxis"]["data"] = res.Item2;
		context.Source["series"] = res.Item1;
	}
}
