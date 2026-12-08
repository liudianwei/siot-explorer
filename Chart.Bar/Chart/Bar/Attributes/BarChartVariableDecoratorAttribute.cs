using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Bar.Data;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Bar.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class BarChartVariableDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		IChangeMonitor root = context.Token.Context.SourceMonitor.GetRoot();
		if (root != null && context.Token.NewValue is IEnumerable<BarVariable> && root.CurrentValue is BarChartElement)
		{
			BarChartElement ele = root.CurrentValue as BarChartElement;
			Tuple<JArray, JArray> res = MakeVars(context, ele);
			context.Source["xAxis"]["data"] = res.Item2;
			context.Source["series"] = res.Item1;
			if (!context.Source.ContainsKey("legend"))
			{
				context.Source["legend"] = new JObject();
			}
			context.Source["legend"]["data"] = JArray.FromObject(ele.Variables.Select((BarVariable v) => v.DimensionName).ToArray());
			context.Source["color"] = JArray.FromObject(ele.Variables.Select((BarVariable x) => x.Color.HtmlColor).ToArray());
			context.DoNotWrite = true;
		}
	}

	public static Tuple<JArray, JArray> MakeVars(IValueDecoratorContext context, BarChartElement ele)
	{
		BarVariable[] lines = ele.Variables.ToArray();
		JArray arr = new JArray();
		int rowCount = context.DataView?.Count ?? lines.Length;
		int min = Math.Min(lines.Length, rowCount);
		for (int i = 0; i < min; i++)
		{
			BarVariable item = lines[i];
			IDataRow row = context.DataView?.GetIndex(i).Value;
			JObject obj = MakeVarObject(ele, row, item);
			arr.Add(obj);
		}
		if (min != 0 && ele.AuxiliaryLines.Count != 0)
		{
			JObject obj2 = AuxiliaryLineDecoratorAttribute.MakeAux(ele.AuxiliaryLines, (AuxiliaryLine x) => (context.DataView == null || x.TargetVariableName == null) ? ((float?)null) : new float?(AuxiliaryLineDecoratorAttribute.CalcData(context.DataView[x.TargetVariableName], x))).Values.FirstOrDefault();
			arr[0]["markLine"] = obj2;
		}
		if (!context.Source.ContainsKey("xAxis"))
		{
			context.Source["xAxis"] = new JObject();
		}
		string[] xdata = null;
		DataStructTypes type = ele.GetDataStructType();
		if (type == DataStructTypes.TimeToValue && context.DataView != null)
		{
			xdata = context.DataView.Select((KeyValuePair<StringValue, IDataRow> d) => d.Key.Origin).ToArray();
		}
		else if (type == DataStructTypes.VariableToValue)
		{
			xdata = ele.GetVariables();
		}
		if (xdata == null)
		{
			xdata = new string[0];
		}
		return new Tuple<JArray, JArray>(arr, JArray.FromObject(xdata));
	}

	public static JObject MakeVarObject(BarChartElement ele, IDataRow row, BarVariable item)
	{
		string[] d = null;
		if (row != null)
		{
			d = row.Select((KeyValuePair<StringValue, StringValue> v) => (v.Value.Origin == null) ? null : SingleHelper.DigitCut(v.Value.Origin, (int)item.ValueDigit)).ToArray();
		}
		return JObject.FromObject(new
		{
			name = item.DimensionName,
			data = d,
			barMaxWidth = item.BarMaxWidth,
			type = item.DataType.ToString().ToLower(),
			itemStyle = new
			{
				shadowColor = "rgba(85,85,85,0.2)",
				shadowBlur = 2,
				shadowOffsetX = 2,
				color = ColorHelper.ColorToString(item.Color, ColorHelper.HtmlColorPatternWithoutA)
			},
			lineStyle = new
			{
				color = "#000000ff",
				width = 4
			}
		});
	}
}
