using System.Collections;
using System.Collections.Generic;

namespace Chart.Model;

public class ValuePropertyProvider : Dictionary<string, StringValue>, IPropertyProvider, IReadOnlyDictionary<string, StringValue>, IReadOnlyCollection<KeyValuePair<string, StringValue>>, IEnumerable<KeyValuePair<string, StringValue>>, IEnumerable
{
	public StringValue GetValue(string propertyName)
	{
		StringValue sv = null;
		if (TryGetValue(propertyName, out sv))
		{
			return sv;
		}
		return null;
	}
}
