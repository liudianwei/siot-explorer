using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Pip;

public static class MakeChangeHelper
{
	public const string ElementNameKey = "name";

	public const string YDataNameKey = "name";

	public const string DataKey = "Datas";

	public const string YDataCollectionKey = "YDataCollection";

	public const string YDataKey = "YData";

	public const string XDataKey = "XData";

	public const string ChangeMethodName = "changeallchart";

	public const string MarkLineKey = "MarkLine";

	public const string IsTimeKey = "IsTime";

	public const string IsOriginKey = "IsOrigin";

	public static JToken DataViewAsJobject(IDataView dv, IEnumerable<VariableInfoBase> vars, bool forceUse = false)
	{
		if (dv == null)
		{
			return null;
		}
		Dictionary<string, string> sets = null;
		if (vars != null && !forceUse)
		{
			sets = (from x in vars
				select new { x.DimensionName, x.VariableName } into x
				group x by x.VariableName).ToDictionary(x => x.Key, y => y.FirstOrDefault()?.DimensionName);
		}
		return JArray.FromObject(dv.Select((KeyValuePair<StringValue, IDataRow> d) =>
		{
			JObject jObject = new JObject();
			if (d.Key.Origin != null && !forceUse && sets != null && sets.ContainsKey(d.Key.Origin))
			{
				jObject["name"] = sets[d.Key.Origin];
			}
			else
			{
				jObject["name"] = d.Key.Origin;
			}
			if (d.Value != null)
			{
				object[] array = new object[d.Value.Count];
				for (int i = 0; i < d.Value.Count; i++)
				{
					array[i] = d.Value[i].Value.Origin;
				}
				jObject["YData"] = JArray.FromObject(array);
			}
			else
			{
				jObject["YData"] = new JArray();
			}
			return jObject;
		}).ToArray());
	}

	public static JToken MakeXAxis(IDataView dv)
	{
		if (dv != null && dv.Count > 0)
		{
			int maxRow = dv.Select((KeyValuePair<StringValue, IDataRow> x) => x.Value.Count).Max();
			IDataRow pool = (from x in dv
				select x.Value into x
				where x.Count == maxRow
				select x).FirstOrDefault();
			object[] objects = new object[pool.Count];
			for (int i = 0; i < pool.Count; i++)
			{
				objects[i] = pool[i].Key.Origin;
			}
			return JArray.FromObject(objects);
		}
		return new JArray();
	}

	public static JObject MakeChanges<TElement>(JObject obj, IDataView dv, TElement chart, AuxiliaryLineCollection auxiliary, IEnumerable<VariableInfoBase> variables, bool forceValueToTime = false, bool forceUpdate = false) where TElement : IIdentityElement, IMultipleDataStatus
	{
		obj["name"] = chart.ElementName;
		DataStructTypes type = chart.GetDataStructType();
		obj["YDataCollection"] = DataViewAsJobject(dv, variables, forceUpdate);
		if (!forceValueToTime && type == DataStructTypes.TimeToValue)
		{
			obj["XData"] = MakeXAxis(dv);
		}
		else if (variables != null)
		{
			obj["XData"] = JArray.FromObject(variables.Select((VariableInfoBase x) => x.DimensionName).ToArray());
		}
		if (auxiliary != null && auxiliary.Count > 0)
		{
			JArray aux = CalcAndMakeAuxiliary(dv, auxiliary);
			obj["MarkLine"] = aux;
		}
		return obj;
	}

	public static JObject MakeChanges<TElement>(IDataView dv, TElement chart, AuxiliaryLineCollection auxiliary, IEnumerable<VariableInfoBase> variables, bool forceValueToTime = false, bool forceUpdate = false) where TElement : IIdentityElement, IMultipleDataStatus
	{
		return MakeChanges(new JObject(), dv, chart, auxiliary, variables, forceValueToTime, forceUpdate);
	}

	public static JObject MakeChanges<TElement>(JObject obj, TElement chart, AuxiliaryLineCollection auxiliary, IEnumerable<VariableInfoBase> variables, bool forceValueToTime = false, bool forceUpdate = false) where TElement : IIdentityElement, IMultipleDataStatus, IDataContainer
	{
		return MakeChanges(obj, chart.DataView, chart, auxiliary, variables, forceValueToTime, forceUpdate);
	}

	public static JObject MakeChanges<TElement>(TElement chart, AuxiliaryLineCollection auxiliary, IEnumerable<VariableInfoBase> variables, bool forceValueToTime = false, bool forceUpdate = false) where TElement : IIdentityElement, IMultipleDataStatus, IDataContainer
	{
		return MakeChanges(new JObject(), chart, auxiliary, variables, forceValueToTime, forceUpdate);
	}

	public static JArray CalcAndMakeAuxiliary(IDataView dataView, AuxiliaryLineCollection auxiliary)
	{
		if (dataView == null)
		{
			throw new ArgumentNullException("dataView");
		}
		if (auxiliary == null)
		{
			throw new ArgumentNullException("auxiliary");
		}
		return JArray.FromObject(auxiliary.Select((AuxiliaryLine x) =>
		{
			decimal yAxis = (decimal)x.Value;
			if (x.Type == AuxiliaryLineTypes.FromVariable)
			{
				IDataRow value = dataView.FirstOrDefault((KeyValuePair<StringValue, IDataRow> y) => y.Key.Origin == x.TargetVariableName).Value;
				if (value != null)
				{
					yAxis = DataRowExtensions.Calculation((from t in value
						where t.Value.DecimalValue.HasValue
						select t.Value.DecimalValue.Value).ToArray(), x.ValueMethod);
				}
			}
			return JObject.FromObject(new
			{
				axis = x.Axis?.Value,
				yAxis = yAxis
			});
		}).ToArray());
	}
}
