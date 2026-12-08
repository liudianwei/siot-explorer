using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Chart.Model.Datas;

public class DataView : List<KeyValuePair<StringValue, IDataRow>>, IDataView, IList<KeyValuePair<StringValue, IDataRow>>, ICollection<KeyValuePair<StringValue, IDataRow>>, IEnumerable<KeyValuePair<StringValue, IDataRow>>, IEnumerable
{
	public static readonly DataView Empty = new DataView();

	public IDataRow this[StringValue key] => this.FirstOrDefault((KeyValuePair<StringValue, IDataRow> f) => f.Key.GetHashCode() == key.GetHashCode()).Value;

	public DataView()
	{
	}

	public DataView(int capacity)
		: base(capacity)
	{
	}

	public KeyValuePair<StringValue, IDataRow> GetIndex(int index)
	{
		return base[index];
	}

	public void SetIndex(int index, KeyValuePair<StringValue, IDataRow> data)
	{
		base[index] = data;
	}

	public static DataView FromBucket(DataBucket datas)
	{
		if (datas == null)
		{
			throw new ArgumentNullException("datas");
		}
		DataView dv = new DataView();
		foreach (KeyValuePair<StringValue, Dictionary<StringValue, StringValue>> item in datas)
		{
			DataRow row = item.Value;
			dv.Add(new KeyValuePair<StringValue, IDataRow>(item.Key, row));
		}
		return dv;
	}

	public static implicit operator DataView(Dictionary<StringValue, IDataRow> dics)
	{
		if (dics == null)
		{
			throw new ArgumentNullException("dics");
		}
		DataView dataView = new DataView();
		dataView.AddRange(dics);
		return dataView;
	}

	public static implicit operator DataView(DataBucket dics)
	{
		return FromBucket(dics);
	}
}
