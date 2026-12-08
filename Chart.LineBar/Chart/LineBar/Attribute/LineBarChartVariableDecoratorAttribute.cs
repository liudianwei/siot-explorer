using System;
using System.Collections.Generic;
using System.Linq;
using Chart.LineBar.Data;
using Chart.Model;
using Chart.Model.Attributes;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.LineBar.Attribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class LineBarChartVariableDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		IChangeMonitor root = context.Token.Context.SourceMonitor.GetRoot();
		if (root != null && context.Token.NewValue is IEnumerable<LineBarVariable> && root.CurrentValue is LineBarChartElement)
		{
			LineBarChartElement ele = root.CurrentValue as LineBarChartElement;
			Tuple<JArray, JArray> res = MakeVars(context, ele);
			context.Source["xAxis"]["data"] = res.Item2;
			context.Source["series"] = res.Item1;
			if (!context.Source.ContainsKey("legend"))
			{
				context.Source["legend"] = new JObject();
			}
			context.Source["legend"]["data"] = JArray.FromObject(ele.Variables.Select((LineBarVariable v) => v.DimensionName).ToArray());
			context.Source["color"] = JArray.FromObject(ele.Variables.Select((LineBarVariable x) => x.Color.HtmlWithoutAColor).ToArray());
			context.DoNotWrite = true;
		}
	}

	public static Tuple<JArray, JArray> MakeVars(IValueDecoratorContext context, LineBarChartElement ele)
	{
		LineBarVariable[] lines = ele.Variables.ToArray();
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
			LineBarVariable item = lines[i];
			IDataRow row = context.DataView?.GetIndex(i).Value;
			JObject obj = MakeVarObject(ele, row, item);
			ContrastAxis axis = ((item.DataType == DataTypes.Bar) ? new ContrastAxis(1, AxisTypes.Y) : new ContrastAxis(2, AxisTypes.Y));
			if (auxs != null && auxs.ContainsKey(axis))
			{
				obj["markLine"] = auxs[axis];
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

	public static JObject MakeVarObject(LineBarChartElement ele, IDataRow row, LineBarVariable item)
	{
		string[] d = null;
		if (row != null)
		{
			d = row.Select((KeyValuePair<StringValue, StringValue> v) => (v.Value.Origin == null) ? null : ((decimal)v.Value).DigitCut((int)item.ValueDigit)).ToArray();
		}
		string color = ColorHelper.ColorToString(item.Color, ColorHelper.HtmlColorPatternWithoutA);
		JObject obj = JObject.FromObject(new
		{
			name = item.DimensionName,
			data = d,
			type = item.DataType.ToString().ToLower(),
			barMaxWidth = item.BarWidth,
			yAxisIndex = ((item.DataType != DataTypes.Bar) ? 1 : 0)
		});
		if (item.DataType == DataTypes.Bar)
		{
			obj["label"] = JObject.FromObject(new
			{
				fontSize = ele.BarLabel.FontSize,
				color = ColorHelper.ColorToString(ele.BarLabel.Color, ColorHelper.HtmlColorPatternWithoutA),
				show = ele.BarLabel.Show
			});
			obj["itemStyle"] = JObject.FromObject(new
			{
				shadowColor = "rgba(85,85,85,0.2)",
				shadowBlur = 2,
				shadowOffsetX = 2,
				width = 3,
				color = color
			});
			if (ele.BarLabel.Show)
			{
				obj["symbol"] = null;
			}
		}
		else if (item.DataType == DataTypes.Line)
		{
			obj["label"] = JObject.FromObject(new
			{
				fontSize = ele.LineLabel.FontSize,
				show = ele.LineLabel.Show
			});
			obj["lineStyle"] = JObject.FromObject(new
			{
				shadowColor = "rgba(0, 0, 0, 0.2)",
				shadowBlur = 20,
				shadowOffsetY = 10,
				color = color,
				width = 3
			});
			if (ele.LineLabel.Show)
			{
				obj["symbol"] = null;
			}
		}
		return obj;
	}
}
