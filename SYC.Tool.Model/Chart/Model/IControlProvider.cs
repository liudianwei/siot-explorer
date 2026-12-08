using System.Collections;
using System.Collections.Generic;

namespace Chart.Model;

public interface IControlProvider : IReadOnlyDictionary<string, IPropertyProvider>, IReadOnlyCollection<KeyValuePair<string, IPropertyProvider>>, IEnumerable<KeyValuePair<string, IPropertyProvider>>, IEnumerable
{
}
