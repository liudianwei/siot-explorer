using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public abstract class AuxiliaryLineDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is IEnumerable<AuxiliaryLine>)
		{
			IReadOnlyDictionary<ContrastAxis, JObject> arr = MakeAux(context.Token.NewValue as IEnumerable<AuxiliaryLine>, (AuxiliaryLine x) =>
			{
				IDataRow lineValue = GetLineValue(x, context);
				return (lineValue != null) ? new float?(CalcData(lineValue, x)) : ((float?)null);
			});
			WriteIn(context, arr);
			context.DoNotWrite = true;
		}
	}

	public static IReadOnlyDictionary<ContrastAxis, JObject> MakeAux(IEnumerable<AuxiliaryLine> lines, Func<AuxiliaryLine, float?> valueGetter)
	{
		AuxiliaryLine[] lineArr = lines.ToArray();
		Dictionary<ContrastAxis, JObject> dic = new Dictionary<ContrastAxis, JObject>();
		foreach (AuxiliaryLine line in lineArr)
		{
			if (line.Axis != null)
			{
				JObject arr = null;
				JObject obj = JObject.FromObject(new
				{
					yAxis = valueGetter(line),
					lineStyle = new
					{
						type = "dotted",
						color = ColorHelper.ColorToString(line.Color, ColorHelper.HtmlColorPattern)
					}
				});
				if (!dic.TryGetValue(line.Axis, out arr))
				{
					arr = new JObject();
					arr["symbol"] = "none";
					arr["data"] = new JArray();
					dic.Add(line.Axis, arr);
				}
				((JArray)dic[line.Axis]["data"]).Add(obj);
			}
		}
		return dic;
	}

	public static float CalcData(IDataRow row, AuxiliaryLine line)
	{
		if (line.Type == AuxiliaryLineTypes.Const)
		{
			return line.Value;
		}
		IEnumerable<float> datas = row.Where((KeyValuePair<StringValue, StringValue> x) => x.Value.DecimalValue.HasValue).Select((Func<KeyValuePair<StringValue, StringValue>, float>)((KeyValuePair<StringValue, StringValue> x) => x.Value));
		return line.ValueMethod switch
		{
			ValueMethods.Sum => datas.Sum(), 
			ValueMethods.Avg => datas.Average(), 
			ValueMethods.Max => datas.Max(), 
			ValueMethods.Min => datas.Min(), 
			_ => throw new NotSupportedException(line.ValueMethod.ToString()), 
		};
	}

	public abstract IDataRow GetLineValue(AuxiliaryLine targetVariable, IValueDecoratorContext context);

	public abstract void WriteIn(IValueDecoratorContext context, IReadOnlyDictionary<ContrastAxis, JObject> auxiliaryData);
}
