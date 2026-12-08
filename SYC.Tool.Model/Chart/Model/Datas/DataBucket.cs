using System.Collections.Generic;

namespace Chart.Model.Datas;

public class DataBucket : Dictionary<StringValue, Dictionary<StringValue, StringValue>>
{
	public DataBucket()
	{
	}

	public DataBucket(int capacity)
		: base(capacity)
	{
	}

	public DataBucket(IEqualityComparer<StringValue> comparer)
		: base(comparer)
	{
	}

	public DataBucket(IDictionary<StringValue, Dictionary<StringValue, StringValue>> dictionary)
		: base(dictionary)
	{
	}

	public DataBucket(int capacity, IEqualityComparer<StringValue> comparer)
		: base(comparer)
	{
	}

	public DataBucket(IDictionary<StringValue, Dictionary<StringValue, StringValue>> dictionary, IEqualityComparer<StringValue> comparer)
		: base(dictionary, comparer)
	{
	}
}
