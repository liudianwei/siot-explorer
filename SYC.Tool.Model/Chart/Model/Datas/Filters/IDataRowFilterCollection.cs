using System.Collections;
using System.Collections.Generic;

namespace Chart.Model.Datas.Filters;

public interface IDataRowFilterCollection : IReadOnlyDictionary<string, IReadOnlyCollection<IDataRowFilter>>, IReadOnlyCollection<KeyValuePair<string, IReadOnlyCollection<IDataRowFilter>>>, IEnumerable<KeyValuePair<string, IReadOnlyCollection<IDataRowFilter>>>, IEnumerable
{
}
