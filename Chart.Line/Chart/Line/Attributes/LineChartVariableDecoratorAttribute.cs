using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Line.Data;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Line.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class LineChartVariableDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		IChangeMonitor root = context.Token.Context.SourceMonitor.GetRoot();
		if (root != null && context.Token.NewValue is IEnumerable<LineVariable> && root.CurrentValue is LineChartElement)
		{
			LineChartElement ele = root.CurrentValue as LineChartElement;
			Tuple<JArray, JArray> res = MakeVars(context, ele);
			context.Source["xAxis"]["data"] = res.Item2;
			context.Source["series"] = res.Item1;
			if (!context.Source.ContainsKey("legend"))
			{
				context.Source["legend"] = new JObject();
			}
			context.Source["legend"]["data"] = JArray.FromObject(ele.Variables.Select((LineVariable v) => v.DimensionName).ToArray());
			context.Source["color"] = JArray.FromObject(ele.Variables.Select((LineVariable x) => x.Color.HtmlWithoutAColor).ToArray());
			context.DoNotWrite = true;
		}
	}

	public static Tuple<JArray, JArray> MakeVars(IValueDecoratorContext context, LineChartElement ele)
	{
		LineVariable[] lines = ele.Variables.ToArray();
		JArray arr = new JArray();
		int rowCount = context.DataView?.Count ?? lines.Length;
		int min = Math.Min(lines.Length, rowCount);
		IReadOnlyDictionary<ContrastAxis, JObject> auxs = null;
		if (min != 0 && ele.AuxiliaryLines.Count != 0)
		{
			auxs = AuxiliaryLineDecoratorAttribute.MakeAux(ele.AuxiliaryLines, (AuxiliaryLine x) => AuxiliaryLineDecoratorAttribute.CalcData(context.DataView[x.TargetVariableName], x));
		}
		for (int i = 0; i < min; i++)
		{
			LineVariable item = lines[i];
			IDataRow row = context.DataView?.GetIndex(i).Value;
			JObject obj = MakeVarObject(ele, row, item);
			if (auxs != null && auxs.ContainsKey(item.CurrentAxis))
			{
				obj["markLine"] = auxs[item.CurrentAxis];
			}
			arr.Add(obj);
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

	public static JObject MakeVarObject(LineChartElement ele, IDataRow row, LineVariable item)
	{
		string[] d = null;
		if (row != null)
		{
			d = row.Select((KeyValuePair<StringValue, StringValue> v) => (v.Value.Origin == null) ? null : ((decimal)v.Value).DigitCut((int)item.ValueDigit)).ToArray();
		}
		JObject obj = JObject.FromObject(new
		{
			name = item.DimensionName,
			data = d,
			type = item.DataType.ToString().ToLower(),
			yAxisIndex = (item.CurrentAxis?.Value ?? 0),
			label = new
			{
				fontSize = ele.Label.FontSize,
				show = ele.Label.Show
			},
			lineStyle = new
			{
				color = ColorHelper.ColorToString(item.Color, ColorHelper.HtmlColorPattern),
				width = 3,
				shadowBlur = 25,
				shadowOffsetY = 10,
				shadowColor = "rgba(0, 0, 0, 0.2)"
			}
		});
		if (!ele.Label.Show)
		{
			obj["itemStyle"] = JObject.FromObject(new
			{
				normal = new
				{
					label = new
					{
						show = false
					}
				}
			});
		}
		return obj;
	}
}
