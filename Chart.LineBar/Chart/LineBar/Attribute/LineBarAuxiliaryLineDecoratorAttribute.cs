using System;
using System.Collections.Generic;
using Chart.LineBar.Data;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.LineBar.Attribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class LineBarAuxiliaryLineDecoratorAttribute : AuxiliaryLineDecoratorAttribute
{
	public override IDataRow GetLineValue(AuxiliaryLine targetVariable, IValueDecoratorContext context)
	{
		return context.DataView[targetVariable.TargetVariableName];
	}

	public override void WriteIn(IValueDecoratorContext context, IReadOnlyDictionary<ContrastAxis, JObject> auxiliaryData)
	{
		LineBarChartElement root = context.Token.Context.SourceMonitor.GetRoot().CurrentValue as LineBarChartElement;
		Tuple<JArray, JArray> res = LineBarChartVariableDecoratorAttribute.MakeVars(context, root);
		context.Source["xAxis"]["data"] = res.Item2;
		context.Source["series"] = res.Item1;
	}
}
