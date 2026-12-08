using System.Collections;
using System.Collections.Generic;

namespace Chart.Model.Datas;

public interface IDataView : IList<KeyValuePair<StringValue, IDataRow>>, ICollection<KeyValuePair<StringValue, IDataRow>>, IEnumerable<KeyValuePair<StringValue, IDataRow>>, IEnumerable
{
	IDataRow this[StringValue key] { get; }

	KeyValuePair<StringValue, IDataRow> GetIndex(int index);

	void SetIndex(int index, KeyValuePair<StringValue, IDataRow> data);
}
