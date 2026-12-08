using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Chart.Model.Datas;

public class DataRow : List<KeyValuePair<StringValue, StringValue>>, IDataRow, IList<KeyValuePair<StringValue, StringValue>>, ICollection<KeyValuePair<StringValue, StringValue>>, IEnumerable<KeyValuePair<StringValue, StringValue>>, IEnumerable
{
	public DataRow()
	{
	}

	public DataRow(IEnumerable<KeyValuePair<StringValue, StringValue>> collection)
		: base(collection)
	{
	}

	public DataRow(int capacity)
		: base(capacity)
	{
	}

	public StringValue GetValue(StringValue key)
	{
		return this.FirstOrDefault((KeyValuePair<StringValue, StringValue> f) => f.Key.GetHashCode() == key.GetHashCode()).Value;
	}

	public static implicit operator DataRow(Dictionary<StringValue, StringValue> dic)
	{
		DataRow dataRow = new DataRow();
		dataRow.AddRange(dic);
		return dataRow;
	}

	void IDataRow.AddRange(IEnumerable<KeyValuePair<StringValue, StringValue>> datas)
	{
		AddRange(datas);
	}
}
