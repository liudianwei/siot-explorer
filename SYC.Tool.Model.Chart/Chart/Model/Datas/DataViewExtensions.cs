using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Datas;

public static class DataViewExtensions
{
	public static void Add(this IDataView dv, StringValue key, IDataRow row)
	{
		dv.Add(new KeyValuePair<StringValue, IDataRow>(key, row));
	}

	public static void RoundData(this IDataView res, IVariableRoundable variableRounder, XAxisSettings axisSetting, bool rev = false)
	{
		if (rev)
		{
			axisSetting = ((axisSetting != XAxisSettings.Time) ? XAxisSettings.Time : XAxisSettings.Variable);
		}
		if (axisSetting == XAxisSettings.Time)
		{
			foreach (KeyValuePair<StringValue, IDataRow> item in res)
			{
				uint? digit = variableRounder.GetRountDigit(item.Key.Origin);
				if (digit.HasValue)
				{
					IDataRow row = item.Value;
					if (row != null)
					{
						for (int i = 0; i < row.Count; i++)
						{
							KeyValuePair<StringValue, StringValue> current = row[i];
							if (current.Value.DecimalValue.HasValue)
							{
								string value = SingleHelper.DigitCut(current.Value.Origin, (int)digit.Value);
								row[i] = new KeyValuePair<StringValue, StringValue>(current.Key, new StringValue(value));
							}
						}
					}
				}
			}
			return;
		}
		foreach (KeyValuePair<StringValue, IDataRow> item2 in res)
		{
			for (int j = 0; j < item2.Value.Count; j++)
			{
				if (item2.Value[j].Value != null)
				{
					KeyValuePair<StringValue, StringValue> current2 = item2.Value[j];
					uint? digit2 = variableRounder.GetRountDigit(current2.Key.Origin);
					if (digit2.HasValue)
					{
						string value2 = SingleHelper.DigitCut(current2.Value.Origin, (int)digit2.Value);
						item2.Value[j] = new KeyValuePair<StringValue, StringValue>(current2.Key, new StringValue(value2));
					}
				}
			}
		}
	}

	public static void Calcuration(this IDataView dv, ValueMethods valueMethod)
	{
		for (int i = 0; i < dv.Count; i++)
		{
			KeyValuePair<StringValue, IDataRow> row = dv.GetIndex(i);
			StringValue value = new StringValue(row.Value.Calculation(valueMethod));
			string stepKey = row.Value.FirstOrDefault().Key?.Origin;
			dv.SetIndex(i, new KeyValuePair<StringValue, IDataRow>(row.Key, new DataRow
			{
				new KeyValuePair<StringValue, StringValue>(stepKey, value)
			}));
		}
	}

	public static void InsertNulls(this IDataView dv, bool ignoreEmptyRow = false)
	{
		for (int i = 0; i < dv.Count; i++)
		{
			IDataRow row = dv.GetIndex(i).Value;
			for (int j = 0; j < i; j++)
			{
				if (!((row.Count == 0) & ignoreEmptyRow))
				{
					KeyValuePair<StringValue, StringValue> val = new KeyValuePair<StringValue, StringValue>(StringValue.Empty, StringValue.Empty);
					if (row.Count == 0)
					{
						row.Add(val);
					}
					else
					{
						row.Insert(0, val);
					}
				}
			}
		}
	}

	public static JToken ToJToken(this IDataView dv)
	{
		JObject dic = new JObject();
		foreach (KeyValuePair<StringValue, IDataRow> item in dv)
		{
			dic.Add(item.Key.Origin ?? string.Empty, JArray.FromObject(item.Value.Select((KeyValuePair<StringValue, StringValue> x) => new JObject
			{
				["name"] = x.Key.Origin,
				["datas"] = x.Value.Origin
			}).ToArray()));
		}
		return dic;
	}

	public static IDataView RowToColumn(this IDataView dv)
	{
		if (dv == null)
		{
			throw new ArgumentNullException("dv");
		}
		if (dv.Count == 0)
		{
			return dv;
		}
		string[] keys = dv.SelectMany((KeyValuePair<StringValue, IDataRow> x) => from y in x.Value
			where y.Key.Origin != null
			select y.Key.Origin).Distinct().ToArray();
		DataView newDv = new DataView(keys.Length);
		for (int i = 0; i < keys.Length; i++)
		{
			DataRow row = new DataRow
			{
				Capacity = dv.Count
			};
			string key = keys[i];
			newDv.Add(key, row);
		}
		Dictionary<StringValue, KeyValuePair<StringValue, StringValue>>[] cache = new Dictionary<StringValue, KeyValuePair<StringValue, StringValue>>[dv.Count];
		for (int i2 = 0; i2 < keys.Length; i2++)
		{
			StringValue key2 = newDv.GetIndex(i2).Key;
			IDataRow row2 = newDv.GetIndex(i2).Value;
			for (int j = 0; j < dv.Count; j++)
			{
				KeyValuePair<StringValue, IDataRow> oldRow = dv.GetIndex(j);
				if (cache[j] == null)
				{
					Dictionary<StringValue, KeyValuePair<StringValue, StringValue>> val = (from x in oldRow.Value
						group x by x.Key).ToDictionary((IGrouping<StringValue, KeyValuePair<StringValue, StringValue>> x) => x.Key, (IGrouping<StringValue, KeyValuePair<StringValue, StringValue>> y) => y.Single());
					cache[j] = val;
				}
				cache[j].TryGetValue(key2.Origin, out var data);
				row2.Add(oldRow.Key, data.Value ?? StringValue.Empty);
			}
		}
		return newDv;
	}
}
