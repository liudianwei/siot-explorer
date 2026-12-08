using System.Collections;
using System.Collections.Generic;

namespace Chart.Model.Datas.Filters;

public class DataRowFilterCollection : Dictionary<string, IReadOnlyCollection<IDataRowFilter>>, IDataRowFilterCollection, IReadOnlyDictionary<string, IReadOnlyCollection<IDataRowFilter>>, IReadOnlyCollection<KeyValuePair<string, IReadOnlyCollection<IDataRowFilter>>>, IEnumerable<KeyValuePair<string, IReadOnlyCollection<IDataRowFilter>>>, IEnumerable
{
	public DataRowFilterCollection()
	{
	}

	public DataRowFilterCollection(IDictionary<string, IReadOnlyCollection<IDataRowFilter>> dictionary)
		: base(dictionary)
	{
	}
}
