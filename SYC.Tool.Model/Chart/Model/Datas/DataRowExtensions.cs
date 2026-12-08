using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Datas;

public static class DataRowExtensions
{
	private static readonly ToDictionaryConfig Default = new ToDictionaryConfig();

	public static decimal Calculation(decimal[] datas, ValueMethods valueMethod)
	{
		if (datas.Count() == 0)
		{
			return 0m;
		}
		decimal value = 0m;
		return valueMethod switch
		{
			ValueMethods.Sum => datas.Sum((decimal z) => z), 
			ValueMethods.Avg => datas.Average((decimal z) => z), 
			ValueMethods.Max => datas.Max((decimal z) => z), 
			ValueMethods.Min => datas.Min((decimal z) => z), 
			_ => throw new NotSupportedException(valueMethod.ToString()), 
		};
	}

	public static decimal Calculation(this IDataRow row, ValueMethods valueMethod)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		decimal value = 0m;
		if (row != null)
		{
			return Calculation((from t in row
				select t.Value?.DecimalValue into x
				where x.HasValue
				select x.Value).ToArray(), valueMethod);
		}
		return value;
	}

	public static IDictionary<StringValue, StringValue> ToDictionary(this IDataRow row, ToDictionaryConfig config = null)
	{
		if (row == null)
		{
			throw new ArgumentNullException("row");
		}
		Dictionary<StringValue, StringValue> res = new Dictionary<StringValue, StringValue>();
		config = config ?? Default;
		foreach (KeyValuePair<StringValue, StringValue> item in row)
		{
			if (res.ContainsKey(item.Key))
			{
				switch (config.SameKeyOperator)
				{
				case SameKeyOperators.Throw:
					throw new ArgumentException($"数据视图内,键{item.Key}不唯一");
				case SameKeyOperators.Ignore:
					continue;
				}
			}
			res[item.Key] = item.Value;
		}
		return res;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Add(this IDataRow row, StringValue key, StringValue value)
	{
		row.Add(new KeyValuePair<StringValue, StringValue>(key, value));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static StringValue Get(this IDataRow row, StringValue key)
	{
		return row.FirstOrDefault((KeyValuePair<StringValue, StringValue> f) => f.Key == key).Value;
	}
}
