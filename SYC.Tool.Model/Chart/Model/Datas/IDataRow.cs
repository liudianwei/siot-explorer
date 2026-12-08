using System.Collections;
using System.Collections.Generic;

namespace Chart.Model.Datas;

public interface IDataRow : IList<KeyValuePair<StringValue, StringValue>>, ICollection<KeyValuePair<StringValue, StringValue>>, IEnumerable<KeyValuePair<StringValue, StringValue>>, IEnumerable
{
	void AddRange(IEnumerable<KeyValuePair<StringValue, StringValue>> datas);

	StringValue GetValue(StringValue key);
}
