using System.Collections;
using System.Collections.Generic;

namespace Chart.Model;

public interface IPropertyProvider : IReadOnlyDictionary<string, StringValue>, IReadOnlyCollection<KeyValuePair<string, StringValue>>, IEnumerable<KeyValuePair<string, StringValue>>, IEnumerable
{
	StringValue GetValue(string propertyName);
}
